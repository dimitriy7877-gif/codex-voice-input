using VoiceInput.Localization;

namespace VoiceInput.Codex;

public sealed class CodexProfileService
{
    private const string LoginStagingFolderName = "login-staging";
    private readonly CodexLoginRunner loginRunner = new();
    private readonly CodexTokenRefresher tokenRefresher = new();
    private readonly object loginStateGate = new();
    private readonly HashSet<string> loginsInProgress = new(StringComparer.OrdinalIgnoreCase);

    public CodexProfileService(string baseDirectory)
    {
        BaseDirectory = Path.GetFullPath(baseDirectory);
        CleanupStaleLoginStaging();
    }

    public string BaseDirectory { get; }

    public string DefaultProfilePath => CodexProfilePaths.Resolve(BaseDirectory, null);

    public string ResolveProfilePath(string? profilePath) =>
        CodexProfilePaths.Resolve(BaseDirectory, profilePath);

    public string ToStoredPath(string profilePath) =>
        CodexProfilePaths.ToStoredPath(BaseDirectory, profilePath);

    public string GetAuthFilePath(string profilePath) =>
        CodexProfilePaths.GetAuthFilePath(profilePath);

    public bool IsLoginInProgress(string profilePath)
    {
        if (string.IsNullOrWhiteSpace(profilePath))
        {
            return false;
        }

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(profilePath);
        }
        catch
        {
            return false;
        }

        lock (loginStateGate)
        {
            return loginsInProgress.Contains(fullPath);
        }
    }

    public CodexAuthInfo ReadAuth(string profilePath) =>
        CodexAuthReader.ReadFromProfile(profilePath);

    public void PrepareProfile(string profilePath)
    {
        CodexProfileBootstrap.EnsureProfile(profilePath);
        CodexProfileBootstrap.WriteLauncher(BaseDirectory, profilePath);
    }

    public async Task<CodexOperationResult> SignInAsync(string profilePath, CancellationToken cancellationToken = default)
    {
        var targetProfile = Path.GetFullPath(profilePath);
        string? stagingProfile = null;
        lock (loginStateGate)
        {
            loginsInProgress.Add(targetProfile);
        }

        try
        {
            PrepareProfile(targetProfile);
            stagingProfile = CreateLoginStagingProfile();
            CodexProfileBootstrap.EnsureProfile(stagingProfile);

            var result = await loginRunner.SignInAsync(stagingProfile, cancellationToken).ConfigureAwait(false);
            if (!result.Success)
            {
                return result;
            }

            var stagedAuth = CodexAuthReader.ReadFromProfile(stagingProfile);
            if (stagedAuth.Status != CodexAuthStatus.ChatGpt)
            {
                return new CodexOperationResult(false, StatusMessage(stagedAuth.Status));
            }

            InstallAuthFile(CodexProfilePaths.GetAuthFilePath(stagingProfile), targetProfile);
            var installedAuth = ReadAuth(targetProfile);
            if (installedAuth.Status != CodexAuthStatus.ChatGpt)
            {
                return new CodexOperationResult(false, LocalizationService.Get("CodexStatusInvalid"));
            }

            return new CodexOperationResult(true);
        }
        finally
        {
            lock (loginStateGate)
            {
                loginsInProgress.Remove(targetProfile);
            }

            if (stagingProfile is not null)
            {
                TryDeleteDirectory(stagingProfile);
            }
        }
    }

    public Task<CodexOperationResult> RefreshTokenAsync(string profilePath, CancellationToken cancellationToken = default) =>
        tokenRefresher.RefreshAsync(profilePath, cancellationToken);

    private string CreateLoginStagingProfile()
    {
        var stagingRoot = Path.Combine(BaseDirectory, LoginStagingFolderName);
        Directory.CreateDirectory(stagingRoot);
        var stagingProfile = Path.Combine(stagingRoot, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(stagingProfile);
        return stagingProfile;
    }

    private static void InstallAuthFile(string stagedAuthPath, string targetProfilePath)
    {
        Directory.CreateDirectory(targetProfilePath);
        var targetAuthPath = CodexProfilePaths.GetAuthFilePath(targetProfilePath);
        var pendingAuthPath = targetAuthPath + ".installing-" + Guid.NewGuid().ToString("N");
        try
        {
            File.Copy(stagedAuthPath, pendingAuthPath, overwrite: true);
            File.Move(pendingAuthPath, targetAuthPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(pendingAuthPath))
            {
                try
                {
                    File.Delete(pendingAuthPath);
                }
                catch
                {
                    // Best-effort cleanup.
                }
            }
        }
    }

    private void CleanupStaleLoginStaging()
    {
        var stagingRoot = Path.Combine(BaseDirectory, LoginStagingFolderName);
        if (!Directory.Exists(stagingRoot))
        {
            return;
        }

        try
        {
            foreach (var directory in Directory.EnumerateDirectories(stagingRoot))
            {
                TryDeleteDirectory(directory);
            }
        }
        catch
        {
            // Stale staging cleanup is best effort and retried on the next start.
        }
    }

    private static string StatusMessage(CodexAuthStatus status) => status switch
    {
        CodexAuthStatus.ApiKey => LocalizationService.Get("CodexStatusApiKey"),
        CodexAuthStatus.Invalid => LocalizationService.Get("CodexStatusInvalid"),
        _ => LocalizationService.Get("CodexStatusMissing"),
    };

    private static void TryDeleteDirectory(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
        catch
        {
            // Best-effort cleanup; leftover staging is removed on the next start.
        }
    }
}
