using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Voltura.HardTop.Platform;

namespace Voltura.HardTop.Ui;

public partial class ShortcutEditor : System.Windows.Controls.UserControl
{
    private sealed record KeycapItem(string Label, bool HasSeparator);

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(nameof(Text), typeof(string), typeof(ShortcutEditor),
        new FrameworkPropertyMetadata(Preferences.DefaultPickerShortcut, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            (owner, _) => ((ShortcutEditor)owner).RefreshText()));
    private ShortcutCapture? capture;
    public event Action? TextChanged;
    public bool IsCapturing
    {
        get; private set;
    }
    public string Text
    {
        get => (string)GetValue(TextProperty); set => SetValue(TextProperty, value);
    }

    public ShortcutEditor()
    {
        InitializeComponent();
        RefreshText();
        Unloaded += (_, _) => EndCapture();
        IsVisibleChanged += (_, _) => { if (!IsVisible) EndCapture(); };
    }
    private void RefreshText()
    {
        if (Combination is null)
            return;
        Combination.Visibility = IsCapturing ? Visibility.Collapsed : Visibility.Visible;
        CapturePrompt.Visibility = IsCapturing ? Visibility.Visible : Visibility.Collapsed;
        System.Windows.Automation.AutomationProperties.SetItemStatus(CaptureButton, IsCapturing ? CapturePrompt.Text : string.Empty);
        Combination.ItemsSource = Text.Split('+', StringSplitOptions.TrimEntries)
            .Select((label, index) => new KeycapItem(label, index > 0)).ToArray();
        TextChanged?.Invoke();
    }
    private void BeginCapture(object sender, RoutedEventArgs e)
    {
        EndCapture();
        var window = Window.GetWindow(this);
        if (window is null)
            return;
        IsCapturing = true;
        RefreshText();
        try
        {
            ShortcutCapture? session = null;
            session = new ShortcutCapture(new WindowInteropHelper(window).Handle, gesture =>
                Dispatcher.BeginInvoke(() =>
                {
                    if (capture == session)
                        Complete(gesture);
                }), action => Dispatcher.BeginInvoke(action));
            capture = session;
        }
        catch (System.ComponentModel.Win32Exception) { EndCapture(); }
    }
    private void Complete(HotkeyGesture? gesture)
    {
        if (gesture is { } value)
        {
            var names = new List<string>();
            if ((value.Modifiers & 2) != 0)
                names.Add("Ctrl");
            if ((value.Modifiers & 1) != 0)
                names.Add("Alt");
            if ((value.Modifiers & 4) != 0)
                names.Add("Shift");
            if ((value.Modifiers & 8) != 0)
                names.Add("Win");
            names.Add(KeyInterop.KeyFromVirtualKey((int)value.Key).ToString());
            var candidate = string.Join('+', names);
            if (HotkeyGesture.TryParse(candidate, out _))
                SetCurrentValue(TextProperty, candidate);
        }
        IsCapturing = false;
        RefreshText();
    }
    private void CaptureLostFocus(object sender, KeyboardFocusChangedEventArgs e) => EndCapture();
    internal void EndCapture()
    {
        capture?.Dispose();
        capture = null;
        IsCapturing = false;
        RefreshText();
    }
}
