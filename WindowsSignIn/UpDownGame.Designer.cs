namespace WindowsSignIn
{
    partial class UpDownGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpDownGame));
            Display = new Label();
            InputBtn = new Button();
            InputField = new TextBox();
            Hint = new Label();
            Chance = new Label();
            SuspendLayout();
            // 
            // Display
            // 
            Display.Dock = DockStyle.Top;
            Display.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Display.Location = new Point(0, 0);
            Display.Name = "Display";
            Display.Size = new Size(402, 95);
            Display.TabIndex = 0;
            Display.Tag = "Display";
            Display.Text = "게임을 시작하겠습니다";
            Display.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // InputBtn
            // 
            InputBtn.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            InputBtn.Location = new Point(237, 98);
            InputBtn.Name = "InputBtn";
            InputBtn.Size = new Size(153, 53);
            InputBtn.TabIndex = 1;
            InputBtn.Tag = "InputBtn";
            InputBtn.Text = "입력";
            InputBtn.UseVisualStyleBackColor = true;
            InputBtn.Click += InputBtn_Click;
            // 
            // InputField
            // 
            InputField.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            InputField.Location = new Point(12, 101);
            InputField.Name = "InputField";
            InputField.Size = new Size(212, 50);
            InputField.TabIndex = 2;
            InputField.Tag = "InputField";
            InputField.TextAlign = HorizontalAlignment.Center;
            // 
            // Hint
            // 
            Hint.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Hint.Location = new Point(123, 196);
            Hint.Name = "Hint";
            Hint.Size = new Size(150, 75);
            Hint.TabIndex = 3;
            Hint.Tag = "Hint";
            Hint.Text = "Up";
            Hint.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Chance
            // 
            Chance.Dock = DockStyle.Bottom;
            Chance.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Chance.Location = new Point(0, 346);
            Chance.Name = "Chance";
            Chance.Size = new Size(402, 45);
            Chance.TabIndex = 4;
            Chance.Tag = "Chance";
            Chance.Text = "남은 기회: ";
            Chance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UpDownGame
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 391);
            Controls.Add(Chance);
            Controls.Add(Hint);
            Controls.Add(InputField);
            Controls.Add(InputBtn);
            Controls.Add(Display);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UpDownGame";
            Text = "UpDownGame";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Display;
        private Button InputBtn;
        private TextBox textBox1;
        private Label Hint;
        private Label Chance;
        public TextBox InputField;
    }
}