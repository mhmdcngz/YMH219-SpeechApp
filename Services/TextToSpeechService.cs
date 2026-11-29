using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;
using YMH219_SpeechApp.Exceptions;

namespace YMH219_SpeechApp.Services;

public class TextToSpeechService : ITextToSpeechService
{
    private const string PreferredLanguage = "tr-TR";
    private readonly SpeechSynthesizer _synthesizer;
    private readonly MediaPlayer _player;
    private readonly SynchronizationContext? _uiContext;
    private SpeechSynthesisStream? _currentStream;
    public SpeechState State { get; private set; } = SpeechState.Idle;
    public string VoiceName => _synthesizer.Voice.DisplayName;
    public event EventHandler? StateChanged;

    public TextToSpeechService()
    {
        _uiContext = SynchronizationContext.Current;

        if(SpeechSynthesizer.AllVoices.Count == 0)
        {
            throw new VoiceNotFoundException();
        }

        _synthesizer = new SpeechSynthesizer();

        var turkishVoice = SpeechSynthesizer.AllVoices.FirstOrDefault(v => v.Language == PreferredLanguage);

        if(turkishVoice != null)
        {
            _synthesizer.Voice = turkishVoice;
        }

        _player = new MediaPlayer();
        _player.MediaEnded += (sender, args) => SetState(SpeechState.Idle);
        _player.MediaFailed += (sender, args) => SetState(SpeechState.Idle);
    }

    public async Task SpeakAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new SpeechAppException("Okunacak metin boş. Lütfen önce bir metin yazın.");
        }

        Stop();

        try
        {
            _currentStream = await _synthesizer.SynthesizeTextToStreamAsync(text);
        }
        catch(Exception ex)
        {
            throw new SpeechAppException("Metin sese dönüştürülemedi.", ex);
        }

        _player.Source = MediaSource.CreateFromStream(_currentStream, _currentStream.ContentType);
        _player.Play();
        SetState(SpeechState.Speaking);
    }

    public void Pause()
    {
        if(State != SpeechState.Speaking)
            return;

        _player.Pause();
        SetState(SpeechState.Paused);
    }

    public void Resume()
    {
        if (State != SpeechState.Paused)
            return;

        _player.Play();
        SetState(SpeechState.Speaking);
    }

    public void Stop()
    {
        _player.Pause();
        _player.Source = null;
        _currentStream?.Dispose();
        _currentStream = null;
        SetState(SpeechState.Idle);
    }

    private void SetState(SpeechState newState)
    {
        if (State == newState)
            return;

        State = newState;

        if (_uiContext != null)
            _uiContext.Post(_ => StateChanged?.Invoke(this, EventArgs.Empty), null);
        else
            StateChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        Stop();
        _player.Dispose();
        _synthesizer.Dispose();
    }
}