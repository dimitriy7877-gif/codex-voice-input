namespace VoiceInput.Codex;

public sealed class CodexProfileService
{
    private readonly CodexLoginRunner loginRunner = new();
    private readonly CodexTokenRefresher tokenRefresher = new();

    public CodexProfileService(string baseDirectory)
    {
        BaseDirectory = Path.GetFullPath(baseDirectory);
    }

    public string BaseDirectory { get; }

    public string DefaultProfilePath => CodexProfilePaths.Resolve(BaseDirectory, null);

    public string ResolveProfilePath(string? profilePath) =>
        CodexProfilePaths.Resolve(BaseDirectory, profilePath);

    public string ToStoredPath(string profilePath) =>
        CodexProfilePaths.ToStoredPath(BaseDirectory, profilePath);

    public string GetAuthFilePath(string profilePath) =>
        CodexProfilePaths.GetAuthFilePath(profilePath);

    public CodexAuthInfo ReadAuth(string profilePath) =>
        CodexAuthReader.ReadFromProfile(profilePath);

    public void PrepareProfile(string profilePath)
    {
        CodexProfileBootstrap.EnsureProfile(profilePath);
        CodexProfileBootstrap.WriteLauncher(BaseDirectory, profilePath);
    }

    public Task<CodexOperationResult> SignInAsync(string profilePath, CancellationToken cancellationToken = default)
    {
        PrepareProfile(profilePath);
        return loginRunner.SignInAsync(profilePath, cancellationToken);
    }

    public Task<CodexOperationResult> RefreshTokenAsync(string profilePath, CancellationToken cancellationToken = default) =>
        tokenRefresher.RefreshAsync(profilePath, cancellationToken);
}
