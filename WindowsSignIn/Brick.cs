namespace WindowsSignIn
{
    public class Brick
    {
        public Rectangle Rect;
        public int Hp;
        public int Max_Hp;

        public Brick(int x, int y, int width, int height, int hp)
        {
            Rect = new Rectangle(x, y, width, height);
            Max_Hp = hp;
            Hp = Max_Hp;
        }

        public void Draw(Graphics g)
        {
            if (Hp <= 0)
            {
                return;
            }

            Color brickColor = GetBrickColor();
            using (SolidBrush brush = new SolidBrush(brickColor))
            {
                g.FillRectangle(brush, Rect);
            }

            g.DrawRectangle(Pens.DimGray, Rect);

            string hpText = Hp.ToString();
            Font font = new Font("맑은 고딕", 10, FontStyle.Bold);
            SizeF textSize = g.MeasureString(hpText, font);
            g.DrawString(hpText, font, Brushes.Black,
                Rect.X + (Rect.Width - textSize.Width) / 2,
                Rect.Y + (Rect.Height - textSize.Height) / 2);

        }

        private Color GetBrickColor()
        {
            int intensity = Math.Min(255, 100 + (Hp * 10));
            return Color.FromArgb(255, intensity, 100, 100);
        }
    }
}
