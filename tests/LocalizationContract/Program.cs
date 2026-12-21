using VoiceInput.Localization;

var languages = new[] { LocalizationService.English, LocalizationService.Russian, LocalizationService.Chinese };
var englishKeys = AppStrings.Tables[LocalizationService.English].Keys.OrderBy(key => key).ToArray();
if (englishKeys.Length == 0)
{
    throw new InvalidOperationException("English localization table is empty.");
}

foreach (var language in languages)
{
    if (!AppStrings.Tables.TryGetValue(language, out var table))
    {
        throw new InvalidOperationException($"Missing localization table for '{language}'.");
    }

    var keys = table.Keys.OrderBy(key => key).ToArray();
    if (!keys.SequenceEqual(englishKeys))
    {
        var missing = englishKeys.Except(keys);
        var extra = keys.Except(englishKeys);
        throw new InvalidOperationException(
            $"Localization table '{language}' has different keys. Missing: {string.Join(", ", missing)}. Extra: {string.Join(", ", extra)}.");
    }

    foreach (var key in keys)
    {
        if (string.IsNullOrWhiteSpace(table[key]))
        {
            throw new InvalidOperationException($"Localization '{language}' has an empty value for '{key}'.");
        }
    }
}

LocalizationService.Apply(LocalizationService.English);
AssertEqual("Click to start voice input", LocalizationService.Get("CapsuleIdle"), "English capsule idle text");
LocalizationService.Apply(LocalizationService.Russian);
AssertEqual("Нажмите, чтобы начать голосовой ввод", LocalizationService.Get("CapsuleIdle"), "Russian capsule idle text");
LocalizationService.Apply(LocalizationService.Chinese);
AssertEqual("点击开始语音输入", LocalizationService.Get("CapsuleIdle"), "Chinese capsule idle text");
LocalizationService.Apply(LocalizationService.Russian);
AssertContains("Ошибка", LocalizationService.Format("CopyFailed", "test"), "Russian formatted message");
AssertEqual(LocalizationService.Russian, LocalizationService.NormalizeSetting("русский"), "Russian setting normalization");
AssertEqual(LocalizationService.Chinese, LocalizationService.NormalizeSetting("zh-CN"), "Chinese setting normalization");

Console.WriteLine("localization-contract=pass");

static void AssertEqual(string expected, string actual, string name)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{name} failed. Expected '{expected}', got '{actual}'.");
    }
}

static void AssertContains(string value, string text, string name)
{
    if (!text.Contains(value, StringComparison.Ordinal))
    {
        throw new InvalidOperationException($"{name} failed. '{text}' does not contain '{value}'.");
    }
}
