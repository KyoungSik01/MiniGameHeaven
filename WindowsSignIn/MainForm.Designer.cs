namespace WindowsSignIn
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Title = new Label();
            UpDownGameBtn = new Button();
            RockScissorsPaperGameBtn = new Button();
            Exit = new Button();
            StopWatchGameBtn = new Button();
            PairCardGameBtn = new Button();
            NumberBaseballGameBtn = new Button();
            GameOf2048Btn = new Button();
            SwipeBrickBreakerGameBtn = new Button();
            TetrisGameBtn = new Button();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Yu Gothic UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Title.Location = new Point(268, 35);
            Title.Name = "Title";
            Title.Size = new Size(222, 65);
            Title.TabIndex = 0;
            Title.Text = "GameList";
            // 
            // UpDownGameBtn
            // 
            UpDownGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            UpDownGameBtn.Location = new Point(238, 114);
            UpDownGameBtn.Name = "UpDownGameBtn";
            UpDownGameBtn.Size = new Size(147, 70);
            UpDownGameBtn.TabIndex = 1;
            UpDownGameBtn.Tag = "UpDown";
            UpDownGameBtn.Text = "Up Down";
            UpDownGameBtn.UseVisualStyleBackColor = true;
            // 
            // RockScissorsPaperGameBtn
            // 
            RockScissorsPaperGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RockScissorsPaperGameBtn.Location = new Point(238, 190);
            RockScissorsPaperGameBtn.Name = "RockScissorsPaperGameBtn";
            RockScissorsPaperGameBtn.Size = new Size(147, 70);
            RockScissorsPaperGameBtn.TabIndex = 2;
            RockScissorsPaperGameBtn.Tag = "RockScissorsPaper";
            RockScissorsPaperGameBtn.Text = "Rock Scissors Paper";
            RockScissorsPaperGameBtn.UseVisualStyleBackColor = true;
            // 
            // Exit
            // 
            Exit.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Exit.Location = new Point(708, 392);
            Exit.Name = "Exit";
            Exit.Size = new Size(80, 46);
            Exit.TabIndex = 3;
            Exit.Tag = "Exit";
            Exit.Text = "나가기";
            Exit.UseVisualStyleBackColor = true;
            // 
            // StopWatchGameBtn
            // 
            StopWatchGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            StopWatchGameBtn.Location = new Point(238, 266);
            StopWatchGameBtn.Name = "StopWatchGameBtn";
            StopWatchGameBtn.Size = new Size(147, 70);
            StopWatchGameBtn.TabIndex = 4;
            StopWatchGameBtn.Tag = "StopWatch";
            StopWatchGameBtn.Text = "StopWatch";
            StopWatchGameBtn.UseVisualStyleBackColor = true;
            // 
            // PairCardGameBtn
            // 
            PairCardGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            PairCardGameBtn.Location = new Point(238, 342);
            PairCardGameBtn.Name = "PairCardGameBtn";
            PairCardGameBtn.Size = new Size(147, 70);
            PairCardGameBtn.TabIndex = 5;
            PairCardGameBtn.Tag = "PairCard";
            PairCardGameBtn.Text = "Pair Card";
            PairCardGameBtn.UseVisualStyleBackColor = true;
            // 
            // NumberBaseballGameBtn
            // 
            NumberBaseballGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            NumberBaseballGameBtn.Location = new Point(391, 114);
            NumberBaseballGameBtn.Name = "NumberBaseballGameBtn";
            NumberBaseballGameBtn.Size = new Size(147, 70);
            NumberBaseballGameBtn.TabIndex = 6;
            NumberBaseballGameBtn.Tag = "NumberBaseball";
            NumberBaseballGameBtn.Text = "Number\r\nBaseball";
            NumberBaseballGameBtn.UseVisualStyleBackColor = true;
            // 
            // GameOf2048Btn
            // 
            GameOf2048Btn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            GameOf2048Btn.Location = new Point(391, 190);
            GameOf2048Btn.Name = "GameOf2048Btn";
            GameOf2048Btn.Size = new Size(147, 70);
            GameOf2048Btn.TabIndex = 7;
            GameOf2048Btn.Tag = "GameOf2048";
            GameOf2048Btn.Text = "2048";
            GameOf2048Btn.UseVisualStyleBackColor = true;
            // 
            // SwipeBrickBreakerGameBtn
            // 
            SwipeBrickBreakerGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            SwipeBrickBreakerGameBtn.Location = new Point(391, 266);
            SwipeBrickBreakerGameBtn.Name = "SwipeBrickBreakerGameBtn";
            SwipeBrickBreakerGameBtn.Size = new Size(147, 70);
            SwipeBrickBreakerGameBtn.TabIndex = 8;
            SwipeBrickBreakerGameBtn.Tag = "SwipeBrickBreaker";
            SwipeBrickBreakerGameBtn.Text = "Swipe \r\nBrickBreaker";
            SwipeBrickBreakerGameBtn.UseVisualStyleBackColor = true;
            // 
            // TetrisGameBtn
            // 
            TetrisGameBtn.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TetrisGameBtn.Location = new Point(391, 342);
            TetrisGameBtn.Name = "TetrisGameBtn";
            TetrisGameBtn.Size = new Size(147, 70);
            TetrisGameBtn.TabIndex = 9;
            TetrisGameBtn.Tag = "Tetris";
            TetrisGameBtn.Text = "Tetris";
            TetrisGameBtn.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TetrisGameBtn);
            Controls.Add(SwipeBrickBreakerGameBtn);
            Controls.Add(GameOf2048Btn);
            Controls.Add(NumberBaseballGameBtn);
            Controls.Add(PairCardGameBtn);
            Controls.Add(StopWatchGameBtn);
            Controls.Add(Exit);
            Controls.Add(UpDownGameBtn);
            Controls.Add(RockScissorsPaperGameBtn);
            Controls.Add(Title);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Button UpDownGameBtn;
        private Button RockScissorsPaperGameBtn;
        private Button Exit;
        private Button StopWatchGameBtn;
        private Button PairCardGameBtn;
        private Button NumberBaseballGameBtn;
        private Button GameOf2048Btn;
        private Button SwipeBrickBreakerGameBtn;
        private Button TetrisGameBtn;
    }
}