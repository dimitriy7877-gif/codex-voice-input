using System.Globalization;
using System.Text;
using System.Text.Json;

namespace VoiceInput.Codex;

public enum CodexAuthStatus
{
    Missing,
    Invalid,
    ApiKey,
    ChatGpt,
}

public sealed record CodexAuthInfo(
    CodexAuthStatus Status,
    bool HasAccessToken,
    bool HasRefreshToken,
    DateTimeOffset? AccessTokenExpiresAt,
    DateTimeOffset? LastRefresh,
    string? Error)
{
    public bool IsChatGpt => Status == CodexAuthStatus.ChatGpt;

    public bool IsExpired(DateTimeOffset now) =>
        AccessTokenExpiresAt is { } expiresAt && expiresAt <= now;

    public bool ExpiresWithin(TimeSpan window, DateTimeOffset now) =>
        AccessTokenExpiresAt is { } expiresAt && expiresAt <= now + window;
}

public static class CodexAuthReader
{
    public static CodexAuthInfo ReadFromProfile(string profilePath) =>
        Read(CodexProfilePaths.GetAuthFilePath(profilePath));

    public static CodexAuthInfo Read(string authFilePath)
    {
        if (!File.Exists(authFilePath))
        {
            return new CodexAuthInfo(CodexAuthStatus.Missing, false, false, null, null, null);
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(authFilePath));
            var root = document.RootElement;
            var authMode = GetString(root, "auth_mode");

            string? accessToken = null;
            string? refreshToken = null;
            if (root.TryGetProperty("tokens", out var tokens) && tokens.ValueKind == JsonValueKind.Object)
            {
                accessToken = GetString(tokens, "access_token");
                refreshToken = GetString(tokens, "refresh_token");
            }

            var hasAccessToken = !string.IsNullOrWhiteSpace(accessToken);
            var hasRefreshToken = !string.IsNullOrWhiteSpace(refreshToken);
            var expiresAt = hasAccessToken ? TryGetTokenExpiry(accessToken!) : null;
            var lastRefresh = TryGetDateTimeOffset(root, "last_refresh");

            if (string.Equals(authMode, "apikey", StringComparison.OrdinalIgnoreCase))
            {
                return new CodexAuthInfo(CodexAuthStatus.ApiKey, false, hasRefreshToken, null, lastRefresh, null);
            }

            if (hasAccessToken && (string.IsNullOrWhiteSpace(authMode)
                || authMode.Equals("chatgpt", StringComparison.OrdinalIgnoreCase)))
            {
                return new CodexAuthInfo(
                    CodexAuthStatus.ChatGpt,
                    true,
                    hasRefreshToken,
                    expiresAt,
                    lastRefresh,
                    null);
            }

            var apiKey = GetString(root, "OPENAI_API_KEY");
            if (string.IsNullOrWhiteSpace(accessToken) && !string.IsNullOrWhiteSpace(apiKey))
            {
                return new CodexAuthInfo(CodexAuthStatus.ApiKey, false, hasRefreshToken, null, lastRefresh, null);
            }

            return new CodexAuthInfo(CodexAuthStatus.Invalid, hasAccessToken, hasRefreshToken, expiresAt, lastRefresh, null);
        }
        catch (Exception error)
        {
            return new CodexAuthInfo(CodexAuthStatus.Invalid, false, false, null, null, error.Message);
        }
    }

    private static string? GetString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static DateTimeOffset? TryGetDateTimeOffset(JsonElement element, string propertyName)
    {
        var raw = GetString(element, propertyName);
        return !string.IsNullOrWhiteSpace(raw)
            && DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed)
                ? parsed
                : null;
    }

    private static DateTimeOffset? TryGetTokenExpiry(string accessToken)
    {
        try
        {
            var parts = accessToken.Split('.');
            if (parts.Length < 2)
            {
                return null;
            }

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var document = JsonDocument.Parse(Convert.FromBase64String(payload));
            if (!document.RootElement.TryGetProperty("exp", out var exp))
            {
                return null;
            }

            long seconds;
            if (exp.ValueKind == JsonValueKind.Number)
            {
                if (!exp.TryGetInt64(out seconds))
                {
                    if (!exp.TryGetDouble(out var doubleSeconds))
                    {
                        return null;
                    }
                    seconds = (long)doubleSeconds;
                }
            }
            else if (exp.ValueKind == JsonValueKind.String
                && long.TryParse(exp.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
            {
                seconds = parsed;
            }
            else
            {
                return null;
            }

            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
        catch
        {
            return null;
        }
    }
}
