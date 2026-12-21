using System.Text;
using System.Text.RegularExpressions;

namespace VoiceInput.Codex;

public static class CodexProfileBootstrap
{
    private const string CredentialStoreLine = "cli_auth_credentials_store = \"file\"";
    private static readonly Regex CredentialStorePattern = new(
        @"(?m)^\s*cli_auth_credentials_store\s*=",
        RegexOptions.Compiled);
    private static readonly UTF8Encoding Utf8NoBom = new(false);

    public static void EnsureProfile(string profilePath)
    {
        Directory.CreateDirectory(profilePath);
        var configPath = CodexProfilePaths.GetConfigFilePath(profilePath);
        if (!File.Exists(configPath))
        {
            File.WriteAllText(configPath, CredentialStoreLine + Environment.NewLine, Utf8NoBom);
            return;
        }

        var content = File.ReadAllText(configPath);
        if (!CredentialStorePattern.IsMatch(content))
        {
            File.WriteAllText(configPath, CredentialStoreLine + Environment.NewLine + content, Utf8NoBom);
        }
    }

    public static void WriteLauncher(string baseDirectory, string profilePath)
    {
        Directory.CreateDirectory(baseDirectory);
        var homeValue = ToLauncherHomeValue(baseDirectory, profilePath);
        var content = string.Join("\r\n",
            "@echo off",
            "setlocal",
            $"set \"CODEX_HOME={homeValue}\"",
            "where codex >nul 2>nul",
            "if not errorlevel 1 (",
            "  codex %*",
            ") else (",
            $"  if exist \"{FallbackCodexPath()}\" (",
            $"    \"{FallbackCodexPath()}\" %*",
            "  ) else (",
            "    echo Codex CLI not found in PATH. 1>&2",
            "    exit /b 1",
            "  )",
            ")",
            "endlocal",
            string.Empty);

        var launcherPath = CodexProfilePaths.GetLauncherPath(baseDirectory);
        if (!File.Exists(launcherPath) || !string.Equals(File.ReadAllText(launcherPath), content, StringComparison.Ordinal))
        {
            File.WriteAllText(launcherPath, content, Utf8NoBom);
        }
    }

    private static string ToLauncherHomeValue(string baseDirectory, string profilePath)
    {
        var stored = CodexProfilePaths.ToStoredPath(baseDirectory, profilePath);
        return Path.IsPathRooted(stored) ? stored : "%~dp0" + stored;
    }

    private static string FallbackCodexPath() =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs",
            "OpenAI",
            "Codex",
            "bin",
            "codex.exe");
}
