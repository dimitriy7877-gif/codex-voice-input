using System.Runtime.InteropServices;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using VoiceInput.App.Services;
using VoiceInput.Codex;
using VoiceInput.Localization;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace VoiceInput.App;

public sealed partial class SettingsWindow : Window
{
    private static readonly string[] LanguageSettings =
    {
        LocalizationService.SystemSetting,
        LocalizationService.English,
        LocalizationService.Russian,
        LocalizationService.Chinese,
    };

    private static readonly string[] LanguageKeys =
    {
        "LanguageSystem",
        "LanguageEnglish",
        "LanguageRussian",
        "LanguageChinese",
    };

    private readonly AppConfig config;
    private readonly Func<AppConfig, string?> settingsApplied;
    private readonly RecognitionHistoryStore historyStore;
    private readonly CodexProfileService codexProfiles;
    private readonly AppWindow appWindow;
    private readonly nint hwnd;
    private CancellationTokenSource? loginCancellation;
    private bool loginInProgress;

    public SettingsWindow(
        AppConfig config,
        Func<AppConfig, string?> settingsApplied,
        RecognitionHistoryStore historyStore,
        CodexProfileService codexProfiles)
    {
        this.config = config;
        this.settingsApplied = settingsApplied;
        this.historyStore = historyStore;
        this.codexProfiles = codexProfiles;
        InitializeComponent();
        ApplyLocalization();

        hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        appWindow = AppWindow.GetFromWindowId(windowId);
        ConfigureWindow();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBarDragRegion);
        TryApplyBackdrop();
        LoadValues();
        ApplyTheme();
        ReloadHistory();
        UpdateCodexStatus();
        historyStore.Changed += HistoryStore_Changed;
        Closed += (_, _) =>
        {
            historyStore.Changed -= HistoryStore_Changed;
            loginCancellation?.Cancel();
        };
    }

    private void ConfigureWindow()
    {
        appWindow.Resize(new Windows.Graphics.SizeInt32(390, 540));
        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
        }
    }

    private void TryApplyBackdrop()
    {
        try
        {
            SystemBackdrop = new DesktopAcrylicBackdrop();
        }
        catch
        {
            // The translucent gradient remains usable when acrylic is unavailable.
        }
    }

    private void ApplyLocalization()
    {
        var selectedLanguageIndex = LanguageBox.SelectedIndex;
        if (selectedLanguageIndex < 0 || selectedLanguageIndex >= LanguageSettings.Length)
        {
            selectedLanguageIndex = IndexForSetting(config.Language);
        }

        Title = LocalizationService.Get("SettingsWindowTitle");
        HeaderText.Text = LocalizationService.Get("Settings");
        ToolTipService.SetToolTip(ThemeButton, LocalizationService.Get("ToggleDarkMode"));
        SettingsTab.Header = LocalizationService.Get("SettingsTab");
        HistoryTab.Header = LocalizationService.Get("HistoryTab");
        LanguageBox.Header = LocalizationService.Get("Language");

        var labels = new List<string>();
        foreach (var key in LanguageKeys)
        {
            labels.Add(LocalizationService.Get(key));
        }
        LanguageBox.ItemsSource = labels;
        LanguageBox.SelectedIndex = selectedLanguageIndex;

        MicrophoneBox.Header = LocalizationService.Get("Microphone");
        HotkeyBox.Header = LocalizationService.Get("GlobalHotkey");
        HotkeyCaptureHint.Text = LocalizationService.Get("HotkeyCaptureHint");
        ShowAfterInputToggle.Header = LocalizationService.Get("KeepCapsuleAfterInput");
        ShowAfterInputToggle.OffContent = LocalizationService.Get("Off");
        ShowAfterInputToggle.OnContent = LocalizationService.Get("On");
        AutoInsertToggle.Header = LocalizationService.Get("AutoInsertAfterTranscription");
        AutoInsertToggle.OffContent = LocalizationService.Get("Off");
        AutoInsertToggle.OnContent = LocalizationService.Get("On");
        ClearHistoryButton.Content = LocalizationService.Get("ClearHistory");
        EmptyHistoryText.Text = LocalizationService.Get("NoHistory");
        CancelButton.Content = LocalizationService.Get("Cancel");
        SaveButton.Content = LocalizationService.Get("Save");
        CodexTab.Header = LocalizationService.Get("CodexTab");
        CodexProfileBox.Header = LocalizationService.Get("CodexProfileFolder");
        CodexBrowseButton.Content = LocalizationService.Get("CodexBrowse");
        CodexLoginButton.Content = LocalizationService.Get("CodexSignIn");
        CodexHintText.Text = LocalizationService.Get("CodexHint");
        ReloadHistory();
    }

    private static int IndexForSetting(string? setting)
    {
        var normalized = LocalizationService.NormalizeSetting(setting);
        var index = Array.IndexOf(LanguageSettings, normalized);
        return index >= 0 ? index : 0;
    }

    private static string SettingForIndex(int index) =>
        index >= 0 && index < LanguageSettings.Length
            ? LanguageSettings[index]
            : LocalizationService.SystemSetting;

    private void LoadValues()
    {
        MicrophoneBox.ItemsSource = WavAudioRecorder.ListDevices();
        MicrophoneBox.SelectedIndex = config.AudioDeviceNumber >= 0
            && config.AudioDeviceNumber < MicrophoneBox.Items.Count
                ? config.AudioDeviceNumber
                : 0;
        HotkeyBox.Text = config.Hotkey;
        ShowAfterInputToggle.IsOn = config.ShowAfterInput;
        AutoInsertToggle.IsOn = config.AutoInsertAfterTranscription;
        LanguageBox.SelectedIndex = IndexForSetting(config.Language);
        CodexProfileBox.Text = config.ProfilePath;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!HotkeyDefinition.TryParse(HotkeyBox.Text, out var hotkeyDefinition, out var validationError))
        {
            StatusText.Text = validationError;
            return;
        }

        var previousHotkey = config.Hotkey;
        var previousAudioDevice = config.AudioDeviceNumber;
        var previousLanguage = config.Language;
        var previousProfilePath = config.ProfilePath;
        var previousShowAfterInput = config.ShowAfterInput;
        var previousAutoInsert = config.AutoInsertAfterTranscription;
        config.AudioDeviceNumber = Math.Max(0, MicrophoneBox.SelectedIndex);
        config.Hotkey = hotkeyDefinition.Display;
        config.ShowAfterInput = ShowAfterInputToggle.IsOn;
        config.AutoInsertAfterTranscription = AutoInsertToggle.IsOn;
        config.Language = SettingForIndex(LanguageBox.SelectedIndex);
        var resolvedProfile = codexProfiles.ResolveProfilePath(CodexProfileBox.Text);
        config.ProfilePath = codexProfiles.ToStoredPath(resolvedProfile);
        var applyError = settingsApplied(config);
        if (applyError is not null)
        {
            config.Hotkey = previousHotkey;
            config.AudioDeviceNumber = previousAudioDevice;
            config.Language = previousLanguage;
            config.ProfilePath = previousProfilePath;
            config.ShowAfterInput = previousShowAfterInput;
            config.AutoInsertAfterTranscription = previousAutoInsert;
            HotkeyBox.Text = previousHotkey;
            MicrophoneBox.SelectedIndex = previousAudioDevice;
            LanguageBox.SelectedIndex = IndexForSetting(previousLanguage);
            CodexProfileBox.Text = previousProfilePath;
            ShowAfterInputToggle.IsOn = previousShowAfterInput;
            AutoInsertToggle.IsOn = previousAutoInsert;
            StatusText.Text = applyError;
            return;
        }

        config.Save();
        HotkeyBox.Text = hotkeyDefinition.Display;
        CodexProfileBox.Text = config.ProfilePath;
        ApplyLocalization();
        UpdateCodexStatus();
        StatusText.Text = LocalizationService.Get("SettingsSaved");
    }

    private void UpdateCodexStatus()
    {
        var profilePath = codexProfiles.ResolveProfilePath(CodexProfileBox.Text);
        if (codexProfiles.IsLoginInProgress(profilePath))
        {
            CodexStatusText.Text = LocalizationService.Get("CodexStatusWaiting");
            return;
        }

        var info = codexProfiles.ReadAuth(profilePath);
        var now = DateTimeOffset.UtcNow;
        CodexStatusText.Text = info.Status switch
        {
            CodexAuthStatus.ChatGpt when info.IsExpired(now) => LocalizationService.Get("CodexStatusExpired"),
            CodexAuthStatus.ChatGpt when info.AccessTokenExpiresAt is { } expiresAt =>
                LocalizationService.Format(
                    "CodexStatusChatGpt",
                    expiresAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm")),
            CodexAuthStatus.ChatGpt => LocalizationService.Get("CodexStatusChatGptUnknown"),
            CodexAuthStatus.ApiKey => LocalizationService.Get("CodexStatusApiKey"),
            CodexAuthStatus.Invalid => LocalizationService.Get("CodexStatusInvalid"),
            _ => LocalizationService.Get("CodexStatusMissing"),
        };
        CodexLoginButton.Content = LocalizationService.Get(
            info.Status == CodexAuthStatus.ChatGpt ? "CodexSignInAgain" : "CodexSignIn");
    }

    internal void RefreshCodexStatus()
    {
        DispatcherQueue.TryEnqueue(UpdateCodexStatus);
    }

    private async void CodexBrowse_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var picker = new FolderPicker();
            picker.FileTypeFilter.Add("*");
            InitializeWithWindow.Initialize(picker, hwnd);
            var folder = await picker.PickSingleFolderAsync();
            if (folder is null)
            {
                return;
            }

            CodexProfileBox.Text = folder.Path;
            UpdateCodexStatus();
        }
        catch (Exception error)
        {
            StatusText.Text = error.Message;
        }
    }

    private async void CodexLogin_Click(object sender, RoutedEventArgs e)
    {
        if (loginInProgress)
        {
            return;
        }

        var profilePath = codexProfiles.ResolveProfilePath(CodexProfileBox.Text);
        var previousProfilePath = config.ProfilePath;
        config.ProfilePath = codexProfiles.ToStoredPath(profilePath);
        var applyError = settingsApplied(config);
        if (applyError is not null)
        {
            config.ProfilePath = previousProfilePath;
            CodexProfileBox.Text = previousProfilePath;
            StatusText.Text = applyError;
            CodexStatusText.Text = applyError;
            return;
        }

        config.Save();
        CodexProfileBox.Text = config.ProfilePath;
        UpdateCodexStatus();
        loginInProgress = true;
        loginCancellation = new CancellationTokenSource();
        CodexLoginButton.IsEnabled = false;
        CodexStatusText.Text = LocalizationService.Get("CodexStatusWaiting");
        StatusText.Text = string.Empty;
        try
        {
            var result = await codexProfiles.SignInAsync(profilePath, loginCancellation.Token);
            UpdateCodexStatus();
            StatusText.Text = result.Success
                ? LocalizationService.Get("CodexSignInSuccess")
                : LocalizationService.Format(
                    "CodexLoginFailed",
                    result.ErrorMessage ?? LocalizationService.Get("CodexStatusMissing"));
        }
        catch (OperationCanceledException)
        {
            UpdateCodexStatus();
            StatusText.Text = LocalizationService.Get("CodexSignInCancelled");
        }
        catch (Exception error)
        {
            UpdateCodexStatus();
            StatusText.Text = LocalizationService.Format("CodexLoginFailed", error.Message);
        }
        finally
        {
            loginInProgress = false;
            loginCancellation?.Dispose();
            loginCancellation = null;
            CodexLoginButton.IsEnabled = true;
            UpdateCodexStatus();
        }
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        config.DarkMode = !config.DarkMode;
        config.Save();
        ApplyTheme();
        _ = settingsApplied(config);
    }

    private void HistoryStore_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(ReloadHistory);
    }

    private void ReloadHistory()
    {
        var copyTooltip = LocalizationService.Get("Copy");
        var items = historyStore.Snapshot()
            .Select(entry => new HistoryViewItem(
                entry.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                entry.Text,
                copyTooltip))
            .ToArray();
        HistoryList.ItemsSource = items;
        EmptyHistoryText.Visibility = items.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void CopyHistory_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string text } || string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        if (!ClipboardService.TrySetText(text, out var error))
        {
            StatusText.Text = LocalizationService.Format("CopyFailed", error);
        }
    }

    private void ClearHistory_Click(object sender, RoutedEventArgs e)
    {
        historyStore.Clear();
    }

    private void ApplyTheme()
    {
        Root.RequestedTheme = config.DarkMode ? ElementTheme.Dark : ElementTheme.Light;
        ThemeIcon.Glyph = config.DarkMode ? "\uE706" : "\uE708";
        var background = new LinearGradientBrush
        {
            StartPoint = new Windows.Foundation.Point(0, 0),
            EndPoint = new Windows.Foundation.Point(1, 1),
        };
        if (config.DarkMode)
        {
            background.GradientStops.Add(new GradientStop { Color = Windows.UI.Color.FromArgb(238, 32, 43, 57), Offset = 0 });
            background.GradientStops.Add(new GradientStop { Color = Windows.UI.Color.FromArgb(242, 18, 27, 38), Offset = 1 });
            appWindow.TitleBar.ButtonForegroundColor = Windows.UI.Color.FromArgb(255, 225, 235, 248);
        }
        else
        {
            background.GradientStops.Add(new GradientStop { Color = Windows.UI.Color.FromArgb(242, 255, 255, 255), Offset = 0 });
            background.GradientStops.Add(new GradientStop { Color = Windows.UI.Color.FromArgb(238, 241, 246, 252), Offset = 1 });
            appWindow.TitleBar.ButtonForegroundColor = Windows.UI.Color.FromArgb(255, 34, 48, 66);
        }
        Root.Background = background;
    }

    private const int VkShift = 0x10;
    private const int VkControl = 0x11;
    private const int VkMenu = 0x12;
    private const int VkLeftWindows = 0x5B;
    private const int VkRightWindows = 0x5C;

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    private static bool IsKeyDown(int virtualKey) => (GetAsyncKeyState(virtualKey) & 0x8000) != 0;

    private static bool IsModifierKey(uint key) => key is
        0x10 or 0x11 or 0x12
        or 0xA0 or 0xA1 or 0xA2 or 0xA3 or 0xA4 or 0xA5
        or 0x5B or 0x5C;

    private static string? GetHotkeyKeyName(uint virtualKey)
    {
        if (virtualKey is >= 0x41 and <= 0x5A)
        {
            return ((char)virtualKey).ToString();
        }
        if (virtualKey is >= 0x30 and <= 0x39)
        {
            return ((char)virtualKey).ToString();
        }
        if (virtualKey is >= 0x70 and <= 0x87)
        {
            return $"F{virtualKey - 0x70 + 1}";
        }
        return virtualKey == 0x20 ? "Space" : null;
    }

    private void HotkeyBox_PreviewKeyDown(object sender, KeyRoutedEventArgs e)
    {
        var key = (uint)e.Key;
        if (key == 0x09)
        {
            return;
        }

        e.Handled = true;
        if (IsModifierKey(key))
        {
            return;
        }

        var keyName = GetHotkeyKeyName(key);
        if (keyName is null)
        {
            return;
        }

        var parts = new List<string>();
        if (IsKeyDown(VkControl))
        {
            parts.Add("Ctrl");
        }
        if (IsKeyDown(VkMenu))
        {
            parts.Add("Alt");
        }
        if (IsKeyDown(VkShift))
        {
            parts.Add("Shift");
        }
        if (IsKeyDown(VkLeftWindows) || IsKeyDown(VkRightWindows))
        {
            parts.Add("Win");
        }
        if (parts.Count == 0)
        {
            StatusText.Text = LocalizationService.Get("HotkeyNeedModifier");
            return;
        }

        parts.Add(keyName);
        var candidate = string.Join('+', parts);
        if (!HotkeyDefinition.TryParse(candidate, out var definition, out var error))
        {
            StatusText.Text = error;
            return;
        }

        HotkeyBox.Text = definition.Display;
        StatusText.Text = string.Empty;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    public sealed record HistoryViewItem(string DisplayTime, string Text, string CopyTooltip);
}
