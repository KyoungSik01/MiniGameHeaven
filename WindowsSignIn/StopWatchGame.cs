using System.Diagnostics;

namespace WindowsSignIn
{
    public partial class StopWatchGame : Form
    {
        private const int MIN_INTERVAL = 100;
        private const int MAX_INTERVAL = 5000;


        private Stopwatch _stopwatch = new Stopwatch();
        private System.Windows.Forms.Timer _readyTimer = new System.Windows.Forms.Timer();
        private Random rand = new Random();

        private enum GameState { Ready, Waiting, ClickNow, Result };
        private GameState _currentState = GameState.Ready;

        public StopWatchGame()
        {
            InitializeComponent();
            SetupReactionGame();
        }

        private void SetupReactionGame()
        {
            MainPanel.Click += MainPanel_Click;

            MainPanel.BindChildClick(MainPanel_Click);

            _readyTimer.Tick += OnReadyTimerTick;

            Return.Click += (s, e) => this.Close();
            Return.Visible = false;

            ResetGame();
        }

        private void MainPanel_Click(object? sender, EventArgs e)
        {
            switch (_currentState)
            {
                case GameState.Ready:
                    StartWaiting();
                    break;
                case GameState.Waiting:
                    HandleTooSoon();
                    break;
                case GameState.ClickNow:
                    StopAndShowResult();
                    break;
                case GameState.Result:
                    ResetGame();
                    break;
            }
        }

        private void StartWaiting()
        {
            _currentState = GameState.Waiting;
            Return.Visible = false;
            MainPanel.BackColor = Color.Red;
            Display.Text = "초록색이 되면 클릭하세요!";

            _readyTimer.Interval = rand.Next(MIN_INTERVAL, MAX_INTERVAL);
            _readyTimer.Start();
        }

        private void OnReadyTimerTick(object? sender, EventArgs e)
        {
            _readyTimer.Stop();
            _currentState = GameState.ClickNow;

            MainPanel.BackColor = Color.LimeGreen;
            _stopwatch.Restart();
        }

        private void StopAndShowResult()
        {
            _stopwatch.Stop();
            _currentState = GameState.Result;

            long reactionSpeedMs = _stopwatch.ElapsedMilliseconds;
            Display.Text = $"{reactionSpeedMs}ms!\n다시 하려면 클릭하세요!";
            MainPanel.BackColor = Color.SkyBlue;
        }

        private void HandleTooSoon()
        {
            _readyTimer.Stop();
            _currentState = GameState.Result;

            MainPanel.BackColor = Color.Gray;
            Display.Text = "너무 빨랐습니다!\n예측하시면 정확한 결과가 나오지 않습니다!";
        }

        private void ResetGame()
        {
            _currentState = GameState.Ready;
            Return.Visible = true;
            MainPanel.BackColor = Color.LightGray;
            Display.Text = "화면을 클릭하시면 시작합니다!";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
