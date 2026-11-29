namespace YMH219_SpeechApp.Exceptions;

public class ModelNotFoundException : SpeechAppException
{
    public string ModelPath { get; }

    public ModelNotFoundException(string modelPath)
        : base($"Konuşma tanıma modeli bulunamadı:\n{modelPath}\n\nModeli README'deki adımlarla indirip bu klasöre çıkarın.")
    {
        ModelPath = modelPath;
    }
}