namespace ModeleFuser
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            trackBar1 = new TrackBar();
            contenu1 = new Label();
            statPourcent1 = new Label();
            statMasse1 = new Label();
            trackBar2 = new TrackBar();
            contenu2 = new Label();
            statPourcent2 = new Label();
            statMasse2 = new Label();
            launchButton = new Button();
            mixeRatio = new Label();
            labelRatioDesirer = new Label();
            labelMargeAccepter = new Label();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // trackBar1
            // 
            trackBar1.BackColor = SystemColors.ControlLight;
            trackBar1.Location = new Point(34, 50);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(300, 69);
            trackBar1.TabIndex = 0;
            trackBar1.ValueChanged += trackBar1_ValueChanged;
            // 
            // contenu1
            // 
            contenu1.AutoSize = true;
            contenu1.Location = new Point(34, 23);
            contenu1.Name = "contenu1";
            contenu1.Size = new Size(86, 25);
            contenu1.TabIndex = 2;
            contenu1.Text = "contenu1";
            // 
            // statPourcent1
            // 
            statPourcent1.AutoSize = true;
            statPourcent1.Location = new Point(151, 22);
            statPourcent1.Name = "statPourcent1";
            statPourcent1.Size = new Size(120, 25);
            statPourcent1.TabIndex = 3;
            statPourcent1.Text = "statPourcent1";
            // 
            // statMasse1
            // 
            statMasse1.AutoSize = true;
            statMasse1.Location = new Point(275, 23);
            statMasse1.Name = "statMasse1";
            statMasse1.Size = new Size(101, 25);
            statMasse1.TabIndex = 4;
            statMasse1.Text = "statMasse1";
            // 
            // trackBar2
            // 
            trackBar2.BackColor = SystemColors.ControlLight;
            trackBar2.Location = new Point(34, 168);
            trackBar2.Maximum = 100;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(300, 69);
            trackBar2.TabIndex = 5;
            trackBar2.ValueChanged += trackBar2_ValueChanged;
            // 
            // contenu2
            // 
            contenu2.AutoSize = true;
            contenu2.Location = new Point(34, 140);
            contenu2.Name = "contenu2";
            contenu2.Size = new Size(86, 25);
            contenu2.TabIndex = 6;
            contenu2.Text = "contenu2";
            // 
            // statPourcent2
            // 
            statPourcent2.AutoSize = true;
            statPourcent2.Location = new Point(151, 140);
            statPourcent2.Name = "statPourcent2";
            statPourcent2.Size = new Size(120, 25);
            statPourcent2.TabIndex = 7;
            statPourcent2.Text = "statPourcent2";
            // 
            // statMasse2
            // 
            statMasse2.AutoSize = true;
            statMasse2.Location = new Point(275, 140);
            statMasse2.Name = "statMasse2";
            statMasse2.Size = new Size(101, 25);
            statMasse2.TabIndex = 8;
            statMasse2.Text = "statMasse2";
            // 
            // launchButton
            // 
            launchButton.AutoSize = true;
            launchButton.BackColor = Color.FromArgb(255, 128, 128);
            launchButton.Dock = DockStyle.Bottom;
            launchButton.Location = new Point(0, 425);
            launchButton.Name = "launchButton";
            launchButton.Size = new Size(519, 35);
            launchButton.TabIndex = 9;
            launchButton.Text = "LAUNCH";
            launchButton.UseVisualStyleBackColor = false;
            launchButton.Click += launchButton_Click;
            // 
            // mixeRatio
            // 
            mixeRatio.AutoSize = true;
            mixeRatio.Location = new Point(34, 362);
            mixeRatio.Name = "mixeRatio";
            mixeRatio.Size = new Size(196, 25);
            mixeRatio.TabIndex = 10;
            mixeRatio.Text = "Mixe ratio Xkg/Xkg = Z";
            // 
            // labelRatioDesirer
            // 
            labelRatioDesirer.AutoSize = true;
            labelRatioDesirer.Location = new Point(34, 337);
            labelRatioDesirer.Name = "labelRatioDesirer";
            labelRatioDesirer.Size = new Size(103, 25);
            labelRatioDesirer.TabIndex = 11;
            labelRatioDesirer.Text = "ratioDesirer";
            // 
            // labelMargeAccepter
            // 
            labelMargeAccepter.AutoSize = true;
            labelMargeAccepter.Location = new Point(34, 312);
            labelMargeAccepter.Name = "labelMargeAccepter";
            labelMargeAccepter.Size = new Size(169, 25);
            labelMargeAccepter.TabIndex = 12;
            labelMargeAccepter.Text = "Marge accepter +-X";
            // 
            // Form1
            // 
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(519, 460);
            Controls.Add(labelMargeAccepter);
            Controls.Add(labelRatioDesirer);
            Controls.Add(mixeRatio);
            Controls.Add(launchButton);
            Controls.Add(statMasse2);
            Controls.Add(statPourcent2);
            Controls.Add(contenu2);
            Controls.Add(trackBar2);
            Controls.Add(statMasse1);
            Controls.Add(statPourcent1);
            Controls.Add(contenu1);
            Controls.Add(trackBar1);
            Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TrackBar trackBar1;
        private Label contenu1;
        private Label statPourcent1;
        private Label statMasse1;
        private TrackBar trackBar2;
        private Label contenu2;
        private Label statPourcent2;
        private Label statMasse2;
        private Button launchButton;
        private Label mixeRatio;
        private Label labelRatioDesirer;
        private Label labelMargeAccepter;
    }
}