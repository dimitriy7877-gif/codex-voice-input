using System.Diagnostics;
using VoiceInput.Localization;

namespace VoiceInput.Codex;

public sealed class CodexLoginRunner
{
    public async Task<CodexOperationResult> SignInAsync(string profilePath, CancellationToken cancellationToken = default)
    {
        var executable = CodexExecutableLocator.Find();
        if (executable is null)
        {
            return new CodexOperationResult(false, LocalizationService.Get("CodexNotFound"));
        }

        var startInfo = CodexProcessStartInfoFactory.Create(executable, new[] { "login" }, profilePath);
        using var process = new Process { StartInfo = startInfo };
        try
        {
            if (!process.Start())
            {
                return new CodexOperationResult(false, LocalizationService.Get("CodexNotFound"));
            }

            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                TryKill(process);
                throw;
            }

            var stdout = await stdoutTask.ConfigureAwait(false);
            var stderr = await stderrTask.ConfigureAwait(false);
            if (process.ExitCode != 0)
            {
                return new CodexOperationResult(false, SummarizeError(stderr, stdout, process.ExitCode));
            }

            var auth = CodexAuthReader.ReadFromProfile(profilePath);
            return auth.Status switch
            {
                CodexAuthStatus.ChatGpt => new CodexOperationResult(true),
                CodexAuthStatus.ApiKey => new CodexOperationResult(false, LocalizationService.Get("CodexStatusApiKey")),
                CodexAuthStatus.Invalid => new CodexOperationResult(false, LocalizationService.Get("CodexStatusInvalid")),
                _ => new CodexOperationResult(false, LocalizationService.Get("CodexStatusMissing")),
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception error)
        {
            TryKill(process);
            return new CodexOperationResult(false, error.Message);
        }
    }

    private static string SummarizeError(string stderr, string stdout, int exitCode)
    {
        var text = string.IsNullOrWhiteSpace(stderr) ? stdout : stderr;
        text = text.Replace("\r", " ").Replace("\n", " ").Trim();
        if (text.Length > 300)
        {
            text = text[..300] + "...";
        }

        return string.IsNullOrWhiteSpace(text) ? $"Exit code {exitCode}" : text;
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
