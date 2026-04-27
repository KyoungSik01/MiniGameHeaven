namespace WindowsSignIn
{
    partial class Tetris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tetris));
            Title = new Label();
            GamePanel = new Panel();
            Score = new Label();
            Return = new Button();
            Replay = new Button();
            Display = new Panel();
            NextBlockText = new Label();
            ControlText = new Label();
            SavePanel = new Panel();
            SaveBlockText = new Label();
            SuspendLayout();
            // 
            // Title
            // 
            Title.Dock = DockStyle.Top;
            Title.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Title.Location = new Point(0, 0);
            Title.Name = "Title";
            Title.Size = new Size(484, 50);
            Title.TabIndex = 0;
            Title.Tag = "Title";
            Title.Text = "테트리스";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GamePanel
            // 
            GamePanel.BackColor = Color.Black;
            GamePanel.BorderStyle = BorderStyle.FixedSingle;
            GamePanel.Location = new Point(79, 53);
            GamePanel.Name = "GamePanel";
            GamePanel.Size = new Size(300, 600);
            GamePanel.TabIndex = 1;
            GamePanel.Tag = "GamePanel";
            // 
            // Score
            // 
            Score.AutoSize = true;
            Score.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Score.Location = new Point(2, 355);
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
            Return.Location = new Point(350, 692);
            Return.Name = "Return";
            Return.Size = new Size(122, 57);
            Return.TabIndex = 3;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // Replay
            // 
            Replay.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Replay.Location = new Point(12, 692);
            Replay.Name = "Replay";
            Replay.Size = new Size(122, 57);
            Replay.TabIndex = 4;
            Replay.Tag = "Replay";
            Replay.Text = "다시하기";
            Replay.UseVisualStyleBackColor = true;
            // 
            // Display
            // 
            Display.BackColor = Color.Black;
            Display.BorderStyle = BorderStyle.FixedSingle;
            Display.Location = new Point(383, 77);
            Display.Name = "Display";
            Display.Size = new Size(100, 100);
            Display.TabIndex = 5;
            Display.Tag = "Display";
            // 
            // NextBlockText
            // 
            NextBlockText.AutoSize = true;
            NextBlockText.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            NextBlockText.Location = new Point(394, 53);
            NextBlockText.Name = "NextBlockText";
            NextBlockText.Size = new Size(78, 21);
            NextBlockText.TabIndex = 6;
            NextBlockText.Tag = "NextBlockText";
            NextBlockText.Text = "다음 블록";
            NextBlockText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ControlText
            // 
            ControlText.AutoSize = true;
            ControlText.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            ControlText.Location = new Point(138, 692);
            ControlText.Name = "ControlText";
            ControlText.Size = new Size(209, 60);
            ControlText.TabIndex = 7;
            ControlText.Tag = "ControlText";
            ControlText.Text = "조작 방법:\r\n화살표 : 이동\r\nZ: 회전 / X: 즉시 하강 / C: 저장";
            ControlText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SavePanel
            // 
            SavePanel.BackColor = Color.Black;
            SavePanel.BorderStyle = BorderStyle.FixedSingle;
            SavePanel.Location = new Point(383, 227);
            SavePanel.Name = "SavePanel";
            SavePanel.Size = new Size(100, 100);
            SavePanel.TabIndex = 8;
            SavePanel.Tag = "SavePanel";
            // 
            // SaveBlockText
            // 
            SaveBlockText.AutoSize = true;
            SaveBlockText.Font = new Font("Yu Gothic UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 128);
            SaveBlockText.Location = new Point(385, 203);
            SaveBlockText.Name = "SaveBlockText";
            SaveBlockText.Size = new Size(94, 21);
            SaveBlockText.TabIndex = 9;
            SaveBlockText.Tag = "SaveBlockText";
            SaveBlockText.Text = "저장한 블록";
            SaveBlockText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Tetris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 761);
            Controls.Add(SaveBlockText);
            Controls.Add(SavePanel);
            Controls.Add(ControlText);
            Controls.Add(NextBlockText);
            Controls.Add(Display);
            Controls.Add(Replay);
            Controls.Add(Return);
            Controls.Add(Score);
            Controls.Add(GamePanel);
            Controls.Add(Title);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "Tetris";
            Text = "Tetris";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Panel GamePanel;
        private Label Score;
        private Button Return;
        private Button Replay;
        private Panel Display;
        private Label NextBlockText;
        private Label ControlText;
        private Panel SavePanel;
        private Label SaveBlockText;
    }
}