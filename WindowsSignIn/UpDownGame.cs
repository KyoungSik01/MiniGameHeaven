namespace WindowsSignIn
{
    public partial class UpDownGame : Form
    {
        private const int MAX_CHANCE = 6;
        private const int MIN_NUMBER = 0;
        private const int MAX_NUMBER = 101;
        private const int DELAY_CLOSE = 2500;

        private int chance = 0;
        private int Number = 0;

        public UpDownGame()
        {
            InitializeComponent();

            SetupGame();
        }

        private async Task SetupGame()
        {
            Number = 0;
            Display.Text = "게임을 시작하겠습니다";

            await Task.Delay(1000);

            var rand = new Random();
            Number = rand.Next(MIN_NUMBER, MAX_NUMBER);
            chance = MAX_CHANCE;

            Display.Text = "1부터 100까지의 수 중 \n 맞출 숫자를 입력해주세요";
            RefreshChanceText();
            InputField.SetAcceptButton(InputBtn);
        }

        private async void InputBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(InputField.Text, out int inputNumber) || 
                inputNumber > MAX_NUMBER || inputNumber < MIN_NUMBER)
            {
                MessageBox.Show($"{MIN_NUMBER + 1}~{MAX_NUMBER - 1} 사이의 숫자를 입력해주세요!");
                InputField.RefreshInput();
                return;
            }

            InputField.RefreshInput();

            if (inputNumber == Number)
            {
                await EndGameSequence(true);
                return;
            }

            else if (inputNumber < Number)
            {
                Hint.Text = "Up!";
                chance -= 1;
            }

            else
            {
                Hint.Text = "Down!";
                chance -= 1;
            }

            RefreshChanceText();

            if (chance <= 0)
            {
                await EndGameSequence(false);
            }
        }

        private void RefreshChanceText()
        {
            Chance.Text = $"남은 기회: {chance}회";
        }

        private async Task EndGameSequence(bool isWin)
        {
            InputBtn.Enabled = false;
            InputField.Enabled = false;

            if (isWin)
            {
                Display.Text = "축하드립니다! \n 게임에서 승리하셨습니다.";
                Hint.Text = "Correct!";
            }

            else
            {
                Display.Text = $"정답은 {Number}입니다. \n 다시 도전해주십시오.";
                Hint.Text = "Game Over";
            }

            await Task.Delay(DELAY_CLOSE);

            this.Close();
        }
    }
}
