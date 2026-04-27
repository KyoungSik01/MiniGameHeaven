namespace WindowsSignIn
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            label1 = new Label();
            Id = new TextBox();
            Password = new TextBox();
            LoginBtn = new Button();
            Register = new Button();
            panelWelcome = new Panel();
            WelcomeText = new Label();
            panelMain = new Panel();
            panelWelcome.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label1.Location = new Point(328, 104);
            label1.Name = "label1";
            label1.Size = new Size(98, 37);
            label1.TabIndex = 0;
            label1.Text = "로그인";
            label1.Click += label1_Click;
            // 
            // Id
            // 
            Id.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Id.Location = new Point(274, 202);
            Id.Name = "Id";
            Id.Size = new Size(206, 43);
            Id.TabIndex = 1;
            Id.Tag = "Id";
            // 
            // Password
            // 
            Password.Font = new Font("Yu Gothic UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 128);
            Password.Location = new Point(274, 265);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(206, 43);
            Password.TabIndex = 2;
            Password.Tag = "Password";
            // 
            // LoginBtn
            // 
            LoginBtn.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            LoginBtn.Location = new Point(274, 329);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(206, 50);
            LoginBtn.TabIndex = 3;
            LoginBtn.Text = "로그인";
            LoginBtn.UseVisualStyleBackColor = true;
            LoginBtn.Click += SignInButton_Click;
            // 
            // Register
            // 
            Register.Font = new Font("Yu Gothic UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 128);
            Register.Location = new Point(274, 388);
            Register.Name = "Register";
            Register.Size = new Size(206, 50);
            Register.TabIndex = 4;
            Register.Text = "회원가입";
            Register.UseVisualStyleBackColor = true;
            // 
            // panelWelcome
            // 
            panelWelcome.Controls.Add(WelcomeText);
            panelWelcome.Location = new Point(4, 4);
            panelWelcome.Name = "panelWelcome";
            panelWelcome.Size = new Size(793, 446);
            panelWelcome.TabIndex = 5;
            // 
            // WelcomeText
            // 
            WelcomeText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WelcomeText.AutoSize = true;
            WelcomeText.Font = new Font("Yu Gothic UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 128);
            WelcomeText.Location = new Point(250, 150);
            WelcomeText.Name = "WelcomeText";
            WelcomeText.Size = new Size(268, 65);
            WelcomeText.TabIndex = 0;
            WelcomeText.Text = "환영합니다";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(Register);
            panelMain.Controls.Add(LoginBtn);
            panelMain.Controls.Add(Password);
            panelMain.Controls.Add(Id);
            panelMain.Controls.Add(label1);
            panelMain.Location = new Point(1, 1);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(799, 452);
            panelMain.TabIndex = 6;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelWelcome);
            Controls.Add(panelMain);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "LoginForm";
            Text = "LoginForm";
            panelWelcome.ResumeLayout(false);
            panelWelcome.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox Id;
        private TextBox Password;
        private Button LoginBtn;
        private Button Register;
        private Panel panelWelcome;
        private Label WelcomeText;
        private Panel panelMain;
    }
}
