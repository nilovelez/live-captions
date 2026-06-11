using System.IO;
using System.Text.Json;
using LiveCaptions.Helpers;
using LiveCaptions.Models;

namespace LiveCaptions.Services;

/// <summary>
/// Loads and persists appsettings.json (including UserPreferences).
/// Falls back to appsettings.json.dist when the local file does not exist.
/// </summary>
public sealed class AppSettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = null
    };

    private readonly string _settingsPath;
    private readonly string _distPath;

    public AppSettings Current { get; private set; } = new();

    public AppSettingsService()
    {
        var baseDir = AppContext.BaseDirectory;
        _settingsPath = Path.Combine(baseDir, "appsettings.json");
        _distPath = Path.Combine(baseDir, "appsettings.json.dist");
    }

    public void Load()
    {
        var sourcePath = File.Exists(_settingsPath) ? _settingsPath : _distPath;

        try
        {
            var json = File.ReadAllText(sourcePath);
            Current = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
        }
        catch (Exception ex)
        {
            AppLogger.Error("Failed to load app settings.", ex);
            Current = new AppSettings();
            return;
        }

        Current.UserPreferences ??= new UserPreferences();

        if (Current.SubtitleFontSize <= 0)
            Current.SubtitleFontSize = AppSettings.DefaultSubtitleFontSize;
    }

    public void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(Current, JsonOptions);
            File.WriteAllText(_settingsPath, json);
            AppLogger.Info("App settings saved.");
        }
        catch (Exception ex)
        {
            AppLogger.Error("Failed to save app settings.", ex);
            throw;
        }
    }
}
