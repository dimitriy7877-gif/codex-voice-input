using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using VoiceInput.App.Services;
using VoiceInput.Localization;
using WinRT.Interop;

namespace VoiceInput.App;

public sealed partial class HistoryWindow : Window
{
    private readonly RecognitionHistoryStore historyStore;
    private readonly AppWindow appWindow;
    private readonly bool darkMode;

    public HistoryWindow(RecognitionHistoryStore historyStore, bool darkMode)
    {
        this.historyStore = historyStore;
        this.darkMode = darkMode;
        InitializeComponent();

        var hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        appWindow = AppWindow.GetFromWindowId(windowId);
        ConfigureWindow();
        ApplyLocalization();
        historyStore.Changed += HistoryStore_Changed;
        Closed += (_, _) => historyStore.Changed -= HistoryStore_Changed;
    }

    private void ConfigureWindow()
    {
        appWindow.Resize(new Windows.Graphics.SizeInt32(380, 440));
        if (appWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsResizable = false;
            presenter.IsMaximizable = false;
            presenter.IsAlwaysOnTop = true;
        }

        var displayArea = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
        var workArea = displayArea.WorkArea;
        appWindow.Move(new Windows.Graphics.PointInt32(
            workArea.X + workArea.Width - 380 - 32,
            workArea.Y + workArea.Height - 440 - 96));
    }

    private void ApplyLocalization()
    {
        Title = LocalizationService.Get("HistoryTab");
        ClearHistoryButton.Content = LocalizationService.Get("ClearHistory");
        EmptyHistoryText.Text = LocalizationService.Get("NoHistory");
        Root.RequestedTheme = darkMode ? ElementTheme.Dark : ElementTheme.Light;
        Root.Background = new SolidColorBrush(darkMode
            ? Windows.UI.Color.FromArgb(255, 32, 43, 57)
            : Windows.UI.Color.FromArgb(255, 247, 249, 252));
        ReloadHistory();
    }

    private void ReloadHistory()
    {
        var copyTooltip = LocalizationService.Get("Copy");
        var items = historyStore.Snapshot()
            .Select(entry => new HistoryItem(
                entry.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                entry.Text,
                copyTooltip))
            .ToArray();
        HistoryList.ItemsSource = items;
        EmptyHistoryText.Visibility = items.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void HistoryStore_Changed(object? sender, EventArgs e) =>
        DispatcherQueue.TryEnqueue(ReloadHistory);

    private void CopyHistory_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string text })
        {
            CopyAndClose(text);
        }
    }

    private void HistoryList_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is HistoryItem item)
        {
            CopyAndClose(item.Text);
        }
    }

    private void CopyAndClose(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        if (ClipboardService.TrySetText(text, out var error))
        {
            Close();
            return;
        }

        StatusText.Text = LocalizationService.Format("CopyFailed", error);
    }

    private void ClearHistory_Click(object sender, RoutedEventArgs e) => historyStore.Clear();

    public sealed record HistoryItem(string DisplayTime, string Text, string CopyTooltip);
}
