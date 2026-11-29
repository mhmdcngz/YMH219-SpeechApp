namespace YMH219_SpeechApp.Exceptions;

public class VoiceNotFoundException : SpeechAppException
{
    public VoiceNotFoundException()
        : base("Bilgisayarda kurulu bir metin okuma sesi bulunamadı.\nWindows Ayarları > Saat ve dil > Konuşma bölümünden bir ses ekleyin.") { }

}