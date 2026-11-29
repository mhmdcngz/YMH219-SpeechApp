namespace YMH219_SpeechApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpTextToSpeech = new GroupBox();
            btnClear = new Button();
            btnPauseResume = new Button();
            btnSpeak = new Button();
            txtInput = new TextBox();
            grpSpeechToText = new GroupBox();
            btnClearRecognized = new Button();
            btnListen = new Button();
            lblPartial = new Label();
            txtRecognized = new TextBox();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            grpTextToSpeech.SuspendLayout();
            grpSpeechToText.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // grpTextToSpeech
            //
            grpTextToSpeech.Controls.Add(btnClear);
            grpTextToSpeech.Controls.Add(btnPauseResume);
            grpTextToSpeech.Controls.Add(btnSpeak);
            grpTextToSpeech.Controls.Add(txtInput);
            grpTextToSpeech.Location = new Point(12, 12);
            grpTextToSpeech.Name = "grpTextToSpeech";
            grpTextToSpeech.Size = new Size(600, 240);
            grpTextToSpeech.TabIndex = 0;
            grpTextToSpeech.TabStop = false;
            grpTextToSpeech.Text = "Metinden Sese";
            //
            // btnClear
            //
            btnClear.Location = new Point(275, 192);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 34);
            btnClear.TabIndex = 3;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // btnPauseResume
            //
            btnPauseResume.Location = new Point(145, 192);
            btnPauseResume.Name = "btnPauseResume";
            btnPauseResume.Size = new Size(120, 34);
            btnPauseResume.TabIndex = 2;
            btnPauseResume.Text = "Duraklat";
            btnPauseResume.UseVisualStyleBackColor = true;
            btnPauseResume.Click += btnPauseResume_Click;
            //
            // btnSpeak
            //
            btnSpeak.Location = new Point(15, 192);
            btnSpeak.Name = "btnSpeak";
            btnSpeak.Size = new Size(120, 34);
            btnSpeak.TabIndex = 1;
            btnSpeak.Text = "Okut";
            btnSpeak.UseVisualStyleBackColor = true;
            btnSpeak.Click += btnSpeak_Click;
            //
            // txtInput
            //
            txtInput.Location = new Point(15, 30);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(570, 150);
            txtInput.TabIndex = 0;
            //
            // grpSpeechToText
            //
            grpSpeechToText.Controls.Add(btnClearRecognized);
            grpSpeechToText.Controls.Add(btnListen);
            grpSpeechToText.Controls.Add(lblPartial);
            grpSpeechToText.Controls.Add(txtRecognized);
            grpSpeechToText.Location = new Point(12, 264);
            grpSpeechToText.Name = "grpSpeechToText";
            grpSpeechToText.Size = new Size(600, 260);
            grpSpeechToText.TabIndex = 1;
            grpSpeechToText.TabStop = false;
            grpSpeechToText.Text = "Sesten Metne";
            //
            // btnClearRecognized
            //
            btnClearRecognized.Location = new Point(185, 210);
            btnClearRecognized.Name = "btnClearRecognized";
            btnClearRecognized.Size = new Size(120, 34);
            btnClearRecognized.TabIndex = 2;
            btnClearRecognized.Text = "Temizle";
            btnClearRecognized.UseVisualStyleBackColor = true;
            //
            // btnListen
            //
            btnListen.Location = new Point(15, 210);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(160, 34);
            btnListen.TabIndex = 1;
            btnListen.Text = "Dinlemeye Başla";
            btnListen.UseVisualStyleBackColor = true;
            //
            // lblPartial
            //
            lblPartial.ForeColor = Color.Gray;
            lblPartial.Location = new Point(15, 178);
            lblPartial.Name = "lblPartial";
            lblPartial.Size = new Size(570, 22);
            lblPartial.TabIndex = 3;
            //
            // txtRecognized
            //
            txtRecognized.Location = new Point(15, 30);
            txtRecognized.Multiline = true;
            txtRecognized.Name = "txtRecognized";
            txtRecognized.ScrollBars = ScrollBars.Vertical;
            txtRecognized.Size = new Size(570, 140);
            txtRecognized.TabIndex = 0;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 538);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(624, 22);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(38, 17);
            lblStatus.Text = "Hazır";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 560);
            Controls.Add(statusStrip1);
            Controls.Add(grpSpeechToText);
            Controls.Add(grpTextToSpeech);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Konuşma Uygulaması";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            grpTextToSpeech.ResumeLayout(false);
            grpTextToSpeech.PerformLayout();
            grpSpeechToText.ResumeLayout(false);
            grpSpeechToText.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpTextToSpeech;
        private Button btnClear;
        private Button btnPauseResume;
        private Button btnSpeak;
        private TextBox txtInput;
        private GroupBox grpSpeechToText;
        private Button btnClearRecognized;
        private Button btnListen;
        private Label lblPartial;
        private TextBox txtRecognized;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
    }
}
