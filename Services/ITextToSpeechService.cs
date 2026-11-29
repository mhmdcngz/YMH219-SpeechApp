namespace YMH219_SpeechApp.Services;

public enum SpeechState
{
    Idle,
    Speaking,
    Paused
}

public interface ITextToSpeechService : IDisposable
{
    SpeechState State { get; }
    string VoiceName { get; }
    event EventHandler? StateChanged;

    Task SpeakAsync(string text);
    void Pause();
    void Resume();
    void Stop();
}