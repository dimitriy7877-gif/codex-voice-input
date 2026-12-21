using VoiceInput.Localization;

namespace VoiceInput.App.Services;

public sealed record HotkeyDefinition(uint Modifiers, uint VirtualKey, string Display)
{
    public static HotkeyDefinition Default { get; } = new(0x0001 | 0x0002, 0x20, "Ctrl+Alt+Space");

    public static HotkeyDefinition Parse(string value)
    {
        return TryParse(value, out var definition, out _) ? definition : Default;
    }

    public static bool TryParse(string value, out HotkeyDefinition definition, out string error)
    {
        definition = Default;
        error = string.Empty;
        var modifiers = 0u;
        uint? key = null;
        string? keyDisplay = null;
        var parts = value
            .Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.ToLowerInvariant())
            .ToArray();

        if (parts.Length == 0)
        {
            error = LocalizationService.Get("HotkeyEmpty");
            return false;
        }

        foreach (var part in parts)
        {
            switch (part)
            {
                case "ctrl":
                case "control":
                case "ctl":
                    modifiers |= 0x0002;
                    break;
                case "alt":
                    modifiers |= 0x0001;
                    break;
                case "shift":
                    modifiers |= 0x0004;
                    break;
                case "win":
                case "windows":
                    modifiers |= 0x0008;
                    break;
                case "space":
                    if (key is not null)
                    {
                        error = LocalizationService.Get("HotkeyOneKey");
                        return false;
                    }
                    key = 0x20;
                    keyDisplay = "Space";
                    break;
                default:
                    if (part.Length == 1 && char.IsLetterOrDigit(part[0]))
                    {
                        if (key is not null)
                        {
                            error = LocalizationService.Get("HotkeyOneKey");
                            return false;
                        }
                        key = char.ToUpperInvariant(part[0]);
                        keyDisplay = part.ToUpperInvariant();
                    }
                    else if (part.StartsWith('f') && int.TryParse(part[1..], out var fKey) && fKey is >= 1 and <= 24)
                    {
                        if (key is not null)
                        {
                            error = LocalizationService.Get("HotkeyOneKey");
                            return false;
                        }
                        key = (uint)(0x70 + fKey - 1);
                        keyDisplay = $"F{fKey}";
                    }
                    else
                    {
                        error = LocalizationService.Format("HotkeyUnsupportedKey", part);
                        return false;
                    }
                    break;
            }
        }

        if (modifiers == 0)
        {
            error = LocalizationService.Get("HotkeyNeedModifier");
            return false;
        }
        if (key is null)
        {
            error = LocalizationService.Get("HotkeyNeedKey");
            return false;
        }

        var displayParts = new List<string>();
        if ((modifiers & 0x0002) != 0) displayParts.Add("Ctrl");
        if ((modifiers & 0x0001) != 0) displayParts.Add("Alt");
        if ((modifiers & 0x0004) != 0) displayParts.Add("Shift");
        if ((modifiers & 0x0008) != 0) displayParts.Add("Win");
        displayParts.Add(keyDisplay!);

        definition = new HotkeyDefinition(modifiers, key.Value, string.Join('+', displayParts));
        return true;
    }
}
