using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace LiveCaptions.Services;

/// <summary>
/// Listens for Windows default capture device changes (e.g. from Sound settings).
/// </summary>
public sealed class AudioInputMonitor : IDisposable
{
    private readonly MMDeviceEnumerator _enumerator;
    private readonly EndpointNotificationClient _notificationClient;

    public event EventHandler? DefaultInputDeviceChanged;

    public AudioInputMonitor()
    {
        _enumerator = new MMDeviceEnumerator();
        _notificationClient = new EndpointNotificationClient(OnDefaultCaptureDeviceChanged);
        _enumerator.RegisterEndpointNotificationCallback(_notificationClient);
    }

    private void OnDefaultCaptureDeviceChanged() =>
        DefaultInputDeviceChanged?.Invoke(this, EventArgs.Empty);

    public void Dispose()
    {
        _enumerator.UnregisterEndpointNotificationCallback(_notificationClient);
        _enumerator.Dispose();
    }

    private sealed class EndpointNotificationClient(Action onDefaultCaptureChanged) : IMMNotificationClient
    {
        public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId)
        {
            if (flow == DataFlow.Capture && role == Role.Multimedia)
                onDefaultCaptureChanged();
        }

        public void OnDeviceAdded(string deviceId) { }

        public void OnDeviceRemoved(string deviceId) { }

        public void OnDeviceStateChanged(string deviceId, DeviceState newState) { }

        public void OnPropertyValueChanged(string deviceId, PropertyKey key) { }
    }
}
