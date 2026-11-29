namespace YMH219_SpeechApp.Services;

public interface ISpeechToTextService : IDisposable
{
    bool IsReady { get; }
    bool IsListening { get; }

    event EventHandler<string>? PartialResultReceived;
    event EventHandler<string>? FinalResultReceived;
    event EventHandler<string>? ErrorOccurred;
    event EventHandler? ListeningStateChanged;

    Task LoadModelAsync();
    void StartListening();
    void StopListening();
}
