namespace SonLimite
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.levelBar = new System.Windows.Forms.ProgressBar();
            this.levelLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.thresholdTrackBar = new System.Windows.Forms.TrackBar();
            this.thresholdLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.thresholdTrackBar)).BeginInit();
            this.SuspendLayout();

            // levelBar
            this.levelBar.Location = new System.Drawing.Point(12, 12);
            this.levelBar.Maximum = 1000;
            this.levelBar.Name = "levelBar";
            this.levelBar.Size = new System.Drawing.Size(360, 23);
            this.levelBar.TabIndex = 0;

            // levelLabel
            this.levelLabel.AutoSize = true;
            this.levelLabel.Location = new System.Drawing.Point(12, 40);
            this.levelLabel.Name = "levelLabel";
            this.levelLabel.Size = new System.Drawing.Size(50, 13);
            this.levelLabel.TabIndex = 1;
            this.levelLabel.Text = "Niveau : 0";

            // statusLabel
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(12, 70);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(30, 13);
            this.statusLabel.TabIndex = 2;
            this.statusLabel.Text = "Prêt";

            // startButton
            this.startButton.Location = new System.Drawing.Point(12, 100);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(100, 30);
            this.startButton.TabIndex = 3;
            this.startButton.Text = "Démarrer";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.StartButton_Click);

            // stopButton
            this.stopButton.Enabled = false;
            this.stopButton.Location = new System.Drawing.Point(120, 100);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(100, 30);
            this.stopButton.TabIndex = 4;
            this.stopButton.Text = "Arrêter";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.StopButton_Click);

            // thresholdTrackBar
            this.thresholdTrackBar.Location = new System.Drawing.Point(12, 150);
            this.thresholdTrackBar.Maximum = 100;
            this.thresholdTrackBar.Minimum = 1;
            this.thresholdTrackBar.Name = "thresholdTrackBar";
            this.thresholdTrackBar.Size = new System.Drawing.Size(360, 45);
            this.thresholdTrackBar.TabIndex = 5;
            this.thresholdTrackBar.Value = 10;
            this.thresholdTrackBar.ValueChanged += new System.EventHandler(this.ThresholdTrackBar_ValueChanged);

            // thresholdLabel
            this.thresholdLabel.AutoSize = true;
            this.thresholdLabel.Location = new System.Drawing.Point(12, 180);
            this.thresholdLabel.Name = "thresholdLabel";
            this.thresholdLabel.Size = new System.Drawing.Size(50, 13);
            this.thresholdLabel.TabIndex = 6;
            this.thresholdLabel.Text = "Seuil : 10%";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 211);
            this.Controls.Add(this.thresholdLabel);
            this.Controls.Add(this.thresholdTrackBar);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.levelLabel);
            this.Controls.Add(this.levelBar);
            this.Name = "Form1";
            this.Text = "Moniteur de niveau audio";
            ((System.ComponentModel.ISupportInitialize)(this.thresholdTrackBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ProgressBar levelBar;
        private System.Windows.Forms.Label levelLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.TrackBar thresholdTrackBar;
        private System.Windows.Forms.Label thresholdLabel;
    }
        
    
}

