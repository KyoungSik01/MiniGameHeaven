namespace WindowsSignIn
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            StartWelcomeAnimation();

            SetupPlaceholder();

            Id.Focus();
        }

        private void SetupPlaceholder()
        {
            Id.Text = "Id";
            Id.ForeColor = Color.Gray;

            Password.Text = "Password";
            Password.ForeColor = Color.Gray;

            Id.Enter += TextBox_Enter;
            Id.Leave += TextBox_Leave;

            Password.Enter += TextBox_Enter;
            Password.Leave += TextBox_Leave;
            Password.SetAcceptButton(LoginBtn);

            Register.Click += SetupRegisterPage;

        }

        private async void StartWelcomeAnimation()
        {
            panelMain.Location = new Point(0, this.Height);
            panelMain.Visible = true;

            await Task.Delay(1000);

            while (panelMain.Location.Y > 0)
            {
                int speed = 5;
                panelWelcome.Top -= speed;
                panelMain.Top -= speed;

                if (panelMain.Top < 0)
                {
                    panelMain.Top = 0;
                }

                await Task.Delay(10);
            }
        }

        private void TextBox_Enter(object? sender, EventArgs e)
        {

            if (sender is not TextBox tb)
            {
                return;
            }

            string placeholder = tb.Tag?.ToString() ?? "";

            if (tb.Text == placeholder)
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
            }
        }

        private void TextBox_Leave(object? sender, EventArgs e)
        {
            if (sender is not TextBox tb)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(tb.Text) && tb.Tag is string placeholder)
            {
                tb.Text = placeholder;
                tb.ForeColor = Color.Gray;
            }
        }

        private void SignInButton_Click(object sender, EventArgs e)
        {
            UserDataManager.LoadUsers();

            if (UserDataManager.Users.Count == 0)
            {
                MessageBox.Show("등록된 사용자 정보가 없습니다. \n회원가입을 먼저 진행해주세요!", "Error");

                Id.Focus();

                return;
            }

            string inputEncryptedPW = UserDataManager.Encrypt(Password.Text);

            var user = UserDataManager.Users.Find(u => u.Id == Id.Text && u.Password == inputEncryptedPW);

            if (user != null)
            {
                MessageBox.Show($"{user.Id}님, 환영합니다!", "로그인 성공!");

                this.DialogResult = DialogResult.OK;
                this.Close();
            }

            else
            {
                MessageBox.Show("아이디 또는 비밀번호가 틀렸습니다.", "Error");

                Id.Clear();
                Password.Clear();

                Id.Focus();
                
                return;
            }
        }

        private void SetupRegisterPage(object? sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.ShowDialog();
            Id.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
