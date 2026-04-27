namespace WindowsSignIn
{
    partial class NumberBaseBallGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NumberBaseBallGame));
            DashBoard = new Label();
            Display = new Label();
            NumberPadTable = new TableLayoutPanel();
            History = new ListBox();
            Chance = new Label();
            Replay = new Button();
            Return = new Button();
            SuspendLayout();
            // 
            // DashBoard
            // 
            DashBoard.Dock = DockStyle.Top;
            DashBoard.Font = new Font("Yu Gothic UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            DashBoard.Location = new Point(0, 0);
            DashBoard.Name = "DashBoard";
            DashBoard.Size = new Size(800, 50);
            DashBoard.TabIndex = 0;
            DashBoard.Tag = "DashBoard";
            DashBoard.Text = "숫자 야구";
            DashBoard.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Display
            // 
            Display.AutoSize = true;
            Display.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Display.Location = new Point(336, 64);
            Display.Name = "Display";
            Display.Size = new Size(120, 40);
            Display.TabIndex = 1;
            Display.Tag = "Display";
            Display.Text = "ㅁ ㅁ ㅁ";
            // 
            // NumberPadTable
            // 
            NumberPadTable.ColumnCount = 3;
            NumberPadTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            NumberPadTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            NumberPadTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            NumberPadTable.Location = new Point(241, 137);
            NumberPadTable.Name = "NumberPadTable";
            NumberPadTable.RowCount = 4;
            NumberPadTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            NumberPadTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            NumberPadTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            NumberPadTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            NumberPadTable.Size = new Size(313, 285);
            NumberPadTable.TabIndex = 3;
            NumberPadTable.Tag = "NumberPadTable";
            // 
            // History
            // 
            History.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            History.FormattingEnabled = true;
            History.Location = new Point(12, 137);
            History.Name = "History";
            History.Size = new Size(205, 279);
            History.TabIndex = 4;
            History.Tag = "History";
            // 
            // Chance
            // 
            Chance.AutoSize = true;
            Chance.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Chance.Location = new Point(642, 223);
            Chance.Name = "Chance";
            Chance.Size = new Size(146, 30);
            Chance.TabIndex = 5;
            Chance.Tag = "Chance";
            Chance.Text = "시도 횟수: 0회";
            // 
            // Replay
            // 
            Replay.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Replay.Location = new Point(678, 351);
            Replay.Name = "Replay";
            Replay.Size = new Size(110, 43);
            Replay.TabIndex = 6;
            Replay.Tag = "Replay";
            Replay.Text = "다시하기";
            Replay.UseVisualStyleBackColor = true;
            // 
            // Return
            // 
            Return.Font = new Font("Yu Gothic UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Return.Location = new Point(678, 400);
            Return.Name = "Return";
            Return.Size = new Size(110, 43);
            Return.TabIndex = 7;
            Return.Tag = "Return";
            Return.Text = "돌아가기";
            Return.UseVisualStyleBackColor = true;
            // 
            // NumberBaseBallGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Return);
            Controls.Add(Replay);
            Controls.Add(Chance);
            Controls.Add(History);
            Controls.Add(NumberPadTable);
            Controls.Add(Display);
            Controls.Add(DashBoard);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "NumberBaseBallGame";
            Text = "NumberBaseBallGame";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label DashBoard;
        private Label Display;
        private TableLayoutPanel NumberPadTable;
        private ListBox History;
        private Label Chance;
        private Button Replay;
        private Button Return;
    }
}