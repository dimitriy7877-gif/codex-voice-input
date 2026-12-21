using System.Diagnostics;
using System.Text.Json;
using VoiceInput.Localization;

namespace VoiceInput.Codex;

public sealed class CodexTokenRefresher
{
    private const int InitializeRequestId = 1;
    private const int AccountReadRequestId = 2;

    public async Task<CodexOperationResult> RefreshAsync(string profilePath, CancellationToken cancellationToken = default)
    {
        var executable = CodexExecutableLocator.Find();
        if (executable is null)
        {
            return new CodexOperationResult(false, LocalizationService.Get("CodexNotFound"));
        }

        var startInfo = CodexProcessStartInfoFactory.Create(
            executable,
            new[] { "app-server", "--listen", "stdio://" },
            profilePath,
            redirectInput: true);

        using var process = new Process { StartInfo = startInfo };
        try
        {
            if (!process.Start())
            {
                return new CodexOperationResult(false, LocalizationService.Get("CodexNotFound"));
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(30));
            var token = timeout.Token;
            var stdin = process.StandardInput;
            var stdout = process.StandardOutput;

            await WriteMessageAsync(stdin, new Dictionary<string, object?>
            {
                ["jsonrpc"] = "2.0",
                ["id"] = InitializeRequestId,
                ["method"] = "initialize",
                ["params"] = new Dictionary<string, object?>
                {
                    ["clientInfo"] = new Dictionary<string, object?>
                    {
                        ["name"] = "codex-voice-input",
                        ["title"] = "Codex Voice Input",
                        ["version"] = "0.2.2",
                    },
                    ["capabilities"] = new Dictionary<string, object?> { ["experimentalApi"] = true },
                },
            }).ConfigureAwait(false);

            var initialize = await ReadResponseAsync(stdout, InitializeRequestId, token).ConfigureAwait(false);
            if (!initialize.Success)
            {
                return new CodexOperationResult(false, initialize.Error);
            }

            await WriteMessageAsync(stdin, new Dictionary<string, object?>
            {
                ["jsonrpc"] = "2.0",
                ["method"] = "initialized",
            }).ConfigureAwait(false);

            await WriteMessageAsync(stdin, new Dictionary<string, object?>
            {
                ["jsonrpc"] = "2.0",
                ["id"] = AccountReadRequestId,
                ["method"] = "account/read",
                ["params"] = new Dictionary<string, object?> { ["refreshToken"] = true },
            }).ConfigureAwait(false);

            var accountRead = await ReadResponseAsync(stdout, AccountReadRequestId, token).ConfigureAwait(false);
            return accountRead.Success
                ? new CodexOperationResult(true)
                : new CodexOperationResult(false, accountRead.Error);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new CodexOperationResult(false, "Codex app-server timed out.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception error)
        {
            return new CodexOperationResult(false, error.Message);
        }
        finally
        {
            TryKill(process);
        }
    }

    private static async Task WriteMessageAsync(StreamWriter stdin, Dictionary<string, object?> message)
    {
        var json = JsonSerializer.Serialize(message);
        await stdin.WriteLineAsync(json).ConfigureAwait(false);
        await stdin.FlushAsync().ConfigureAwait(false);
    }

    private static async Task<(bool Success, string? Error)> ReadResponseAsync(
        StreamReader stdout,
        int expectedId,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            var line = await stdout.ReadLineAsync(cancellationToken).ConfigureAwait(false);
            if (line is null)
            {
                return (false, "Codex app-server closed its output.");
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(line);
                var root = document.RootElement;
                if (!root.TryGetProperty("id", out var id)
                    || id.ValueKind != JsonValueKind.Number
                    || !id.TryGetInt32(out var idValue)
                    || idValue != expectedId)
                {
                    continue;
                }

                if (root.TryGetProperty("error", out var error))
                {
                    var message = error.ValueKind == JsonValueKind.Object
                        && error.TryGetProperty("message", out var messageElement)
                        && messageElement.ValueKind == JsonValueKind.String
                            ? messageElement.GetString()
                            : null;
                    return (false, string.IsNullOrWhiteSpace(message) ? error.ToString() : message);
                }

                return (true, null);
            }
            catch (JsonException)
            {
                // Ignore non-protocol lines and keep waiting for the matching response.
            }
        }
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch
        {
            // Best-effort cleanup.
        }
    }
}
