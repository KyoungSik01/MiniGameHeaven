using Accessibility;
using System.Drawing.Text;

namespace WindowsSignIn
{
    public partial class PairCardGame : Form
    {
        private Button? firstSelected;
        private Button? secondSelected;

        private bool isProcessing = false;

        private int matchedCount = 0;

        private float elapsedSeconds = 0f;

        private bool isFirstClick = true;

        public PairCardGame()
        {
            InitializeComponent();

            InitGame();

            GameTimer.Tick += GameTimer_Tick;

            Replay.Click += (s, e) => InitGame();

            Return.Click += (s, e) => this.Close();
        }

        private void InitGame()
        {
            List<int> cardIndices = new List<int>();
            GameTimer.Stop();
            elapsedSeconds = 0f;
            isFirstClick = true;
            TimeScore.Text = "시간: 0.0초";
            matchedCount = 0;           

            for (int i = 0; i < 16; i++)
            {
                cardIndices.Add(i);
                cardIndices.Add(i);
            }

            Random rand = new Random();
            cardIndices = cardIndices.OrderBy(x => rand.Next()).ToList();

            CardTable.Controls.Clear();
            for (int i = 0; i < 32; i++)
            {
                Button btn = new Button
                {
                    Dock = DockStyle.Fill,
                    Tag = cardIndices[i],
                    BackgroundImage = Resource.CardBack,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Image = null
                };
                btn.Click += Card_Click;
                CardTable.Controls.Add(btn);
            }
        }

        private async void Card_Click(object? sender, EventArgs e)
        {
            if (isProcessing)
            {
                return;
            }

            if (sender is not Button clickedBtn)
            {
                return;
            }

            if (clickedBtn == firstSelected)
            {
                return;
            }

            if (clickedBtn.Tag is int cardIdx)
            {
                clickedBtn.BackgroundImage = GetImageByIndex(cardIdx);
            }

            if (isFirstClick)
            {
                GameTimer.Start();
                isFirstClick = false;
            }

            if (firstSelected == null)
            {
                firstSelected = clickedBtn;
            }
            else
            {
                secondSelected = clickedBtn;
                isProcessing = true;

                if(firstSelected.Tag is int firstIdx && secondSelected.Tag is int secondIdx)
                {
                    if (firstIdx == secondIdx)
                    {
                        firstSelected.Enabled = false;
                        secondSelected.Enabled = false;

                        matchedCount += 1;
                        Score.Text = $"점수: {matchedCount}";

                        firstSelected = null;
                        secondSelected = null;
                        isProcessing = false;

                        if (matchedCount == 16)
                        {
                            GameTimer.Stop();
                            MessageBox.Show($"축하합니다! \n현재 기록: {elapsedSeconds:F1}초!", "클리어!");

                        }
                    }
                    else
                    {
                        await Task.Delay(750);

                        firstSelected.BackgroundImage = Resource.CardBack;
                        secondSelected.BackgroundImage = Resource.CardBack;

                        firstSelected = null;
                        secondSelected = null;
                        isProcessing = false;
                    }
                }
            }
        }

        private Image GetImageByIndex(int index)
        {
            return index switch
            {
                0 => Resource.Spade_King,
                1 => Resource.Spade_Queen,
                2 => Resource.Spade_Jack,
                3 => Resource.Spade_Ace,
                4 => Resource.Heart_King,
                5 => Resource.Heart_Queen,
                6 => Resource.Heart_Jack,
                7 => Resource.Heart_Ace,
                8 => Resource.Clover_King,
                9 => Resource.Clover_Queen,
                10 => Resource.Clover_Jack,
                11 => Resource.Clover_Ace,
                12 => Resource.Diamond_King,
                13 => Resource.Diamond_Queen,
                14 => Resource.Diamond_Jack,
                15 => Resource.Diamond_Ace,
                _ => Resource.CardBack
            };
        }

        private void GameTimer_Tick(object? sender , EventArgs e)
        {
            elapsedSeconds += 0.1f;
            TimeScore.Text = $"시간: {elapsedSeconds:F1}초";
        }

        private void PairCardGame_Load(object sender, EventArgs e)
        {

        }
    }
}
