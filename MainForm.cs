using YMH219_SpeechApp.Exceptions;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp;

public partial class MainForm : Form
{
    private const string ModelFolderName = "vosk-model-small-tr-0.3";

    private ITextToSpeechService? _tts;
    private ISpeechToTextService? _stt;

    public MainForm()
    {
        InitializeComponent();
    }

    private async void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            _tts = new TextToSpeechService();
            _tts.StateChanged += Tts_StateChanged;
        }
        catch (SpeechAppException ex)
        {
            grpTextToSpeech.Enabled = false;
            ShowError(ex.Message);
        }

        UpdateTtsButtons();

        btnListen.Click += btnListen_Click;
        btnClearRecognized.Click += btnClearRecognized_Click;

        await InitializeSpeechToTextAsync();
    }

    private async Task InitializeSpeechToTextAsync()
    {
        var modelPath = Path.Combine(AppContext.BaseDirectory, "Models", ModelFolderName);

        _stt = new SpeechToTextService(modelPath);
        _stt.PartialResultReceived += Stt_PartialResultReceived;
        _stt.FinalResultReceived += Stt_FinalResultReceived;
        _stt.ErrorOccurred += Stt_ErrorOccurred;
        _stt.ListeningStateChanged += Stt_ListeningStateChanged;

        UpdateSttButtons();
        SetStatus("Konuşma tanıma modeli yükleniyor...");

        try
        {
            await _stt.LoadModelAsync();
            SetStatus($"Hazır. Okuma sesi: {_tts?.VoiceName ?? "yok"}");
        }
        catch (SpeechAppException ex)
        {
            grpSpeechToText.Enabled = false;
            SetStatus("Konuşma tanıma kullanılamıyor.");
            ShowError(ex.Message);
        }

        UpdateSttButtons();
    }

    private async void btnSpeak_Click(object sender, EventArgs e)
    {
        if (_tts == null)
            return;

        try
        {
            btnSpeak.Enabled = false;
            await _tts.SpeakAsync(txtInput.Text);
        }
        catch (SpeechAppException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            UpdateTtsButtons();
        }
    }

    private void btnPauseResume_Click(object sender, EventArgs e)
    {
        if (_tts == null)
            return;

        if (_tts.State == SpeechState.Speaking)
            _tts.Pause();
        else if (_tts.State == SpeechState.Paused)
            _tts.Resume();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        _tts?.Stop();
        txtInput.Clear();
        txtInput.Focus();
        SetStatus("Metin Temizlendi.");
    }

    private void btnListen_Click(object? sender, EventArgs e)
    {
        if (_stt == null)
            return;

        try
        {
            if (_stt.IsListening)
            {
                _stt.StopListening();
            }
            else
            {
                _tts?.Stop();
                _stt.StartListening();
            }
        }
        catch (SpeechAppException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void btnClearRecognized_Click(object? sender, EventArgs e)
    {
        txtRecognized.Clear();
        lblPartial.Text = string.Empty;
        SetStatus("Tanınan metin temizlendi.");
    }

    private void Tts_StateChanged(object? sender, EventArgs e)
    {
        UpdateTtsButtons();

        switch (_tts?.State)
        {
            case SpeechState.Speaking:
                SetStatus("Okunuyor...");
                break;
            case SpeechState.Paused:
                SetStatus("Okuma duraklatıldı.");
                break;
            case SpeechState.Idle:
                SetStatus("Okuma bitti.");
                break;
        }
    }

    private void Stt_PartialResultReceived(object? sender, string text)
    {
        lblPartial.Text = text;
    }

    private void Stt_FinalResultReceived(object? sender, string text)
    {
        if (txtRecognized.TextLength > 0)
            txtRecognized.AppendText(" ");

        txtRecognized.AppendText(text);
    }

    private void Stt_ErrorOccurred(object? sender, string message)
    {
        ShowError(message);
    }

    private void Stt_ListeningStateChanged(object? sender, EventArgs e)
    {
        UpdateSttButtons();

        if (_stt?.IsListening == true)
            SetStatus("Dinleniyor... Konuşun, bitince \"Dinlemeyi Durdur\" butonuna basın.");
        else
            SetStatus("Dinleme durduruldu.");
    }

    private void UpdateTtsButtons()
    {
        var state = _tts?.State ?? SpeechState.Idle;

        btnSpeak.Enabled = _tts != null && state == SpeechState.Idle;
        btnPauseResume.Enabled = state != SpeechState.Idle;
        btnPauseResume.Text = state == SpeechState.Paused ? "Devam" : "Duraklat";
    }

    private void UpdateSttButtons()
    {
        var listening = _stt?.IsListening == true;

        btnListen.Enabled = _stt?.IsReady == true;
        btnListen.Text = listening ? "Dinlemeyi Durdur" : "Dinlemeye Başla";
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _tts?.Dispose();
        _stt?.Dispose();
    }
}
