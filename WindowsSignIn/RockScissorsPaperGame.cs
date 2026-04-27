namespace WindowsSignIn
{
    public partial class RockScissorsPaperGame : Form
    {
        private const int INTERVAL = 100;
        private const int RESTART_DELAY = 1500;

        private Image[] handImages;
        private int currentIdx;
        private bool isGameRunning = true;
        private int WinCount = 0;
        private int DrawCount = 0;
        private int LoseCount = 0;

        private Random random = new Random();

        private enum Hand{ Rock, Scissors, Paper };


        public RockScissorsPaperGame()
        {
            InitializeComponent();

            handImages = new Image[]
            {
                Resource.Rock,
                Resource.Scissors,
                Resource.Paper
            };

            SetupRPSGame();
        }

        private void SetupRPSGame()
        {
            animTimer.Interval = INTERVAL;
            animTimer.Tick += AnimTimer_Tick;
            animTimer.Start();

            RockBtn.Click += UserSelect_Click;
            ScissorsBtn.Click += UserSelect_Click;
            PaperBtn.Click += UserSelect_Click;

            Return.Click += (s, e) => this.Close();

            RefreshScore();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            currentIdx = (currentIdx + 1) % handImages.Length;
            pcBox.Image = handImages[currentIdx];
        }

        private async void UserSelect_Click(object? sender, EventArgs e)
        {
            if (!isGameRunning || sender is not Button btn)
            {
                return;
            }

            isGameRunning = false;
            animTimer.Stop();

            currentIdx = random.Next(handImages.Length);
            pcBox.Image = handImages[currentIdx];

            string tagValue = btn.Tag?.ToString() ?? "";

            if (Enum.TryParse(tagValue, out Hand userHand))
            {
                Hand pcHand = (Hand)currentIdx;
                DetermineWinner(userHand, pcHand);
            }
            else
            {
                MessageBox.Show("버튼의 Tag 설정이 잘못되었습니다!");
            }


            await Task.Delay(RESTART_DELAY);

            if (!this.IsDisposed)
            {
                RestartGame();
            }
        }

        private void DetermineWinner(Hand userHand, Hand pcHand)
        {
            if (userHand == pcHand)
            {
                Result.Text = "비겼습니다!";
                DrawCount += 1;
            }

            else if ((userHand == Hand.Rock && pcHand == Hand.Scissors) ||
                     (userHand == Hand.Scissors && pcHand == Hand.Paper) ||
                     (userHand == Hand.Paper && pcHand == Hand.Rock))
            {
                Result.Text = "승리하였습니다!";
                WinCount += 1;
            }
            else
            {
                Result.Text = "패배하였습니다...";
                LoseCount += 1;
            }

            RefreshScore();
        }

        private void RestartGame()
        {
            Display.Text = "가위...바위...보!";
            isGameRunning = true;
            animTimer.Start();
        }

        private void RefreshScore()
        {
            Score.Text = $"Win: {WinCount}\nDraw: {DrawCount}\nLose: {LoseCount}";
        }
    }
}
