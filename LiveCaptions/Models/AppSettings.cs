namespace LiveCaptions.Models;

public sealed class AppSettings
{
    public const double DefaultSubtitleFontSize = 52;

    public double SubtitleFontSize { get; set; } = DefaultSubtitleFontSize;
    public UserPreferences UserPreferences { get; set; } = new();
}
