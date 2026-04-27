namespace WindowsSignIn
{
    public partial class SwipeBrickBreaker : Form
    {
        private System.Windows.Forms.Timer swipeTimer = new System.Windows.Forms.Timer();

        private int score = 0;
        private int ballCount = 1;
        private int pendingBonusCount = 0;

        private List<Brick> bricks = new List<Brick>();
        private List<Ball> balls = new List<Ball>();

        private Point mouseDownPos;
        private Point mouseCurrentPos;

        private bool isDragging = false;
        private bool isFirstBallReturned = false;
        private bool isSpawning = false;

        private float nextStartX;

        public SwipeBrickBreaker()
        {
            InitializeComponent();
            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(GamePanel, true);

            InitGame();

            GamePanel.Paint += GamePanel_Paint;

            GamePanel.MouseDown += GamePanel_MouseDown;
            GamePanel.MouseMove += GamePanel_MouseMove;
            GamePanel.MouseUp += GamePanel_MouseUp;
            GamePanel.MouseDoubleClick += GamePanel_MouseDoubleClick;

            swipeTimer.Tick += GameTimer_Tick;

            Replay.Click += (s, e) => InitGame();
            Return.Click += (s, e) => this.Close();
        }

        private void InitGame()
        {
            score = 1;
            ballCount = 1;

            bricks.Clear();
            balls.Clear();

            nextStartX = GamePanel.Width / 2;
            isFirstBallReturned = false;

            swipeTimer.Interval = 10;

            GenerateNewRow();
            ResetBalls();

            float startY = GamePanel.Height - 30;

            balls.Add(new Ball(new PointF(nextStartX, startY), new PointF(0, 0)));
            GamePanel.Invalidate();
        }

        private void GenerateNewRow()
        {
            Random rand = new Random();
            int brickWidth = 70;
            int brickHeight = 40;
            int padding = 5;
            int spawnChance = Math.Min(90, 40 + (score / 5));

            for (int col = 0; col < 6; col++)
            {
                if (rand.Next(100) < spawnChance)
                {
                    int newHp = score;
                    bricks.Add(new Brick(
                        20 + col * (brickWidth + padding),
                        100,
                        brickWidth, brickHeight, newHp));
                }
            }
        }

        private void ResetBalls()
        {
            float startY = GamePanel.Height - 30;

            foreach (var ball in balls)
            {
                ball.Position = new PointF(nextStartX, startY);
                ball.Velocity = new PointF(0, 0);
                ball.IsActive = false;
            }

            Score.Text = $"점수: {score}점";
            Display.Text = $"공: {ballCount}개";
        }
        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.Clear(Color.FromArgb(30, 30, 30));

            foreach (var brick in bricks)
            {
                brick.Draw(g);
            }

            foreach (var ball in balls)
            {
                ball.Draw(g);
            }

            if (isDragging && balls.Count > 0)
            {
                var startBall = balls[0];

                float dx = mouseDownPos.X - mouseCurrentPos.X;
                float dy = mouseDownPos.Y - mouseCurrentPos.Y;

                // 각도 제한(수평으로 발사 시 무한히 돌 수 있음)
                if (dy > -20)
                {
                    return;
                }

                if (Math.Abs(dx) > 10 || Math.Abs(dy) > 10)
                {
                    float length = (float)Math.Sqrt(dx * dx + dy * dy);

                    float maxLength = 200f;
                    float currentLength = Math.Min(length, maxLength);

                    float unitX = dx / length;
                    float unitY = dy / length;

                    float targetX = startBall.Position.X + (unitX * currentLength);
                    float targetY = startBall.Position.Y + (unitY * currentLength);

                    using (Pen dashedPen = new Pen(Color.White, 2))
                    {
                        dashedPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;

                        g.DrawLine(dashedPen, startBall.Position.X, startBall.Position.Y, targetX, targetY);
                    }
                }
            }
        }

        private void GamePanel_MouseDown(object? sender, MouseEventArgs e)
        {
            isDragging = true;
            mouseDownPos = e.Location;
            mouseCurrentPos = e.Location;
        }

        private void GamePanel_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                mouseCurrentPos = e.Location;
                GamePanel.Invalidate();
            }
        }

        private async void GamePanel_MouseUp(object? sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                isDragging = false;

                float dx = mouseDownPos.X - mouseCurrentPos.X;
                float dy = mouseDownPos.Y - mouseCurrentPos.Y;
                float length = (float)Math.Sqrt(dx * dx + dy * dy);

                if (length > 20 && dy < -20)
                {
                    float unitX = dx / length;
                    float unitY = dy / length;
                    float speed = 10f;

                    isSpawning = true;
                    swipeTimer.Start();

                    foreach (var ball in balls)
                    {
                        ball.Velocity = new PointF(unitX * speed, unitY * speed);
                        ball.IsActive = true;

                        await Task.Delay(50);
                    }

                    for (int i = 0; i < pendingBonusCount; i++)
                    {
                        Ball bonusBall = new Ball(new PointF(nextStartX, GamePanel.Height - 30),
                            new PointF(unitX * speed, unitY * speed), true);

                        bonusBall.IsActive = true;
                        balls.Add(bonusBall);

                        await Task.Delay(50);
                    }
                    isSpawning = false;
                    pendingBonusCount = 0;
                }
                GamePanel.Invalidate();
            }
        }

        private void GamePanel_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (swipeTimer.Enabled)
            {
                SkipTurn();
            }
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            bool allBallsDone = true;

            foreach (var ball in balls)
            {
                if (!ball.IsActive)
                {
                    continue;
                }

                allBallsDone = false;
                ball.Move();

                foreach (var brick in bricks.ToList())
                {
                    if (brick.Hp <= 0)
                    {
                        continue;
                    }

                    RectangleF ballRect = new RectangleF(
                        ball.Position.X - ball.Radius,
                        ball.Position.Y - ball.Radius,
                        ball.Radius * 2, ball.Radius * 2);

                    if (ballRect.IntersectsWith(brick.Rect))
                    {
                        HandleBrickCollision(ball, brick);

                        brick.Hp -= 1;
                        break;
                    }
                }

                // 좌, 우측 벽 충돌 판정
                if (ball.Position.X - ball.Radius <= 0 || ball.Position.X + ball.Radius >= GamePanel.Width)
                {
                    ball.Velocity.X *= -1;
                }

                // 내부 천장 충돌 판정
                if (ball.Position.Y - ball.Radius <= 0)
                {
                    ball.Velocity.Y *= -1;
                }

                //내부 바닥 충돌 판정
                if (ball.Position.Y + ball.Radius >= GamePanel.Height)
                {
                    ball.Velocity = new PointF(0, 0);
                    ball.IsActive = false;

                    if (!isFirstBallReturned)
                    {
                        nextStartX = ball.Position.X;

                        if (nextStartX < 10)
                        {
                            nextStartX = 10;
                        }

                        if (nextStartX > GamePanel.Width - 10)
                        {
                            nextStartX = GamePanel.Width - 10;
                        }

                        isFirstBallReturned = true;
                    }
                }
            }

            if (allBallsDone)
            {
                swipeTimer.Stop();
                FinishTurn();
            }

            GamePanel.Invalidate();
        }

        private void HandleBrickCollision(Ball ball, Brick brick)
        {
            float prevX = ball.Position.X - ball.Velocity.X;
            float prevY = ball.Position.Y - ball.Velocity.Y;

            if (prevX + ball.Radius <= brick.Rect.Left || prevX - ball.Radius >= brick.Rect.Right)
            {
                ball.Velocity.X *= -1;
            }

            else if (prevY + ball.Radius <= brick.Rect.Top || prevY - ball.Radius >= brick.Rect.Bottom)
            {
                ball.Velocity.Y *= -1;
            }
            else
            {
                ball.Velocity.X *= -1;
                ball.Velocity.Y *= -1;
            }
        }

        private void FinishTurn()
        {
            bricks.RemoveAll(b => b.Hp <= 0);
            balls.RemoveAll(b => b.IsBonusBall);

            bool isAllClear = (bricks.Count == 0);

            if (isAllClear)
            {
                pendingBonusCount = Math.Max(5, balls.Count / 2);
            }

            int moveDistance = 45;
            foreach (var brick in bricks)
            {
                brick.Rect.Y += moveDistance;
            }

            if (bricks.Any(b => b.Rect.Bottom >= GamePanel.Height - 50))
            {
                swipeTimer.Stop();
                MessageBox.Show($"게임오버!\n최종 점수: {score}", "Game Over");
                return;
            }

            isFirstBallReturned = false;

            score += 1;

            while (balls.Count < score)
            {
                balls.Add(new Ball(new PointF(GamePanel.Width / 2, GamePanel.Height - 30), new PointF(0, 0)));
                ballCount += 1;
            }

            GenerateNewRow();
            ResetBalls();
        }

        private void SkipTurn()
        {
            if (!swipeTimer.Enabled || isSpawning)
            {
                return;
            }

            swipeTimer.Stop();

            bool allBallsDone = false;
            int safetyCounter = 0;

            while (!allBallsDone && safetyCounter < 5000)
            {
                allBallsDone = true;
                safetyCounter += 1;

                foreach (var ball in balls)
                {
                    if (!ball.IsActive)
                    {
                        continue;
                    }

                    allBallsDone = false;
                    ball.Move();

                    if (ball.Position.X - ball.Radius <= 0 || 
                        ball.Position.X + ball.Radius >= GamePanel.Width)
                    {
                        ball.Velocity.X *= -1;
                    }

                    if (ball.Position.Y - ball.Radius <= 0)
                    {
                        ball.Velocity.Y *= -1;
                    }

                    foreach (var brick in bricks)
                    {
                        if (brick.Hp <= 0)
                        {
                            continue;
                        }

                        RectangleF ballRect = new RectangleF
                        (
                            ball.Position.X - ball.Radius,
                            ball.Position.Y - ball.Radius,
                            ball.Radius * 2, ball.Radius * 2
                        );

                        if (ballRect.IntersectsWith(brick.Rect))
                        {
                            HandleBrickCollision(ball, brick);
                            brick.Hp -= 1;
                            break;
                        }
                    }

                    if (ball.Position.Y + ball.Radius >= GamePanel.Height)
                    {
                        ball.Velocity = new PointF(0, 0);
                        ball.IsActive = false;

                        if (!isFirstBallReturned)
                        {
                            nextStartX = Math.Clamp(ball.Position.X, 20, GamePanel.Width - 20);
                            isFirstBallReturned = true;
                        }
                    }
                }
            }

            FinishTurn();
            GamePanel.Invalidate();
        }
    }
}
