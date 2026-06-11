using System.Globalization;
using System.Speech.Recognition;
using LiveCaptions.Models;

namespace LiveCaptions.Helpers;

/// <summary>
/// Lists cultures available for dictation via System.Speech.Recognition
/// (Windows-installed speech recognition engines).
/// </summary>
public static class SpeechLanguageHelper
{
    public static List<LanguageOption> GetInstalledRecognitionLanguages()
    {
        try
        {
            var languages = SpeechRecognitionEngine.InstalledRecognizers()
                .Select(r => ToLanguageOption(r.Culture))
                .GroupBy(l => l.CultureName, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .OrderBy(l => IsSpanish(l.CultureName) ? 0 : 1)
                .ThenBy(l => l.DisplayName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            if (languages.Count > 0)
                return languages;
        }
        catch (Exception ex)
        {
            AppLogger.Error("Could not enumerate installed speech recognizers.", ex);
        }

        return GetFallbackLanguages();
    }

    private static LanguageOption ToLanguageOption(CultureInfo culture) => new()
    {
        CultureName = culture.Name,
        DisplayName = culture.DisplayName
    };

    private static bool IsSpanish(string cultureName) =>
        cultureName.StartsWith("es", StringComparison.OrdinalIgnoreCase);

    private static List<LanguageOption> GetFallbackLanguages() =>
    [
        new() { DisplayName = "Spanish (Spain)", CultureName = "es-ES" },
        new() { DisplayName = "English (United States)", CultureName = "en-US" }
    ];
}
