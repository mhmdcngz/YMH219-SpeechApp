namespace YMH219_SpeechApp.Exceptions;

public class MicrophoneNotFoundException : SpeechAppException
{
    public MicrophoneNotFoundException()
        : base("Bilgisayarda kullanılabilir bir mikrofon bulunamadı.\nLütfen bir mikrofon bağlayıp tekrar deneyin.") { }
    
}