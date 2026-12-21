using System.Diagnostics;

namespace VoiceInput.Codex;

internal static class CodexProcessStartInfoFactory
{
    public static ProcessStartInfo Create(
        string executable,
        IEnumerable<string> arguments,
        string profilePath,
        bool redirectInput = false,
        bool redirectOutput = true,
        bool redirectError = true)
    {
        var info = new ProcessStartInfo
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = redirectInput,
            RedirectStandardOutput = redirectOutput,
            RedirectStandardError = redirectError,
            WorkingDirectory = Directory.Exists(profilePath) ? profilePath : Path.GetDirectoryName(profilePath) ?? profilePath,
        };
        info.Environment["CODEX_HOME"] = profilePath;

        var extension = Path.GetExtension(executable);
        var isBatch = extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".bat", StringComparison.OrdinalIgnoreCase);
        if (isBatch)
        {
            info.FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
            info.ArgumentList.Add("/d");
            info.ArgumentList.Add("/c");
            info.ArgumentList.Add(executable);
        }
        else
        {
            info.FileName = executable;
        }

        foreach (var argument in arguments)
        {
            info.ArgumentList.Add(argument);
        }

        return info;
    }
}
