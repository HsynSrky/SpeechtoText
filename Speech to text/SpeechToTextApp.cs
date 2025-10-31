using System;
using System.Drawing;
using System.IO;
using System.Speech.Recognition;
using System.Windows.Forms;

namespace SpeechToTextApp
{
    public class SpeechToTextForm : Form
    {
        private Label titleLabel;
        private TextBox transcriptionTextBox;
        private Button startRecordingButton;
        private Button stopRecordingButton;
        private Button saveTextButton;
        private Label statusLabel;
        
        private SpeechRecognitionEngine recognizer;
        private bool isRecording = false;

        public SpeechToTextForm()
        {
            InitializeComponents();
            InitializeSpeechRecognition();
        }

        private void InitializeComponents()
        {
            // Form ayarları
            this.Text = "Speech to Text Uygulaması";
            this.Size = new Size(800, 600);
            this.BackColor = Color.WhiteSmoke;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Başlık etiketi
            titleLabel = new Label
            {
                Text = "Speech-to-Text",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };

            // Durum etiketi
            statusLabel = new Label
            {
                Text = "Hazır",
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom,
                Height = 30,
                ForeColor = Color.Gray
            };

            // Metin kutusu
            transcriptionTextBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.White
            };

            // Butonlar için panel
            Panel buttonPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Bottom,
                BackColor = Color.WhiteSmoke
            };

            // Kayıt başlatma butonu
            startRecordingButton = new Button
            {
                Text = "🎤 Kaydı Başlat",
                Size = new Size(150, 40),
                Location = new Point(120, 10),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.LightGreen,
                FlatStyle = FlatStyle.Flat
            };
            startRecordingButton.Click += StartRecording_Click;

            // Kayıt durdurma butonu
            stopRecordingButton = new Button
            {
                Text = "⏹️ Kaydı Durdur",
                Size = new Size(150, 40),
                Location = new Point(320, 10),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.LightCoral,
                Enabled = false,
                FlatStyle = FlatStyle.Flat
            };
            stopRecordingButton.Click += StopRecording_Click;

            // Metin kaydetme butonu
            saveTextButton = new Button
            {
                Text = "💾 Metni Kaydet",
                Size = new Size(150, 40),
                Location = new Point(520, 10),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.LightBlue,
                FlatStyle = FlatStyle.Flat
            };
            saveTextButton.Click += SaveText_Click;

            // Kontrolleri forma ekleme
            buttonPanel.Controls.Add(startRecordingButton);
            buttonPanel.Controls.Add(stopRecordingButton);
            buttonPanel.Controls.Add(saveTextButton);

            this.Controls.Add(transcriptionTextBox);
            this.Controls.Add(titleLabel);
            this.Controls.Add(buttonPanel);
            this.Controls.Add(statusLabel);
        }

        private void InitializeSpeechRecognition()
        {
            try
            {
                // Türkçe dil desteği için
                foreach (RecognizerInfo ri in SpeechRecognitionEngine.InstalledRecognizers())
                {
                    if (ri.Culture.Name.Equals("tr-TR"))
                    {
                        recognizer = new SpeechRecognitionEngine(ri);
                        break;
                    }
                }

                // Eğer Türkçe dil desteği bulunamazsa varsayılan dili kullan
                if (recognizer == null)
                {
                    recognizer = new SpeechRecognitionEngine();
                    statusLabel.Text = "Türkçe dil desteği bulunamadı, varsayılan dil kullanılıyor.";
                }

                // Dil modeli ve dilbilgisi kuralları
                recognizer.LoadGrammar(new DictationGrammar());
                
                // Olayları tanımla
                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.RecognizeCompleted += Recognizer_RecognizeCompleted;
                recognizer.RecognizerUpdateReached += Recognizer_RecognizerUpdateReached;
                
                // Mikrofon ayarları
                recognizer.SetInputToDefaultAudioDevice();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Konuşma tanıma sistemi başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Konuşma tanıma sistemi başlatılamadı!";
                startRecordingButton.Enabled = false;
            }
        }

        private void StartRecording_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isRecording)
                {
                    recognizer.RecognizeAsync(RecognizeMode.Multiple);
                    isRecording = true;
                    statusLabel.Text = "Dinleniyor...";
                    statusLabel.ForeColor = Color.Green;
                    startRecordingButton.Enabled = false;
                    stopRecordingButton.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt başlatılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Kayıt başlatılamadı!";
                statusLabel.ForeColor = Color.Red;
            }
        }

        private void StopRecording_Click(object sender, EventArgs e)
        {
            try
            {
                if (isRecording)
                {
                    recognizer.RecognizeAsyncStop();
                    isRecording = false;
                    statusLabel.Text = "Kayıt durduruldu";
                    statusLabel.ForeColor = Color.Gray;
                    startRecordingButton.Enabled = true;
                    stopRecordingButton.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kayıt durdurulamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveText_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(transcriptionTextBox.Text))
                {
                    MessageBox.Show("Kaydedilecek metin bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Metin Dosyası (*.txt)|*.txt",
                    Title = "Metni Kaydet",
                    DefaultExt = "txt",
                    AddExtension = true
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveFileDialog.FileName, transcriptionTextBox.Text);
                    statusLabel.Text = "Metin başarıyla kaydedildi";
                    MessageBox.Show("Metin başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Metin kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result != null && e.Result.Text.Length > 0)
            {
                transcriptionTextBox.AppendText(e.Result.Text + " ");
            }
        }

        private void Recognizer_RecognizeCompleted(object sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                MessageBox.Show($"Konuşma tanıma hatası: {e.Error.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                statusLabel.Text = "Konuşma tanıma hatası!";
                statusLabel.ForeColor = Color.Red;
            }
        }

        private void Recognizer_RecognizerUpdateReached(object sender, RecognizerUpdateReachedEventArgs e)
        {
            // Tanıma motoru güncellemesi gerektiğinde
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (recognizer != null)
            {
                if (isRecording)
                {
                    recognizer.RecognizeAsyncStop();
                }
                recognizer.Dispose();
            }
            base.OnFormClosing(e);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SpeechToTextForm());
        }
    }
}