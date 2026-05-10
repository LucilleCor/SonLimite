using NAudio.Wave;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SonLimite
{
    public partial class Form1 : Form
    {
        private WaveInEvent _waveIn;
        private float _currentLevel = 0;
        private float _threshold = 0.1f; // Seuil par défaut (10%)

        public Form1()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            if (_waveIn == null)
            {
                // Initialiser la capture audio
                _waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(44100, 1) // 44.1 kHz, mono
                };

                _waveIn.DataAvailable += WaveIn_DataAvailable;
                _waveIn.RecordingStopped += WaveIn_RecordingStopped;

                // Démarrer la capture
                _waveIn.StartRecording();
                statusLabel.Text = "En cours...";
                startButton.Enabled = false;
                stopButton.Enabled = true;
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            if (_waveIn != null)
            {
                _waveIn.StopRecording();
                _waveIn.Dispose();
                _waveIn = null;
                statusLabel.Text = "Arrêté";
                startButton.Enabled = true;
                stopButton.Enabled = false;
                levelBar.Value = 0;
                levelLabel.Text = "Niveau : 0";
            }
        }

        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            // Convertir les données en tableau de floats
            float[] samples = new float[e.BytesRecorded / 2];
            for (int i = 0; i < e.BytesRecorded; i += 2)
            {
                short sample = (short)((e.Buffer[i + 1] << 8) | e.Buffer[i]);
                samples[i / 2] = sample / 32768f; // Normaliser entre -1 et 1
            }

            // Calculer le niveau RMS
            _currentLevel = (float)Math.Sqrt(samples.Average(x => x * x));

            // Mettre à jour l'interface
            UpdateLevelDisplay();
        }

        private void UpdateLevelDisplay()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateLevelDisplay));
                return;
            }

            // Mettre à jour la barre de progression (échelle 0-1000 pour plus de précision)
            levelBar.Value = (int)(_currentLevel * 1000);
            levelLabel.Text = $"Niveau : {_currentLevel:F4}";

            // Vérifier si le niveau dépasse le seuil
            if (_currentLevel > _threshold)
            {
                statusLabel.Text = "⚠️ Niveau trop élevé !";
                System.Media.SystemSounds.Beep.Play();
            }
            else
            {
                statusLabel.Text = "En cours...";
            }
        }

        private void WaveIn_RecordingStopped(object sender, StoppedEventArgs e)
        {
            if (e.Exception != null)
            {
                MessageBox.Show($"Erreur : {e.Exception.Message}");
            }
        }

        private void ThresholdTrackBar_ValueChanged(object sender, EventArgs e)
        {
            _threshold = thresholdTrackBar.Value / 100f; // Convertir en pourcentage (0.01 à 1.0)
            thresholdLabel.Text = $"Seuil : {thresholdTrackBar.Value}%";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_waveIn != null)
            {
                _waveIn.StopRecording();
                _waveIn.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}
