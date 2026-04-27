namespace WindowsSignIn
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            SetupPage();
        }

        private void SetupPage()
        {
            RegisterBtn.Click += btnRegister_Click;
            InputPW.SetAcceptButton(RegisterBtn);

            this.Shown += (s, e) => { InputID.Focus(); };
        }


        private void btnRegister_Click(object? sender, EventArgs e)
        {
            string id = InputID.Text.Trim();
            string password = InputPW.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("아이디 또는 비밀번호를 입력해주세요", "Error");
                return;
            }

            UserDataManager.LoadUsers();

            if (UserDataManager.Users.Exists(u => u.Id == id))
            {
                MessageBox.Show("이미 가입된 아이디 입니다.", "아이디 중복");
                return;
            }

            string encryptedPW = UserDataManager.Encrypt(InputPW.Text);
            UserDataManager.Users.Add(new UserData
            {
                Id = InputID.Text,
                Password = encryptedPW
            });

            UserDataManager.SaveUsers();

            MessageBox.Show("회원가입 완료! 처음 화면으로 돌아갑니다.", "회원가입 완료");
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
