using YMH219_SpeechApp.Exceptions;
using YMH219_SpeechApp.Services;

namespace YMH219_SpeechApp;

public partial class MainForm : Form
{
    private ITextToSpeechService? _tts;

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            _tts = new TextToSpeechService();
            _tts.StateChanged += Tts_StateChanged;
            SetStatus($"Hazır. Okuma sesi: {_tts.VoiceName}");
        }
        catch(SpeechAppException ex)
        {
            grpTextToSpeech.Enabled = false;
            ShowError(ex.Message);
        }

        UpdateTtsButtons();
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
        catch(SpeechAppException ex)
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

    private void Tts_StateChanged(object? sender, EventArgs e)
    {
        UpdateTtsButtons();

        switch (_tts.State)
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

    private void UpdateTtsButtons()
    {
        var state = _tts?.State ?? SpeechState.Idle;

        btnSpeak.Enabled = _tts != null && state == SpeechState.Idle;
        btnPauseResume.Enabled = state != SpeechState.Idle;
        btnPauseResume.Text = state == SpeechState.Paused ? "Devam" : "Duraklat";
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
    }
}