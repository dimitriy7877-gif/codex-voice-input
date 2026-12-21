namespace VoiceInput.Codex;

public static class CodexExecutableLocator
{
    private static readonly string[] CandidateNames = { "codex.exe", "codex.cmd", "codex.bat" };

    public static string? Find()
    {
        var configured = Environment.GetEnvironmentVariable("CODEX_EXE");
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
        {
            return Path.GetFullPath(configured);
        }

        var path = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrWhiteSpace(path))
        {
            foreach (var directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmed = directory.Trim().Trim('"');
                if (trimmed.Length == 0)
                {
                    continue;
                }

                foreach (var candidateName in CandidateNames)
                {
                    try
                    {
                        var candidate = Path.Combine(Environment.ExpandEnvironmentVariables(trimmed), candidateName);
                        if (File.Exists(candidate))
                        {
                            return candidate;
                        }
                    }
                    catch
                    {
                        // Ignore malformed PATH entries.
                    }
                }
            }
        }

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var roamingAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var candidates = new[]
        {
            Path.Combine(localAppData, "Programs", "OpenAI", "Codex", "bin", "codex.exe"),
            Path.Combine(localAppData, "Programs", "OpenAI", "Codex", "codex.exe"),
            Path.Combine(roamingAppData, "npm", "codex.cmd"),
        };

        return candidates.FirstOrDefault(File.Exists);
    }
}
