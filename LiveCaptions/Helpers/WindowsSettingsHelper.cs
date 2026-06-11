using System.Diagnostics;

namespace LiveCaptions.Helpers;

public static class WindowsSettingsHelper
{
    public static void OpenSoundSettings()
    {
        try
        {
            Process.Start(new ProcessStartInfo("ms-settings:sound")
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            AppLogger.Error("Could not open Windows Sound settings.", ex);
        }
    }
}
