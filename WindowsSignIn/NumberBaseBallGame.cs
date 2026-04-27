namespace WindowsSignIn
{
    public partial class NumberBaseBallGame : Form
    {
        private List<int> targetNumbers = new List<int>();
        private List<int> userInputs = new List<int>();

        private int attempCount = 0;

        public NumberBaseBallGame()
        {
            InitializeComponent();

            InitGame();

            Replay.Click += (s, e) => InitGame();

            Return.Click += (s, e) => this.Close();
        }

        private void InitGame()
        {
            attempCount = 0;
            History.Items.Clear();

            GenerateNumberPadTable();
            GenerateTargetNumbers();
            UpdateInputDisplay();
            ResetInput();

            userInputs.Clear();            
        }

        private void GenerateTargetNumbers()
        {
            Random rand = new Random();
            targetNumbers = Enumerable.Range(0, 10)
                .OrderBy(x => rand.Next())
                .Take(3)
                .ToList();
                
        }

        private void GenerateNumberPadTable()
        {
            NumberPadTable.Controls.Clear();
            string[] keys =
            {
                "7", "8", "9",
                "4", "5", "6",
                "1", "2", "3",
                "C", "0", "E"
            };

            foreach(var key in keys)
            {
                Button btn = new Button
                {
                    Dock = DockStyle.Fill,
                    Text = key,
                    Tag = key,
                    Font = new Font("Consolas", 15, FontStyle.Bold)
                };

                if (key == "C")
                {
                    btn.Text = "Clear";
                    btn.Click += (s, e) => ResetInput();
                }

                else if (key == "E")
                {
                    btn.Text = "Enter";
                    btn.Click += (s, e) => CheckAnswer();
                }

                else
                {
                    btn.Click += Num_Click;
                }

                NumberPadTable.Controls.Add(btn);
            }
        }

        private void CheckAnswer()
        {
            if (userInputs.Count < 3)
            {
                MessageBox.Show("숫자 3개를 모두 골라주세요!", "Error");
                return;
            }

            var (strike, ball) = CheckResult(userInputs);

            string inputStr = string.Join("", userInputs);
            string resultStr = (strike == 0 && ball == 0) ? "Out" : $"{strike}S {ball}B";
            History.Items.Insert(0, $"{attempCount}회차 : {inputStr} -> {resultStr}");

            if (strike == 3)
            {
                MessageBox.Show("홈런! 정답입니다!", "승리");
                return;
            }
            else
            {
                ResetInput();
            }
        }

        private (int strike, int ball) CheckResult(List<int> userNumbers)
        {
            int strike = 0;
            int ball = 0;

            for (int i = 0; i < 3; i++)
            {
                if (userNumbers[i] == targetNumbers[i])
                {
                    strike += 1;
                }
                else if (targetNumbers.Contains(userNumbers[i]))
                {
                    ball += 1;
                }
            }

            attempCount += 1;

            return (strike, ball);
        }

        private void Num_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn)
            {
                return;
            }

            int num = int.Parse(btn.Text);

            if (userInputs.Count < 3 && !userInputs.Contains(num))
            {
                userInputs.Add(num);
                UpdateInputDisplay();
                btn.Enabled = false;
            }

            return;
        }

        private void ResetInput()
        {
            userInputs.Clear();
            UpdateInputDisplay();

            foreach (Control control in NumberPadTable.Controls)
            {
                if (control is Button btn)
                {
                    if (int.TryParse(btn.Text, out _))
                    {
                        btn.Enabled = true;
                    }
                }
            }
        }

        private void UpdateInputDisplay()
        {
            string display = "";
            for (int i = 0; i < 3; i++)
            {
                if (i < userInputs.Count)
                {
                    display += $" {userInputs[i]} ";
                }
                else
                {
                    display += " _ ";
                }
            }

            Display.Text = display;
            Chance.Text = $"시도 횟수: {attempCount}회";
        }
    }
}
