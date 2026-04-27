namespace WindowsSignIn
{ 
    public class Ball
    {
        public PointF Position;
        public PointF Velocity;
        
        public float Radius = 8f;
        
        public bool IsActive = true;
        public bool IsBonusBall = false;

        public Ball(PointF startPos, PointF velocity, bool isBonusBall = false)
        {
            Position = startPos;
            Velocity = velocity;
            IsBonusBall = isBonusBall;
        }

        public void Move()
        {
            Position.X += Velocity.X;
            Position.Y += Velocity.Y;
        }

        public void Draw(Graphics g)
        {
            Brush ballBrush = IsBonusBall ? Brushes.Gold : Brushes.White;

            g.FillEllipse(ballBrush,
                Position.X - Radius, Position.Y - Radius,
                Radius * 2, Radius * 2);
        }
    }
}
