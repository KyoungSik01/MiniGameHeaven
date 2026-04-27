using System.Windows.Markup;

namespace WindowsSignIn
{
    public partial class _2048Game : Form
    {
        private int[,] board = new int[4, 4];

        private Label[,] labelGrid = new Label[4, 4];

        private Random random = new Random();

        private int score = 0;

        public _2048Game()
        {
            InitializeComponent();

            Replay.Click += (s, e) => InitGame();

            Return.Click += (s, e) => this.Close();

            InitGame();
        }

        private void InitGame()
        {
            score = 0;
            Score.Text = $"점수: {score}점";

            GameTable.Controls.Clear();

            Replay.Enabled = false;
            Return.Enabled = false;

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    board[i, j] = 0;

                    Label lbl = new Label
                    {
                        Text = "",
                        Dock = DockStyle.Fill,
                        Margin = new Padding(5),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("맑은 고딕", 20, FontStyle.Bold),
                        BackColor = Color.FromArgb(205, 193, 180)
                    };

                    labelGrid[i, j] = lbl;
                    GameTable.Controls.Add(lbl, j, i);
                }
            }

            GenerateNewNumber();
            GenerateNewNumber();

            UpdateBoardUI();
        }

        private async void GenerateNewNumber()
        {
            var emptyCells = new List<(int, int)>();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (board[i, j] == 0)
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }

            if (emptyCells.Count > 0)
            {
                var (r, c) = emptyCells[random.Next(emptyCells.Count)];
                board[r, c] = random.Next(10) < 9 ? 2 : 4;

                UpdateBoardUI();
                await PlaySpawnAnimation(labelGrid[r, c]);
            }
        }

        private bool Move(int direction) //  0 : Left  /  1 : Right  /  2 : Up  /  3 : Down
        {
            bool isMoved = false;

            for (int i = 0; i < 4; i++)
            {
                List<int> line = new List<int>();
                // 1. 방향에 따라 한 줄 데이터 순서대로 가져오기
                for (int j = 0; j < 4; j++)
                {
                    int val = GetValueByDirection(direction, i, j);
                    if (val != 0)
                    {
                        line.Add(val);
                    }
                }

                List<int> merged = new List<int>();
                // 2. 합치기, 점수 계산 (방향무관 공통)
                for (int j = 0; j < line.Count; j++)
                {
                    if (j < line.Count - 1 && line[j] == line[j + 1])
                    {
                        merged.Add(line[j] * 2);
                        score += line[j] * 2;
                        isMoved = true;
                        j++;
                    }
                    else
                    {
                        merged.Add(line[j]);
                    }
                }

                //3. 다시 보드에 갱신
                for (int j = 0; j < 4; j++)
                {
                    int newValue = (j < merged.Count) ? merged[j] : 0;
                    if (GetValueByDirection(direction, i, j) != newValue)
                    {
                        isMoved = true;
                    }

                    SetValueByDirection(direction, i, j, newValue);
                }
            }

            return isMoved;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool moved = false;

            switch (keyData)
            {
                case Keys.Left:
                    moved = Move(0);
                    break;
                case Keys.Right:
                    moved = Move(1);
                    break;
                case Keys.Up:
                    moved = Move(2);
                    break;
                case Keys.Down:
                    moved = Move(3);
                    break;
            }

            if (moved)
            {
                GenerateNewNumber();
                UpdateBoardUI();
                CheckGameOver();
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        
        private void UpdateBoardUI()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    int val = board[i, j];
                    labelGrid[i, j].Text = (val == 0) ? "" : val.ToString();
                    labelGrid[i, j].BackColor = GetColorByValue(val);
                    labelGrid[i, j].Font = new Font("맑은 고딕", val < 1000 ? 20 : 15, FontStyle.Bold);
                    labelGrid[i, j].ForeColor = GetForeColorByValue(val);
                }
            }
            Score.Text = $"점수: {score}점";
        }

        private void CheckGameOver()
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (board[i, j] == 0)
                    {
                        return;
                    }
                }
            }

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (j < 3 && board[i, j] == board[i, j + 1])
                    {
                        return;
                    }
                    if (i < 3 && board[i, j] == board[i + 1, j])
                    {
                        return;
                    }
                }
            }

            MessageBox.Show($"게임 오버! \n최종 점수: {score}", "Game Over");
            Replay.Enabled = true;
            Return.Enabled = true;
            return;
        }

        private async Task PlaySpawnAnimation(Label lbl)
        {
            float originalSize = 20f;

            for (float size = 1f; size < originalSize; size += 4f)
            {
                lbl.Font = new Font(lbl.Font.FontFamily, size, FontStyle.Bold);
                await Task.Delay(20);
            }

            lbl.Font = new Font(lbl.Font.FontFamily, originalSize, FontStyle.Bold);
        }

        private Color GetColorByValue(int value)
        {
            return value switch
            {
                2 => Color.FromArgb(238, 228, 218),
                4 => Color.FromArgb(237, 224, 200),
                8 => Color.FromArgb(242, 177, 121),
                16 => Color.FromArgb(245, 149, 99),
                32 => Color.FromArgb(246, 124, 95),
                64 => Color.FromArgb(246, 94, 59),
                128 => Color.FromArgb(237, 207, 114),
                256 => Color.FromArgb(237, 204, 97),
                512 => Color.FromArgb(237, 200, 80),
                1024 => Color.FromArgb(237, 197, 63),
                2048 => Color.Gold,
                _ => Color.FromArgb(205, 193, 180)
            };
        }

        private Color GetForeColorByValue(int value)
        {
            return (value <= 4) ? Color.FromArgb(119, 110, 101) : Color.White;
        }

        private int GetValueByDirection(int dir, int i, int j)
        {
            return dir switch
            {
                0 => board[i, j],
                1 => board[i, 3 - j],
                2 => board[j, i],
                3 => board[3 - j, i],
                _ => 0
            };
        }

        private void SetValueByDirection(int dir, int i, int j, int value)
        {
            switch (dir)
            {
                case 0:
                    board[i, j] = value;
                    break;
                case 1:
                    board[i, 3 - j] = value;
                    break;
                case 2:
                    board[j, i] = value;
                    break;
                case 3:
                    board[3 - j, i] = value;
                    break;
            }
        }
    }
}
