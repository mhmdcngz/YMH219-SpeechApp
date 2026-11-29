namespace YMH219_SpeechApp.Exceptions;

public class SpeechAppException : Exception
{
    public SpeechAppException(string message) : base(message) { }

    public SpeechAppException(string message, Exception innerException)
        : base(message, innerException) { }
}