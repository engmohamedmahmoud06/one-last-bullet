namespace OneLastBullet
{
    // An item that gives one extra life. It has no picture, so it draws a red heart.
    public class Heart : GameObject
    {
        public Heart(int x) : base(null, x, -40, 4)
        {
            Width = 40;
            Height = 40;
        }

        public override void Draw(Graphics g)
        {
            using Font font = new Font("Segoe UI Symbol", 22);
            g.DrawString("♥", font, Brushes.Red, X, Y);
        }
    }
}
