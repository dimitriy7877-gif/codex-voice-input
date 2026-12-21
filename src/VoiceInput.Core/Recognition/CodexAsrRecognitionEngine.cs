using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace VoiceInput.Core.Recognition;

public sealed class CodexAsrRecognitionEngine : IRecognitionEngine
{
    private const string DefaultEndpoint = "https://chatgpt.com/backend-api/transcribe";
    private const string DefaultDesktopVersion = "26.707.8479.0";

    private readonly string authFile;
    private readonly Uri endpoint;
    private readonly Func<CancellationToken, Task<bool>>? refreshAuth;
    private readonly Func<bool>? loginInProgress;

    public CodexAsrRecognitionEngine(
        string? authFile = null,
        string endpoint = DefaultEndpoint,
        Func<CancellationToken, Task<bool>>? refreshAuth = null,
        Func<bool>? loginInProgress = null)
    {
        this.authFile = string.IsNullOrWhiteSpace(authFile)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codex", "auth.json")
            : authFile;
        this.endpoint = new Uri(endpoint, UriKind.Absolute);
        this.refreshAuth = refreshAuth;
        this.loginInProgress = loginInProgress;
    }

    public string DisplayName => "Codex Desktop ASR";

    public async Task<RecognitionResult> TranscribeAsync(
        string audioPath,
        RecognitionOptions options,
        CancellationToken cancellationToken)
    {
        ValidateAudio(audioPath);
        var auth = LoadAuth(authFile);
        using var client = CreateHttpClient(out var proxySource);

        var response = await SendAsync(client, audioPath, options, auth, proxySource, cancellationToken).ConfigureAwait(false);
        if (response.StatusCode is HttpStatusCode.Unauthorized && refreshAuth is not null)
        {
            var refreshed = await TryRefreshAsync(cancellationToken).ConfigureAwait(false);
            if (refreshed)
            {
                auth = LoadAuth(authFile);
                response = await SendAsync(client, audioPath, options, auth, proxySource, cancellationToken).ConfigureAwait(false);
            }
        }

        if (!IsSuccessStatusCode(response.StatusCode))
        {
            throw CreateHttpException(response, proxySource);
        }

        CodexAsrJson? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<CodexAsrJson>(response.Body);
        }
        catch (JsonException error)
        {
            throw new RecognitionException(
                RecognitionErrorKind.InvalidResponse,
                "Codex transcription returned invalid JSON.",
                responseBody: Clip(response.Body),
                requestHost: endpoint.Host,
                proxySource: proxySource,
                innerException: error);
        }

        var text = parsed?.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new RecognitionException(
                RecognitionErrorKind.NoSpeech,
                "No speech was recognized.",
                requestHost: endpoint.Host,
                proxySource: proxySource);
        }

        return new RecognitionResult(text);
    }

    private async Task<bool> TryRefreshAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await refreshAuth!(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return false;
        }
    }

    private async Task<HttpCallResult> SendAsync(
        HttpClient client,
        string audioPath,
        RecognitionOptions options,
        CodexAuth auth,
        string proxySource,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
            request.Headers.TryAddWithoutValidation("originator", "Codex Desktop");
            request.Headers.UserAgent.ParseAdd(
                $"Codex Desktop/{DetectCodexDesktopVersion() ?? DefaultDesktopVersion} (Windows; x64)");
            if (!string.IsNullOrWhiteSpace(auth.AccountId))
            {
                request.Headers.TryAddWithoutValidation("ChatGPT-Account-Id", auth.AccountId);
            }

            await using var audio = File.OpenRead(audioPath);
            using var multipart = new MultipartFormDataContent();
            using var audioContent = new StreamContent(audio);
            audioContent.Headers.ContentType = new MediaTypeHeaderValue(InferContentType(audioPath));
            multipart.Add(audioContent, "file", SanitizeFilename(Path.GetFileName(audioPath)));
            if (HasExplicitLanguage(options.Language))
            {
                multipart.Add(new StringContent(options.Language!, Encoding.UTF8), "language");
            }
            request.Content = multipart;

            using var response = await client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return new HttpCallResult(response.StatusCode, response.ReasonPhrase, body);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new RecognitionException(
                RecognitionErrorKind.Network,
                "The request to Codex timed out.",
                requestHost: endpoint.Host,
                proxySource: proxySource);
        }
        catch (HttpRequestException error)
        {
            throw new RecognitionException(
                RecognitionErrorKind.Network,
                error.Message,
                requestHost: endpoint.Host,
                proxySource: proxySource,
                innerException: error);
        }
    }

    private RecognitionException CreateHttpException(HttpCallResult response, string proxySource)
    {
        var statusCode = response.StatusCode;
        var detail = $"HTTP {(int)statusCode} {response.ReasonPhrase}".Trim();
        var body = Clip(response.Body);

        if (statusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
        {
            var kind = statusCode == HttpStatusCode.Unauthorized
                ? RecognitionErrorKind.LoginExpired
                : RecognitionErrorKind.AccessDenied;
            return new RecognitionException(
                kind,
                detail,
                statusCode,
                body,
                endpoint.Host,
                proxySource);
        }

        if (statusCode == HttpStatusCode.TooManyRequests)
        {
            return new RecognitionException(
                RecognitionErrorKind.RateLimited,
                detail,
                statusCode,
                body,
                endpoint.Host,
                proxySource);
        }

        return new RecognitionException(
            RecognitionErrorKind.HttpError,
            detail,
            statusCode,
            body,
            endpoint.Host,
            proxySource);
    }

    private static bool IsSuccessStatusCode(HttpStatusCode statusCode) =>
        (int)statusCode is >= 200 and <= 299;

    private static HttpClient CreateHttpClient(out string proxySource)
    {
        var dedicatedProxy = Environment.GetEnvironmentVariable("CODEX_ASR_PROXY");
        var upperProxy = Environment.GetEnvironmentVariable("HTTPS_PROXY");
        var lowerProxy = Environment.GetEnvironmentVariable("https_proxy");

        string? proxyValue;
        if (!string.IsNullOrWhiteSpace(dedicatedProxy))
        {
            proxyValue = dedicatedProxy;
            proxySource = "CODEX_ASR_PROXY";
        }
        else if (!string.IsNullOrWhiteSpace(upperProxy))
        {
            proxyValue = upperProxy;
            proxySource = "HTTPS_PROXY";
        }
        else if (!string.IsNullOrWhiteSpace(lowerProxy))
        {
            proxyValue = lowerProxy;
            proxySource = "https_proxy";
        }
        else
        {
            proxyValue = null;
            proxySource = "system";
        }

        proxyValue = proxyValue?.Trim();
        IWebProxy proxy = proxyValue is null
            ? WebRequest.GetSystemWebProxy()
            : new WebProxy(proxyValue);
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            Proxy = proxy,
            UseProxy = true,
        };
        return new HttpClient(handler, disposeHandler: true)
        {
            Timeout = TimeSpan.FromMinutes(5),
        };
    }

    private CodexAuth LoadAuth(string path)
    {
        if (!File.Exists(path))
        {
            if (loginInProgress?.Invoke() == true)
            {
                throw new RecognitionException(
                    RecognitionErrorKind.LoginInProgress,
                    "Codex sign-in is in progress.",
                    requestHost: endpoint.Host);
            }

            throw new RecognitionException(
                RecognitionErrorKind.AuthFileMissing,
                "Codex login file not found.",
                requestHost: endpoint.Host);
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(File.ReadAllText(path));
        }
        catch (JsonException error)
        {
            throw new RecognitionException(
                RecognitionErrorKind.AuthFileInvalid,
                error.Message,
                requestHost: endpoint.Host,
                innerException: error);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new RecognitionException(
                RecognitionErrorKind.AuthFileInvalid,
                error.Message,
                requestHost: endpoint.Host,
                innerException: error);
        }

        using (document)
        {
            var root = document.RootElement;
            if (!root.TryGetProperty("tokens", out var tokens)
                || tokens.ValueKind != JsonValueKind.Object
                || !tokens.TryGetProperty("access_token", out var accessTokenValue)
                || accessTokenValue.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(accessTokenValue.GetString()))
            {
                throw new RecognitionException(
                    RecognitionErrorKind.NoAccessToken,
                    "The Codex login file has no ChatGPT access token.",
                    requestHost: endpoint.Host);
            }

            var accessToken = accessTokenValue.GetString()!;
            var accountId = tokens.TryGetProperty("account_id", out var accountIdValue)
                && accountIdValue.ValueKind == JsonValueKind.String
                    ? accountIdValue.GetString()
                    : null;
            accountId ??= AccountIdFromJwt(accessToken);
            return new CodexAuth(accessToken, accountId);
        }
    }

    private static string? AccountIdFromJwt(string accessToken)
    {
        try
        {
            var parts = accessToken.Split('.');
            if (parts.Length < 2) return null;
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
            return document.RootElement
                .GetProperty("https://api.openai.com/auth")
                .GetProperty("chatgpt_account_id")
                .GetString();
        }
        catch
        {
            return null;
        }
    }

    private static string? DetectCodexDesktopVersion()
    {
        foreach (var process in Process.GetProcessesByName("ChatGPT"))
        {
            using (process)
            {
                try
                {
                    var executable = process.MainModule?.FileName;
                    var directory = executable is null ? null : Path.GetDirectoryName(executable);
                    var manifestPath = directory is null ? null : Path.Combine(directory, "AppxManifest.xml");
                    if (manifestPath is null || !File.Exists(manifestPath)) continue;
                    var identity = XDocument.Load(manifestPath)
                        .Descendants()
                        .FirstOrDefault(element => element.Name.LocalName == "Identity");
                    var version = identity?.Attribute("Version")?.Value;
                    if (!string.IsNullOrWhiteSpace(version)) return version;
                }
                catch
                {
                    // Some Chromium child processes do not expose their main module.
                }
            }
        }
        return null;
    }

    private void ValidateAudio(string path)
    {
        if (!File.Exists(path))
        {
            throw new RecognitionException(
                RecognitionErrorKind.AudioMissing,
                "Recording file not found.",
                requestHost: endpoint.Host);
        }

        if (new FileInfo(path).Length <= 44)
        {
            throw new RecognitionException(
                RecognitionErrorKind.AudioEmpty,
                "Recording is empty.",
                requestHost: endpoint.Host);
        }
    }

    private static string InferContentType(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".wav" or ".wave" => "audio/wav",
            ".webm" => "audio/webm",
            ".mp3" => "audio/mpeg",
            ".m4a" or ".mp4" => "audio/mp4",
            ".ogg" or ".oga" => "audio/ogg",
            ".flac" => "audio/flac",
            _ => "application/octet-stream",
        };

    private static string SanitizeFilename(string filename) => filename.Replace("\"", string.Empty);

    private static bool HasExplicitLanguage(string? language) =>
        !string.IsNullOrWhiteSpace(language)
        && !language.Equals("auto", StringComparison.OrdinalIgnoreCase);

    private static string Clip(string value, int maxLength = 500)
    {
        value = value.Replace("\r", " ").Replace("\n", " ").Trim();
        return value.Length > maxLength ? value[..maxLength] + "..." : value;
    }

    private sealed record CodexAuth(string AccessToken, string? AccountId);

    private sealed record HttpCallResult(HttpStatusCode StatusCode, string? ReasonPhrase, string Body);

    private sealed class CodexAsrJson
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
