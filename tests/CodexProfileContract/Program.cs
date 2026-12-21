using System.Text;
using System.Text.Json;
using VoiceInput.Codex;

var root = Path.Combine(Path.GetTempPath(), "codex-profile-contract-" + Guid.NewGuid().ToString("N"));
try
{
    Directory.CreateDirectory(root);
    var service = new CodexProfileService(root);

    var defaultProfile = service.ResolveProfilePath(null);
    AssertEqual(Path.Combine(root, "profiles", "chatgpt"), defaultProfile, "default profile path");
    AssertEqual(Path.Combine("profiles", "chatgpt"), service.ToStoredPath(defaultProfile), "stored default path");

    var customProfile = Path.Combine(Path.GetTempPath(), "codex-custom-profile-" + Guid.NewGuid().ToString("N"));
    AssertEqual(Path.GetFullPath(customProfile), service.ResolveProfilePath(customProfile), "absolute custom path");
    AssertEqual(Path.GetFullPath(customProfile), service.ToStoredPath(customProfile), "stored absolute path");

    service.PrepareProfile(defaultProfile);
    AssertTrue(File.Exists(CodexProfilePaths.GetConfigFilePath(defaultProfile)), "config.toml must be created");
    var config = File.ReadAllText(CodexProfilePaths.GetConfigFilePath(defaultProfile));
    AssertTrue(config.Contains("cli_auth_credentials_store = \"file\"", StringComparison.Ordinal), "credential store must be file");
    var launcherPath = CodexProfilePaths.GetLauncherPath(root);
    AssertTrue(File.Exists(launcherPath), "launcher must be created");
    var launcher = File.ReadAllText(launcherPath);
    AssertTrue(launcher.Contains("CODEX_HOME=%~dp0profiles\\chatgpt", StringComparison.Ordinal), "launcher must use a relative profile path");
    AssertTrue(launcher.Contains("codex %*", StringComparison.Ordinal), "launcher must call codex");

    var existingProfile = Path.Combine(root, "profiles", "existing");
    Directory.CreateDirectory(existingProfile);
    var existingConfig = Path.Combine(existingProfile, "config.toml");
    File.WriteAllText(existingConfig, "[features]\nvalue = true\n");
    CodexProfileBootstrap.EnsureProfile(existingProfile);
    var existingContent = File.ReadAllText(existingConfig);
    AssertTrue(existingContent.StartsWith("cli_auth_credentials_store = \"file\"", StringComparison.Ordinal), "existing config must get the credential store line");
    AssertTrue(existingContent.Contains("[features]", StringComparison.Ordinal), "existing config must be preserved");

    var authPath = Path.Combine(root, "auth.json");
    AssertTrue(CodexAuthReader.Read(authPath).Status == CodexAuthStatus.Missing, "missing auth file");

    File.WriteAllText(authPath, """{"auth_mode":"apikey","OPENAI_API_KEY":"sk-test"}""");
    AssertTrue(CodexAuthReader.Read(authPath).Status == CodexAuthStatus.ApiKey, "API key auth status");

    var expiry = DateTimeOffset.UtcNow.AddHours(1);
    var payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(
        JsonSerializer.Serialize(new { exp = expiry.ToUnixTimeSeconds() })))
        .TrimEnd('=').Replace('+', '-').Replace('/', '_');
    var accessToken = $"header.{payload}.signature";
    var chatGptAuth = new
    {
        auth_mode = "chatgpt",
        tokens = new { access_token = accessToken, refresh_token = "refresh", account_id = "account" },
        last_refresh = DateTimeOffset.UtcNow.ToString("O"),
    };
    File.WriteAllText(authPath, JsonSerializer.Serialize(chatGptAuth));
    var chatGptInfo = CodexAuthReader.Read(authPath);
    AssertTrue(chatGptInfo.Status == CodexAuthStatus.ChatGpt, "ChatGPT auth status");
    AssertTrue(chatGptInfo.HasAccessToken && chatGptInfo.HasRefreshToken, "token presence");
    AssertTrue(chatGptInfo.AccessTokenExpiresAt is not null, "token expiry must be decoded");
    AssertTrue(!chatGptInfo.IsExpired(DateTimeOffset.UtcNow), "future token must not be expired");
    AssertTrue(!chatGptInfo.ExpiresWithin(TimeSpan.FromMinutes(10), DateTimeOffset.UtcNow), "fresh token must not expire within 10 minutes");
    AssertTrue(chatGptInfo.ExpiresWithin(TimeSpan.FromHours(2), DateTimeOffset.UtcNow), "token expiry window");

    File.WriteAllText(authPath, "{ not json");
    AssertTrue(CodexAuthReader.Read(authPath).Status == CodexAuthStatus.Invalid, "invalid auth file");

    Console.WriteLine("codex-profile-contract=pass");
}
finally
{
    try
    {
        if (Directory.Exists(root))
        {
            Directory.Delete(root, recursive: true);
        }
    }
    catch
    {
        // Best-effort cleanup.
    }
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual(string expected, string actual, string message)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{message}: expected '{expected}', got '{actual}'.");
    }
}
