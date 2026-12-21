using System.Net;

namespace VoiceInput.Core.Recognition;

public enum RecognitionErrorKind
{
    LoginExpired,
    AccessDenied,
    RateLimited,
    HttpError,
    Network,
    AuthFileMissing,
    AuthFileInvalid,
    NoAccessToken,
    LoginInProgress,
    InvalidResponse,
    NoSpeech,
    AudioMissing,
    AudioEmpty,
}

public sealed class RecognitionException : Exception
{
    public RecognitionException(
        RecognitionErrorKind kind,
        string? detail = null,
        HttpStatusCode? statusCode = null,
        string? responseBody = null,
        string? requestHost = null,
        string? proxySource = null,
        Exception? innerException = null)
        : base(detail ?? kind.ToString(), innerException)
    {
        Kind = kind;
        Detail = detail;
        StatusCode = statusCode;
        ResponseBody = responseBody;
        RequestHost = requestHost;
        ProxySource = proxySource;
    }

    public RecognitionErrorKind Kind { get; }

    public string? Detail { get; }

    public HttpStatusCode? StatusCode { get; }

    public string? ResponseBody { get; }

    public string? RequestHost { get; }

    public string? ProxySource { get; }

    public bool IsRegionRestricted =>
        ResponseBody?.Contains("Country, region, or territory not supported", StringComparison.OrdinalIgnoreCase) == true;
}
