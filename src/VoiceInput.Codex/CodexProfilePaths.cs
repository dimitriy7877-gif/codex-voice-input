namespace VoiceInput.Codex;

public static class CodexProfilePaths
{
    public const string DefaultRelativeProfilePath = "profiles\\chatgpt";
    public const string LauncherFileName = "codex-chatgpt.cmd";

    public static string Resolve(string baseDirectory, string? configuredPath)
    {
        if (string.IsNullOrWhiteSpace(baseDirectory))
        {
            throw new ArgumentException("Base directory is required.", nameof(baseDirectory));
        }

        var baseFull = Path.GetFullPath(baseDirectory);
        var value = string.IsNullOrWhiteSpace(configuredPath)
            ? DefaultRelativeProfilePath
            : configuredPath.Trim();
        value = Environment.ExpandEnvironmentVariables(value);

        return Path.IsPathRooted(value)
            ? Path.GetFullPath(value)
            : Path.GetFullPath(Path.Combine(baseFull, value));
    }

    public static string ToStoredPath(string baseDirectory, string profilePath)
    {
        var baseFull = Path.GetFullPath(baseDirectory)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        var full = Path.GetFullPath(profilePath);
        if (!full.StartsWith(baseFull, StringComparison.OrdinalIgnoreCase))
        {
            return full;
        }

        var relative = Path.GetRelativePath(baseFull, full);
        return string.IsNullOrWhiteSpace(relative) || relative == "." ? "." : relative;
    }

    public static string GetAuthFilePath(string profilePath) => Path.Combine(profilePath, "auth.json");

    public static string GetConfigFilePath(string profilePath) => Path.Combine(profilePath, "config.toml");

    public static string GetLauncherPath(string baseDirectory) => Path.Combine(baseDirectory, LauncherFileName);
}
