using System.Text.Json;
using NAudio.Wave;
using Vosk;
using YMH219_SpeechApp.Exceptions;

namespace YMH219_SpeechApp.Services;

public class SpeechToTextService : ISpeechToTextService
{
    private const int SampleRate = 16000;

    private readonly string _modelPath;
    private readonly SynchronizationContext? _uiContext;
    private readonly object _recognizerLock = new();

    private Model? _model;
    private VoskRecognizer? _recognizer;
    private WaveInEvent? _waveIn;
    private bool _anythingRecognized;
    private string _lastPartial = string.Empty;

    public bool IsReady => _model != null;
    public bool IsListening { get; private set; }

    public event EventHandler<string>? PartialResultReceived;
    public event EventHandler<string>? FinalResultReceived;
    public event EventHandler<string>? ErrorOccurred;
    public event EventHandler? ListeningStateChanged;

    public SpeechToTextService(string modelPath)
    {
        _modelPath = modelPath;
        _uiContext = SynchronizationContext.Current;
    }

    public async Task LoadModelAsync()
    {
        if (_model != null)
            return;

        if (!Directory.Exists(_modelPath))
            throw new ModelNotFoundException(_modelPath);

        try
        {
            Vosk.Vosk.SetLogLevel(-1);
            _model = await Task.Run(() => new Model(_modelPath));
        }
        catch (Exception ex)
        {
            throw new SpeechAppException("Konuşma tanıma modeli yüklenemedi. Model dosyaları eksik ya da bozuk olabilir.", ex);
        }
    }

    public void StartListening()
    {
        if (IsListening)
            return;

        if (_model == null)
            throw new SpeechAppException("Konuşma tanıma modeli henüz yüklenmedi.");

        if (WaveInEvent.DeviceCount == 0)
            throw new MicrophoneNotFoundException();

        _recognizer = new VoskRecognizer(_model, SampleRate);
        _anythingRecognized = false;
        _lastPartial = string.Empty;

        _waveIn = new WaveInEvent
        {
            WaveFormat = new WaveFormat(SampleRate, 16, 1),
            BufferMilliseconds = 100
        };
        _waveIn.DataAvailable += WaveIn_DataAvailable;
        _waveIn.RecordingStopped += WaveIn_RecordingStopped;

        try
        {
            _waveIn.StartRecording();
        }
        catch (Exception ex)
        {
            CleanUpRecording();
            throw new SpeechAppException(
                "Mikrofon açılamadı.\nMikrofonun başka bir uygulama tarafından kullanılmadığından ve " +
                "Windows Ayarları > Gizlilik > Mikrofon bölümünde masaüstü uygulamalarına izin verildiğinden emin olun.", ex);
        }

        SetListening(true);
    }

    public void StopListening()
    {
        if (!IsListening)
            return;

        _waveIn?.StopRecording();
    }

    private void WaveIn_DataAvailable(object? sender, WaveInEventArgs e)
    {
        lock (_recognizerLock)
        {
            if (_recognizer == null)
                return;

            if (_recognizer.AcceptWaveform(e.Buffer, e.BytesRecorded))
            {
                HandleFinalJson(_recognizer.Result());
            }
            else
            {
                var partial = ReadJsonText(_recognizer.PartialResult(), "partial");
                if (partial != _lastPartial)
                {
                    _lastPartial = partial;
                    Raise(PartialResultReceived, partial);
                }
            }
        }
    }

    private void WaveIn_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        lock (_recognizerLock)
        {
            if (_recognizer != null)
                HandleFinalJson(_recognizer.FinalResult());
        }

        var nothingRecognized = !_anythingRecognized;
        CleanUpRecording();
        SetListening(false);

        if (e.Exception != null)
            Raise(ErrorOccurred, "Mikrofondan ses alınırken bir hata oluştu. Mikrofonun bağlantısı kesilmiş olabilir.");
        else if (nothingRecognized)
            Raise(ErrorOccurred, "Ses tanınamadı.\nLütfen mikrofona yakın ve net konuşup tekrar deneyin.");
    }

    private void HandleFinalJson(string json)
    {
        var text = ReadJsonText(json, "text");
        _lastPartial = string.Empty;
        Raise(PartialResultReceived, string.Empty);

        if (string.IsNullOrWhiteSpace(text))
            return;

        _anythingRecognized = true;
        Raise(FinalResultReceived, text);
    }

    private static string ReadJsonText(string json, string propertyName)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(propertyName, out var value)
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    private void SetListening(bool listening)
    {
        IsListening = listening;
        Post(() => ListeningStateChanged?.Invoke(this, EventArgs.Empty));
    }

    private void Raise(EventHandler<string>? handler, string value)
    {
        if (handler != null)
            Post(() => handler(this, value));
    }

    private void Post(Action action)
    {
        if (_uiContext != null)
            _uiContext.Post(_ => action(), null);
        else
            action();
    }

    private void CleanUpRecording()
    {
        if (_waveIn != null)
        {
            _waveIn.DataAvailable -= WaveIn_DataAvailable;
            _waveIn.RecordingStopped -= WaveIn_RecordingStopped;
            _waveIn.Dispose();
            _waveIn = null;
        }

        lock (_recognizerLock)
        {
            _recognizer?.Dispose();
            _recognizer = null;
        }
    }

    public void Dispose()
    {
        CleanUpRecording();
        IsListening = false;
        _model?.Dispose();
        _model = null;
    }
}
