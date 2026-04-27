namespace WindowsSignIn
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            Title = new Label();
            RegisterBtn = new Button();
            InputID = new TextBox();
            InputPW = new TextBox();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Yu Gothic UI", 32.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Title.Location = new Point(272, 91);
            Title.Name = "Title";
            Title.Size = new Size(209, 59);
            Title.TabIndex = 0;
            Title.Text = "회원 가입";
            Title.Click += label1_Click;
            // 
            // RegisterBtn
            // 
            RegisterBtn.Font = new Font("Yu Gothic UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            RegisterBtn.Location = new Point(281, 318);
            RegisterBtn.Name = "RegisterBtn";
            RegisterBtn.Size = new Size(191, 72);
            RegisterBtn.TabIndex = 1;
            RegisterBtn.Text = "가입하기";
            RegisterBtn.UseVisualStyleBackColor = true;
            // 
            // InputID
            // 
            InputID.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            InputID.Location = new Point(281, 175);
            InputID.Name = "InputID";
            InputID.Size = new Size(191, 50);
            InputID.TabIndex = 2;
            // 
            // InputPW
            // 
            InputPW.Font = new Font("Yu Gothic UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            InputPW.Location = new Point(281, 246);
            InputPW.Name = "InputPW";
            InputPW.PasswordChar = '*';
            InputPW.Size = new Size(191, 50);
            InputPW.TabIndex = 3;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(InputPW);
            Controls.Add(InputID);
            Controls.Add(RegisterBtn);
            Controls.Add(Title);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RegisterForm";
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Button RegisterBtn;
        private TextBox InputID;
        private TextBox InputPW;
    }
}