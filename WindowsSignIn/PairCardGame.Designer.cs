namespace WindowsSignIn
{
    partial class PairCardGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PairCardGame));
            CardTable = new TableLayoutPanel();
            Return = new Button();
            label1 = new Label();
            Score = new Label();
            TimeScore = new Label();
            GameTimer = new System.Windows.Forms.Timer(components);
            Replay = new Button();
            SuspendLayout();
            // 
            // CardTable
            // 
            CardTable.BackgroundImageLayout = ImageLayout.Zoom;
            CardTable.ColumnCount = 8;
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
            CardTable.Location = new Point(130, 60);
            CardTable.Name = "CardTable";
            CardTable.RowCount = 4;
            CardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            CardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            CardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            CardTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            CardTable.Size = new Size(1024, 795);
            CardTable.TabIndex = 0;
            CardTable.Tag = "CardTable";
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(1179, 823);
            Return.Name = "Return";
            Return.Size = new Size(114, 46);
            Return.TabIndex = 1;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.Font = new Font("Yu Gothic UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label1.Location = new Point(130, 9);
            label1.Name = "label1";
            label1.Size = new Size(1024, 48);
            label1.TabIndex = 2;
            label1.Text = "카드 짝 맞추기 게임";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Score
            // 
            Score.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Score.Location = new Point(12, 430);
            Score.Name = "Score";
            Score.Size = new Size(100, 52);
            Score.TabIndex = 3;
            Score.Tag = "Score";
            Score.Text = "점수: 0";
            Score.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TimeScore
            // 
            TimeScore.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            TimeScore.Location = new Point(1179, 430);
            TimeScore.Name = "TimeScore";
            TimeScore.Size = new Size(114, 52);
            TimeScore.TabIndex = 5;
            TimeScore.Tag = "TimeScore";
            TimeScore.Text = "시간: 00초";
            TimeScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Replay
            // 
            Replay.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Replay.Location = new Point(1179, 760);
            Replay.Name = "Replay";
            Replay.Size = new Size(114, 46);
            Replay.TabIndex = 6;
            Replay.Tag = "Replay";
            Replay.Text = "다시하기";
            Replay.UseVisualStyleBackColor = true;
            // 
            // PairCardGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1305, 881);
            Controls.Add(Replay);
            Controls.Add(TimeScore);
            Controls.Add(Score);
            Controls.Add(label1);
            Controls.Add(Return);
            Controls.Add(CardTable);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PairCardGame";
            Text = "PairCardGame";
            Load += PairCardGame_Load;
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel CardTable;
        private Button Return;
        private Label label1;
        private Label Score;
        private Label TimeScore;
        private System.Windows.Forms.Timer GameTimer;
        private Button Replay;
    }
}