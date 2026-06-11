using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using LiveCaptions.Helpers;
using LiveCaptions.Models;
using LiveCaptions.Services;

namespace LiveCaptions.ViewModels;

public sealed class MainViewModel : ViewModelBase, IDisposable
{
    private readonly SpeechRecognitionService _speechService;
    private readonly AudioInputMonitor _audioInputMonitor;
    private readonly AppSettingsService _appSettingsService;
    private readonly Dispatcher _dispatcher;

    private string _originalText = string.Empty;
    private string _interimText = string.Empty;
    private string _statusMessage = "Ready. Press Start to begin.";
    private string _audioInputDescription = string.Empty;
    private bool _isListening;
    private bool _isFullScreen;
    private double _subtitleFontSize = AppSettings.DefaultSubtitleFontSize;
    private LanguageOption? _inputLanguage;

    public MainViewModel(
        SpeechRecognitionService speechService,
        AudioInputMonitor audioInputMonitor,
        AppSettingsService appSettingsService)
    {
        _speechService = speechService;
        _audioInputMonitor = audioInputMonitor;
        _appSettingsService = appSettingsService;
        _dispatcher = Application.Current.Dispatcher;

        Languages = new ObservableCollection<LanguageOption>(SpeechLanguageHelper.GetInstalledRecognitionLanguages());
        ApplySettings();

        _speechService.SpeechHypothesized += OnSpeechHypothesized;
        _speechService.SpeechRecognized += OnSpeechRecognized;
        _speechService.ErrorOccurred += OnSpeechError;
        _audioInputMonitor.DefaultInputDeviceChanged += OnDefaultInputDeviceChanged;

        StartCommand = new RelayCommand(StartRecognition, () => !IsListening);
        StopCommand = new RelayCommand(StopRecognition, () => IsListening);
        ToggleFullScreenCommand = new RelayCommand(ToggleFullScreen);
        ClearCommand = new RelayCommand(ClearText);

        RefreshAudioInputDescription();
    }

    public ObservableCollection<LanguageOption> Languages { get; }

    public string DisplayOriginalText =>
        string.IsNullOrWhiteSpace(InterimText) ? OriginalText : $"{OriginalText} {InterimText}".Trim();

    public string OriginalText
    {
        get => _originalText;
        set
        {
            if (SetProperty(ref _originalText, value))
                OnPropertyChanged(nameof(DisplayOriginalText));
        }
    }

    public string InterimText
    {
        get => _interimText;
        set
        {
            if (SetProperty(ref _interimText, value))
                OnPropertyChanged(nameof(DisplayOriginalText));
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string AudioInputDescription
    {
        get => _audioInputDescription;
        set => SetProperty(ref _audioInputDescription, value);
    }

    public bool IsListening
    {
        get => _isListening;
        set
        {
            if (SetProperty(ref _isListening, value))
                OnPropertyChanged(nameof(ShowRecordingIndicator));
        }
    }

    public bool IsFullScreen
    {
        get => _isFullScreen;
        set
        {
            if (SetProperty(ref _isFullScreen, value))
                OnPropertyChanged(nameof(ShowRecordingIndicator));
        }
    }

    public bool ShowRecordingIndicator => IsFullScreen && IsListening;

    public double SubtitleFontSize
    {
        get => _subtitleFontSize;
        private set
        {
            if (SetProperty(ref _subtitleFontSize, value))
                OnPropertyChanged(nameof(SubtitleLineHeight));
        }
    }

    public double SubtitleLineHeight => SubtitleFontSize * (64.0 / AppSettings.DefaultSubtitleFontSize);

    public LanguageOption? InputLanguage
    {
        get => _inputLanguage;
        set
        {
            if (!SetProperty(ref _inputLanguage, value) || value is null)
                return;

            _appSettingsService.Current.UserPreferences.InputLanguageCulture = value.CultureName;
            try
            {
                _appSettingsService.Save();
            }
            catch (Exception ex)
            {
                AppLogger.Error("Failed to save language preference.", ex);
            }

            if (IsListening)
                RestartRecognition("Failed to switch language. Check Windows speech language pack.");
        }
    }

    public RelayCommand StartCommand { get; }
    public RelayCommand StopCommand { get; }
    public RelayCommand ToggleFullScreenCommand { get; }
    public RelayCommand ClearCommand { get; }

    private void StartRecognition()
    {
        if (InputLanguage is null)
        {
            StatusMessage = "Select an input language.";
            return;
        }

        ClearText();
        StatusMessage = "Listening…";
        _speechService.Start(InputLanguage.CultureName);
        IsListening = _speechService.IsListening;

        if (!IsListening)
            StatusMessage = "Failed to start. Check microphone and Windows speech language pack.";
    }

    private void StopRecognition()
    {
        _speechService.Stop();
        IsListening = false;
        InterimText = string.Empty;
        StatusMessage = "Stopped.";
    }

    private void ClearText()
    {
        OriginalText = string.Empty;
        InterimText = string.Empty;
    }

    private void ToggleFullScreen() => IsFullScreen = !IsFullScreen;

    private void ApplySettings()
    {
        var settings = _appSettingsService.Current;
        SubtitleFontSize = settings.SubtitleFontSize > 0
            ? settings.SubtitleFontSize
            : AppSettings.DefaultSubtitleFontSize;

        _inputLanguage = FindLanguage(settings.UserPreferences.InputLanguageCulture)
                         ?? Languages.FirstOrDefault();
        OnPropertyChanged(nameof(InputLanguage));
    }

    private LanguageOption? FindLanguage(string cultureName) =>
        Languages.FirstOrDefault(l =>
            l.CultureName.Equals(cultureName, StringComparison.OrdinalIgnoreCase));

    private void RefreshAudioInputDescription() =>
        AudioInputDescription = $"Audio: {AudioInputHelper.GetDefaultInputDeviceName()}";

    private void OnDefaultInputDeviceChanged(object? sender, EventArgs e) =>
        _dispatcher.BeginInvoke(OnDefaultInputDeviceChangedOnUiThread);

    private void OnDefaultInputDeviceChangedOnUiThread()
    {
        RefreshAudioInputDescription();

        if (IsListening)
            RestartRecognition("Failed to restart after audio device change.");
    }

    private void RestartRecognition(string failureMessage)
    {
        if (InputLanguage is null)
            return;

        InterimText = string.Empty;
        _speechService.Start(InputLanguage.CultureName);
        IsListening = _speechService.IsListening;
        StatusMessage = IsListening ? "Listening…" : failureMessage;
    }

    private void OnSpeechHypothesized(object? sender, string text) =>
        _dispatcher.BeginInvoke(() => InterimText = text);

    private void OnSpeechRecognized(object? sender, string text)
    {
        _dispatcher.BeginInvoke(() =>
        {
            InterimText = string.Empty;
            OriginalText = AppendText(OriginalText, text);
            StatusMessage = "Listening…";
        });
    }

    private void OnSpeechError(object? sender, string message) =>
        _dispatcher.BeginInvoke(() =>
        {
            IsListening = false;
            StatusMessage = message;
        });

    private static string AppendText(string existing, string addition)
    {
        if (string.IsNullOrWhiteSpace(existing))
            return addition.Trim();

        return $"{existing.TrimEnd()} {addition.Trim()}";
    }

    public void Dispose()
    {
        _audioInputMonitor.DefaultInputDeviceChanged -= OnDefaultInputDeviceChanged;
        _speechService.SpeechHypothesized -= OnSpeechHypothesized;
        _speechService.SpeechRecognized -= OnSpeechRecognized;
        _speechService.ErrorOccurred -= OnSpeechError;
        _speechService.Dispose();
    }
}
