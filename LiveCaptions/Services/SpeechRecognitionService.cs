using System.Globalization;
using System.Speech.Recognition;
using LiveCaptions.Helpers;

namespace LiveCaptions.Services;

/// <summary>
/// Wraps System.Speech.Recognition.SpeechRecognitionEngine for continuous dictation.
/// Uses the default audio input device and raises events for live subtitle updates.
/// </summary>
public sealed class SpeechRecognitionService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    private bool _isListening;

    public event EventHandler<string>? SpeechHypothesized;
    public event EventHandler<string>? SpeechRecognized;
    public event EventHandler<string>? ErrorOccurred;

    public bool IsListening => _isListening;

    /// <summary>
    /// Initializes the engine with a dictation grammar for the given culture (e.g. en-US, es-ES).
    /// DictationGrammar enables free-form continuous speech, not command-only recognition.
    /// </summary>
    public void Start(string cultureName)
    {
        Stop();

        try
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);
            _engine = new SpeechRecognitionEngine(culture);

            // Continuous free-form dictation (not a fixed command grammar).
            var dictation = new DictationGrammar();
            _engine.LoadGrammar(dictation);

            // Default system microphone.
            _engine.SetInputToDefaultAudioDevice();

            _engine.SpeechHypothesized += OnSpeechHypothesized;
            _engine.SpeechRecognized += OnSpeechRecognized;
            _engine.RecognizeCompleted += OnRecognizeCompleted;

            // Multiple mode keeps listening after each utterance.
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            _isListening = true;

            AppLogger.Info($"Speech recognition started ({cultureName}).");
        }
        catch (Exception ex)
        {
            _isListening = false;
            DisposeEngine();
            var message = "Could not start speech recognition. Check microphone and language pack.";
            AppLogger.Error(message, ex);
            ErrorOccurred?.Invoke(this, message);
        }
    }

    public void Stop()
    {
        if (_engine is null)
        {
            _isListening = false;
            return;
        }

        try
        {
            _engine.RecognizeAsyncCancel();
            _engine.RecognizeAsyncStop();
        }
        catch (Exception ex)
        {
            AppLogger.Warn($"Error while stopping recognition: {ex.Message}");
        }
        finally
        {
            _isListening = false;
            DisposeEngine();
            AppLogger.Info("Speech recognition stopped.");
        }
    }

    // Interim results — updates UI in near real time while the user is still speaking.
    private void OnSpeechHypothesized(object? sender, SpeechHypothesizedEventArgs e)
    {
        var text = e.Result?.Text;
        if (!string.IsNullOrWhiteSpace(text))
            SpeechHypothesized?.Invoke(this, text);
    }

    // Final recognized phrase — triggers translation when enabled.
    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        var text = e.Result?.Text;
        if (!string.IsNullOrWhiteSpace(text))
            SpeechRecognized?.Invoke(this, text);
    }

    private void OnRecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        if (e.Error is not null)
        {
            AppLogger.Error("Recognition session ended with error.", e.Error);
            ErrorOccurred?.Invoke(this, e.Error.Message);
        }

        _isListening = false;
    }

    private void DisposeEngine()
    {
        if (_engine is null)
            return;

        _engine.SpeechHypothesized -= OnSpeechHypothesized;
        _engine.SpeechRecognized -= OnSpeechRecognized;
        _engine.RecognizeCompleted -= OnRecognizeCompleted;
        _engine.Dispose();
        _engine = null;
    }

    public void Dispose() => Stop();
}
