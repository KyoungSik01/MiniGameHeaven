namespace WindowsSignIn
{
    partial class _2048Game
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(_2048Game));
            Return = new Button();
            Replay = new Button();
            Title = new Label();
            Score = new Label();
            GameTable = new TableLayoutPanel();
            SuspendLayout();
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(687, 392);
            Return.Name = "Return";
            Return.Size = new Size(101, 46);
            Return.TabIndex = 4;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // Replay
            // 
            Replay.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Replay.Location = new Point(687, 340);
            Replay.Name = "Replay";
            Replay.Size = new Size(101, 46);
            Replay.TabIndex = 5;
            Replay.Tag = "Replay";
            Replay.Text = "다시하기";
            Replay.UseVisualStyleBackColor = true;
            // 
            // Title
            // 
            Title.Dock = DockStyle.Top;
            Title.Font = new Font("Yu Gothic UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Title.Location = new Point(0, 0);
            Title.Name = "Title";
            Title.Size = new Size(800, 52);
            Title.TabIndex = 6;
            Title.Tag = "Title";
            Title.Text = "2048 Game";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Score
            // 
            Score.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Score.Location = new Point(12, 239);
            Score.Name = "Score";
            Score.Size = new Size(111, 46);
            Score.TabIndex = 7;
            Score.Tag = "Score";
            Score.Text = "점수: 0점";
            Score.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GameTable
            // 
            GameTable.BackColor = SystemColors.AppWorkspace;
            GameTable.ColumnCount = 4;
            GameTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            GameTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            GameTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            GameTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            GameTable.Location = new Point(183, 96);
            GameTable.Name = "GameTable";
            GameTable.Padding = new Padding(5);
            GameTable.RowCount = 4;
            GameTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            GameTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            GameTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            GameTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            GameTable.Size = new Size(462, 331);
            GameTable.TabIndex = 8;
            GameTable.Tag = "GameTable";
            // 
            // _2048Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GameTable);
            Controls.Add(Score);
            Controls.Add(Title);
            Controls.Add(Replay);
            Controls.Add(Return);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "_2048Game";
            Text = "_2048Game";
            ResumeLayout(false);
        }

        #endregion

        private Button Return;
        private Button Replay;
        private Label Title;
        private Label Score;
        private TableLayoutPanel GameTable;
    }
}