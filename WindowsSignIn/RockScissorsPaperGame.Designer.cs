namespace WindowsSignIn
{
    partial class RockScissorsPaperGame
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RockScissorsPaperGame));
            Display = new Label();
            pcBox = new PictureBox();
            ScissorsBtn = new Button();
            PaperBtn = new Button();
            RockBtn = new Button();
            Result = new Label();
            Return = new Button();
            animTimer = new System.Windows.Forms.Timer(components);
            Score = new Label();
            ((System.ComponentModel.ISupportInitialize)pcBox).BeginInit();
            SuspendLayout();
            // 
            // Display
            // 
            Display.Dock = DockStyle.Top;
            Display.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Display.Location = new Point(0, 0);
            Display.Name = "Display";
            Display.Size = new Size(800, 59);
            Display.TabIndex = 0;
            Display.Tag = "Display";
            Display.Text = "컴퓨터가 낼 모양을 고르는 중...";
            Display.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pcBox
            // 
            pcBox.Location = new Point(310, 90);
            pcBox.Name = "pcBox";
            pcBox.Size = new Size(177, 162);
            pcBox.SizeMode = PictureBoxSizeMode.Zoom;
            pcBox.TabIndex = 1;
            pcBox.TabStop = false;
            pcBox.Tag = "pcBox";
            // 
            // ScissorsBtn
            // 
            ScissorsBtn.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            ScissorsBtn.Location = new Point(310, 296);
            ScissorsBtn.Name = "ScissorsBtn";
            ScissorsBtn.Size = new Size(177, 55);
            ScissorsBtn.TabIndex = 2;
            ScissorsBtn.Tag = "Scissors";
            ScissorsBtn.Text = "Scissors";
            ScissorsBtn.UseVisualStyleBackColor = true;
            // 
            // PaperBtn
            // 
            PaperBtn.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            PaperBtn.Location = new Point(611, 296);
            PaperBtn.Name = "PaperBtn";
            PaperBtn.Size = new Size(177, 55);
            PaperBtn.TabIndex = 3;
            PaperBtn.Tag = "Paper";
            PaperBtn.Text = "Paper";
            PaperBtn.UseVisualStyleBackColor = true;
            // 
            // RockBtn
            // 
            RockBtn.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RockBtn.Location = new Point(12, 296);
            RockBtn.Name = "RockBtn";
            RockBtn.Size = new Size(177, 55);
            RockBtn.TabIndex = 4;
            RockBtn.Tag = "Rock";
            RockBtn.Text = "Rock";
            RockBtn.UseVisualStyleBackColor = true;
            // 
            // Result
            // 
            Result.Dock = DockStyle.Bottom;
            Result.Font = new Font("Yu Gothic UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Result.Location = new Point(0, 372);
            Result.Name = "Result";
            Result.Size = new Size(800, 78);
            Result.TabIndex = 5;
            Result.Tag = "Result";
            Result.Text = "승리!";
            Result.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(667, 147);
            Return.Name = "Return";
            Return.Size = new Size(121, 50);
            Return.TabIndex = 6;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // animTimer
            // 
            animTimer.Tag = "animTimer";
            // 
            // Score
            // 
            Score.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Score.Location = new Point(12, 90);
            Score.Name = "Score";
            Score.Size = new Size(136, 162);
            Score.TabIndex = 7;
            Score.Tag = "Score";
            Score.Text = "Win:\r\nDraw:\r\nLose:";
            Score.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RockScissorsPaperGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Score);
            Controls.Add(Return);
            Controls.Add(Result);
            Controls.Add(RockBtn);
            Controls.Add(PaperBtn);
            Controls.Add(ScissorsBtn);
            Controls.Add(pcBox);
            Controls.Add(Display);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RockScissorsPaperGame";
            Text = "RockScissorsPaperGame";
            ((System.ComponentModel.ISupportInitialize)pcBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label Display;
        private PictureBox pcBox;
        private Button ScissorsBtn;
        private Button PaperBtn;
        private Button RockBtn;
        private Label Result;
        private Button Return;
        private System.Windows.Forms.Timer animTimer;
        private Label Score;
    }
}