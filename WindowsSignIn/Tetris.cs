namespace WindowsSignIn
{
    public partial class Tetris : Form
    {
        private int[,] board = new int[20, 10];
        private int[,] currentPiece;
        private int[,] nextPiece;
        private int[,] heldPiece;

        private Point[] wallKickData =
        {
            new Point(0, 0),   // 1. 제자리
            new Point(-1, 0),  // 2. 왼쪽 1칸 (오른쪽 벽 대응)
            new Point(1, 0),   // 3. 오른쪽 1칸 (왼쪽 벽 대응)
            new Point(0, -1),  // 4. 위로 1칸 (바닥 대응)
            new Point(-2, 0),  // 5. 왼쪽 2칸 (I 블록 대응)
            new Point(2, 0),   // 6. 오른쪽 2칸 (I 블록 대응)
            new Point(-1, -1), // 7. 대각선
            new Point(1, -1)   // 8. 대각선
        };


        private int curX, curY;
        private int score = 0;

        private bool canHold = true;
        private bool isGameOver = false;

        private System.Windows.Forms.Timer TetrisTimer = new System.Windows.Forms.Timer();
        private Random rand = new Random();

        private Color[] colors =
        {
            Color.Black, Color.Cyan, Color.Blue, Color.Orange,
            Color.Yellow, Color.Green, Color.Purple, Color.Red
        };

        private List<int[,]> tetrominoes = new List<int[,]>
        {
            new int[,] { {0, 0, 0, 0}, {1, 1, 1, 1}, {0, 0, 0, 0}, {0, 0, 0, 0} },           // I
            new int[,] { {2, 0, 0}, {2, 2, 2} },                                             // J
            new int[,] { {0, 0, 3}, {3, 3, 3} },                                             // L
            new int[,] { {4, 4}, {4, 4} },                                                   // O
            new int[,] { {0, 5, 5}, {5, 5, 0} },                                             // S
            new int[,] { {0, 6, 0}, {6, 6, 6} },                                             // T
            new int[,] { {7, 7, 0}, {0, 7, 7} }                                              // Z
        };

        public Tetris()
        {
            InitializeComponent();

            InitGame();

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, GamePanel, new object[] { true });

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, Display, new object[] { true });

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, SavePanel, new object[] { true });

            TetrisTimer.Interval = 500;
            TetrisTimer.Tick += TetrisTimer_Tick;

            GamePanel.Paint += GamePanel_Paint;
            Display.Paint += DisplayPanel_Paint;
            SavePanel.Paint += SavePanel_Paint;

            Replay.Click += (s, e) => InitGame();
            Return.Click += (s, e) => this.Close();
        }

        private void InitGame()
        {
            board = new int[20, 10];
            
            score = 0;
            
            nextPiece = null;
            heldPiece = null;
            
            isGameOver = false;
            canHold = true;

            Replay.Enabled = false;
            Return.Enabled = false;

            Score.Text = $"점수:\n{score}점";

            SpawnPiece();
            TetrisTimer.Start();
        }

        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int tileSize = 30;

            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    if (board[y, x] > 0)
                    {
                        DrawTile(g, x * tileSize, y * tileSize, colors[board[y, x]]);
                    }
                }
            }

            if (currentPiece != null)
            {
                for (int i = 0; i < currentPiece.GetLength(0); i++)
                {
                    for (int j = 0; j < currentPiece.GetLength(1); j++)
                    {
                        if (currentPiece[i, j] > 0)
                        {
                            DrawGhostPiece(g, tileSize);
                            DrawTile(g, (curX + j) * tileSize, (curY + i) * tileSize, colors[currentPiece[i, j]]);
                        }
                    }
                }
            }
        }

        private void DisplayPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (nextPiece == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(30, 30, 30));

            int tileSize = 20;

            int rows = nextPiece.GetLength(0);
            int cols = nextPiece.GetLength(1);

            int offsetX = (Display.Width - (cols * tileSize)) / 2;
            int offsetY = (Display.Height - (rows * tileSize)) / 2;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int colorIndex = nextPiece[i, j];
                    if (colorIndex > 0)
                    {
                        Rectangle rect = new Rectangle(offsetX + (j * tileSize),
                            offsetY + (i * tileSize),
                            tileSize, tileSize);

                        using (SolidBrush brush = new SolidBrush(colors[colorIndex]))
                        {
                            g.FillRectangle(brush, rect);
                        }

                        g.DrawRectangle(Pens.White, rect);
                    }
                }
            }
        }

        private void SavePanel_Paint(object? sender, PaintEventArgs e)
        {
            if (heldPiece == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(30, 30, 30));

            int tileSize = 20;

            int rows = heldPiece.GetLength(0);
            int cols = heldPiece.GetLength(1);

            int offsetX = (SavePanel.Width - (cols * tileSize)) / 2;
            int offsetY = (SavePanel.Height - (rows * tileSize)) / 2;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int colorIndex = heldPiece[i, j];
                    if (colorIndex > 0)
                    {
                        Rectangle rect = new Rectangle(offsetX + (j * tileSize),
                            offsetY + (i * tileSize),
                            tileSize, tileSize);

                        using (SolidBrush brush = new SolidBrush(colors[colorIndex]))
                        {
                            g.FillRectangle(brush, rect);
                        }

                        g.DrawRectangle(Pens.White, rect);
                    }
                }
            }
        }

        private void DrawTile(Graphics g, int x, int y, Color color)
        {
            g.FillRectangle(new SolidBrush(color), x + 1, y + 1, 28, 28);

            using (Pen lightPen = new Pen(Color.FromArgb(80, Color.White)))
            {
                g.DrawLine(lightPen, x + 1, y + 1, x + 28, y + 1); // 윗선
                g.DrawLine(lightPen, x + 1, y + 1, x + 1, y + 28); // 왼쪽선
            }

            g.DrawRectangle(Pens.Black, x, y, 30, 30);
        }

        private void SpawnPiece()
        {
            if (nextPiece == null)
            {
                nextPiece = tetrominoes[rand.Next(tetrominoes.Count)];
            }

            canHold = true;

            currentPiece = nextPiece;
            nextPiece = tetrominoes[rand.Next(tetrominoes.Count)];

            curX = 5 - (currentPiece.GetLength(1) / 2);
            curY = 0;

            if (!CanMove(curX, curY, currentPiece))
            {
                TetrisTimer.Stop();
                isGameOver = true;
                MessageBox.Show($"최종 점수: {score}점!", "Game Over");

                Replay.Enabled = true;
                Return.Enabled = true;
            }

            GamePanel.Invalidate();
            Display.Invalidate();
        }

        private bool CanMove(int newX, int newY, int[,] piece)
        {
            for (int i = 0; i < piece.GetLength(0); i++)
            {
                for (int j = 0; j < piece.GetLength(1); j++)
                {
                    if (piece[i, j] > 0)
                    {
                        int targetX = newX + j;
                        int targetY = newY + i;

                        if (targetX < 0 || targetX >= 10 || targetY >= 20)
                        {
                            return false;
                        }

                        if (targetY >= 0 && board[targetY, targetX] > 0)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private void TetrisTimer_Tick(object? sender, EventArgs e)
        {
            if (CanMove(curX, curY + 1, currentPiece))
            {
                curY += 1;
            }
            else
            {
                LockPiece();
                ClearLines();
                SpawnPiece();
            }

            GamePanel.Invalidate();
        }

        private void LockPiece()
        {
            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    if (currentPiece[i, j] > 0)
                    {
                        board[curY + i, curX + j] = currentPiece[i, j];
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (isGameOver)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            switch (keyData)
            {
                case Keys.Left:
                    if (CanMove(curX - 1, curY, currentPiece))
                    {
                        curX -= 1;
                    }
                    break;
                case Keys.Right:
                    if (CanMove(curX + 1, curY, currentPiece))
                    {
                        curX += 1;
                    }
                    break;
                case Keys.Down:
                    if (CanMove(curX, curY + 1, currentPiece))
                    {
                        curY += 1;
                    }
                    break;
                case Keys.Z:
                    RotatePiece();
                    break;
                case Keys.X:
                    while (CanMove(curX, curY + 1, currentPiece))
                    {
                        curY += 1;
                    }
                    LockPiece();
                    ClearLines();
                    SpawnPiece();

                    GamePanel.Invalidate();
                    Display.Invalidate();
                    SavePanel.Invalidate();
                    break;
                case Keys.C:
                    HoldPiece();
                    break;
            }
            GamePanel.Invalidate();
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void RotatePiece()
        {
            int rows = currentPiece.GetLength(0);
            int cols = currentPiece.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    rotated[j, rows - 1 - i] = currentPiece[i, j];
                }
            }

            foreach (Point kick in wallKickData)
            {
                int testX = curX + kick.X;
                int testY = curY + kick.Y;

                if (CanMove(testX, testY, rotated))
                {
                    curX = testX;
                    curY = testY;
                    currentPiece = rotated;

                    //CheckTSpin(curX, curY, currentPiece);
                    break;
                }
            }
        }

        private void ClearLines()
        {
            int linesCleared = 0;

            for (int y = 19; y > 0; y--)
            {
                bool isFull = true;
                for (int x = 0; x < 10; x++)
                {
                    if (board[y, x] == 0)
                    {
                        isFull = false;
                        break;
                    }
                }

                if (isFull)
                {
                    for (int ty = y; ty > 0; ty--)
                    {
                        for (int tx = 0; tx < 10; tx++)
                        {
                            board[ty, tx] = board[ty - 1, tx];
                        }
                    }

                    for (int tx = 0; tx < 10; tx++)
                    {
                        board[0, tx] = 0;
                    }

                    linesCleared += 1;
                    y += 1;
                }
            }

            if (linesCleared > 0)
            {
                UpdateScore(linesCleared);
            }
        }

        private void UpdateScore(int lines)
        {
            int[] bonus = { 0, 100, 300, 500, 800 };
            score += bonus[lines];

            Score.Text = $"점수:\n{score}점";

            int newInterval = Math.Max(100, 500 - (score / 500) * 50);
            TetrisTimer.Interval = newInterval;

        }

        private void DrawGhostPiece(Graphics g, int tileSize)
        {
            int ghostY = curY;

            while (CanMove(curX, ghostY + 1, currentPiece))
            {
                ghostY += 1;
            }

            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    if (currentPiece[i, j] > 0)
                    {
                        using (SolidBrush ghostBrush = new SolidBrush(Color.FromArgb(50, colors[currentPiece[i, j]])))
                        {
                            g.FillRectangle(ghostBrush, (curX + j) * tileSize, (ghostY + i) * tileSize, tileSize, tileSize);
                            g.DrawRectangle(Pens.Gray, (curX + j) * tileSize, (ghostY + i) * tileSize, tileSize, tileSize);
                        }
                    }
                }
            }
        }

        private void HoldPiece()
        {
            if (!canHold)
            {
                return;
            }

            if (heldPiece == null)
            {
                heldPiece = tetrominoes.Find(t => IsSamePiece(t, currentPiece));
                SpawnPiece();
            }
            else
            {
                int[,] temp = heldPiece;
                heldPiece = tetrominoes.Find(t => IsSamePiece(t, currentPiece));
                currentPiece = temp;

                curX = 5 - (currentPiece.GetLength(1) / 2);
                curY = 0;
            }

            canHold = false;
            SavePanel.Invalidate();
            GamePanel.Invalidate();
        }

        private bool IsSamePiece(int[,] a, int[,] b)
        {
            int valA = 0;
            foreach (int v in a)
            {
                if (v > 0)
                {
                    valA = v;
                    break;
                }
            }

            int valB = 0;
            foreach (int v in b)
            {
                if (v > 0)
                {
                    valB = v;
                    break;
                }
            }

            return valA == valB;
        }
    }
}
