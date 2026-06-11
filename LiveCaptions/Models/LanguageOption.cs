namespace LiveCaptions.Models;

/// <summary>
/// Maps a UI language choice to a speech-recognition culture.
/// Add entries in appsettings.json to extend supported languages.
/// </summary>
public sealed class LanguageOption
{
    public string DisplayName { get; set; } = string.Empty;
    public string CultureName { get; set; } = "en-US";
}
