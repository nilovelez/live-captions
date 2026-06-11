using NAudio.CoreAudioApi;

namespace LiveCaptions.Helpers;

/// <summary>
/// Queries the Windows default capture endpoint used by SetInputToDefaultAudioDevice().
/// </summary>
public static class AudioInputHelper
{
    public static string GetDefaultInputDeviceName()
    {
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
            return device.FriendlyName;
        }
        catch (Exception ex)
        {
            AppLogger.Error("Could not query default audio input device.", ex);
            return "Default microphone (unavailable)";
        }
    }
}
