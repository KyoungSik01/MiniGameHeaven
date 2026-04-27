namespace WindowsSignIn
{
    public partial class MainForm : Form
    {
        private Dictionary<string, Action> _buttonAction = new Dictionary<string, Action>();

        public MainForm()
        {
            InitializeComponent();

            SetupMainForm();
        }

        private void SetupMainForm()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    btn.Click += StartGame;
                }
            }

            _buttonAction.Add("UpDown", () => StartGameForm<UpDownGame>());
            _buttonAction.Add("RockScissorsPaper", () => StartGameForm<RockScissorsPaperGame>());
            _buttonAction.Add("StopWatch", () => StartGameForm<StopWatchGame>());
            _buttonAction.Add("PairCard", () => StartGameForm<PairCardGame>());
            _buttonAction.Add("NumberBaseball", () => StartGameForm<NumberBaseBallGame>());
            _buttonAction.Add("GameOf2048", () => StartGameForm<_2048Game>());
            _buttonAction.Add("SwipeBrickBreaker", () => StartGameForm<SwipeBrickBreaker>());
            _buttonAction.Add("Tetris", () => StartGameForm<Tetris>());
            _buttonAction.Add("Exit", () => Application.Exit());
        }

        private void StartGame(object? sender, EventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            string gameName = btn.Tag?.ToString() ?? "";

            if (_buttonAction.TryGetValue(gameName, out Action? action))
            {
                action?.Invoke();
            }
        }

        private void StartGameForm<T>() where T : Form, new()
        {
            using (T gameForm = new T())
            {
                this.Hide();
                gameForm.ShowDialog();
                this.Show();
            }
        }
    }
}
