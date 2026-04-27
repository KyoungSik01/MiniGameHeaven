namespace WindowsSignIn
{
    partial class SwipeBrickBreaker
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SwipeBrickBreaker));
            Title = new Label();
            Display = new Label();
            Score = new Label();
            Return = new Button();
            Replay = new Button();
            GamePanel = new Panel();
            SuspendLayout();
            // 
            // Title
            // 
            Title.Dock = DockStyle.Top;
            Title.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Title.Location = new Point(0, 0);
            Title.Name = "Title";
            Title.Size = new Size(484, 30);
            Title.TabIndex = 0;
            Title.Tag = "Title";
            Title.Text = "스와이프 벽돌깨기";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Display
            // 
            Display.AutoSize = true;
            Display.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Display.Location = new Point(259, 30);
            Display.Name = "Display";
            Display.Size = new Size(58, 21);
            Display.TabIndex = 1;
            Display.Tag = "Display";
            Display.Text = "공: 1개";
            Display.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Score
            // 
            Score.AutoSize = true;
            Score.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Score.Location = new Point(152, 30);
            Score.Name = "Score";
            Score.Size = new Size(74, 21);
            Score.TabIndex = 2;
            Score.Tag = "Score";
            Score.Text = "점수: 0점";
            Score.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(374, 705);
            Return.Name = "Return";
            Return.Size = new Size(98, 44);
            Return.TabIndex = 3;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // Replay
            // 
            Replay.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Replay.Location = new Point(12, 705);
            Replay.Name = "Replay";
            Replay.Size = new Size(98, 44);
            Replay.TabIndex = 4;
            Replay.Tag = "Replay";
            Replay.Text = "다시하기";
            Replay.UseVisualStyleBackColor = true;
            // 
            // GamePanel
            // 
            GamePanel.BackColor = Color.FromArgb(64, 64, 64);
            GamePanel.Location = new Point(12, 54);
            GamePanel.Name = "GamePanel";
            GamePanel.Size = new Size(460, 645);
            GamePanel.TabIndex = 5;
            GamePanel.Tag = "GamePanel";
            // 
            // SwipeBrickBreaker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 761);
            Controls.Add(GamePanel);
            Controls.Add(Replay);
            Controls.Add(Return);
            Controls.Add(Score);
            Controls.Add(Display);
            Controls.Add(Title);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "SwipeBrickBreaker";
            Text = "SwipeBrickBreaker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label Display;
        private Label Score;
        private Button Return;
        private Button Replay;
        private Panel GamePanel;
    }
}