namespace Voltura.HardTop.Platform;

public sealed record Preferences
{
    public const string DefaultPickerShortcut = "Ctrl+Alt+Z";
    public const string DefaultToggleShortcut = "Ctrl+Alt+T";

    public string Language { get; set; } = "system";
    public string Theme { get; set; } = "system";
    public string PickerShortcut { get; set; } = DefaultPickerShortcut;
    public string ToggleShortcut { get; set; } = DefaultToggleShortcut;
    public bool AutomaticUpdates { get; set; } = true;
    public bool Introduced
    {
        get; set;
    }
    public int OpacityPercent { get; set; } = 100;
}

