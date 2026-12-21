using System.Globalization;

namespace VoiceInput.Localization;

public static class LocalizationService
{
    public const string SystemSetting = "system";
    public const string English = "en";
    public const string Russian = "ru";
    public const string Chinese = "zh";

    public static string CurrentSetting { get; private set; } = SystemSetting;
    public static string CurrentLanguage { get; private set; } = English;

    public static event EventHandler? LanguageChanged;

    public static string Apply(string? setting)
    {
        CurrentSetting = NormalizeSetting(setting);
        var resolved = ResolveLanguage(CurrentSetting);
        var changed = !string.Equals(resolved, CurrentLanguage, StringComparison.Ordinal);
        CurrentLanguage = resolved;
        if (changed)
        {
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        return resolved;
    }

    public static string NormalizeSetting(string? setting)
    {
        var normalized = setting?.Trim().ToLowerInvariant();
        return normalized switch
        {
            "ru" or "russian" or "русский" => Russian,
            "zh" or "zh-cn" or "chinese" or "中文" => Chinese,
            "en" or "english" => English,
            "system" or "auto" or "" or null => SystemSetting,
            _ => SystemSetting,
        };
    }

    public static string ResolveLanguage(string setting)
    {
        if (!string.Equals(setting, SystemSetting, StringComparison.Ordinal))
        {
            return setting;
        }

        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        if (language.Equals("ru", StringComparison.OrdinalIgnoreCase))
        {
            return Russian;
        }

        if (language.Equals("zh", StringComparison.OrdinalIgnoreCase))
        {
            return Chinese;
        }

        return English;
    }

    public static string Get(string key) => AppStrings.Get(CurrentLanguage, key);

    public static string Format(string key, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, Get(key), args);
}
