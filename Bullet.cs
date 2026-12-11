namespace OneLastBullet
{
    public class Bullet : GameObject
    {
        public Bullet(int x, int y) : base(null, x, y, 18)
        {
            Width = 6;
            Height = 14;
        }

        // bullets go up instead of down
        public override void Move()
        {
            Y -= Speed;
        }

        public override void Draw(Graphics g)
        {
            g.FillRectangle(Brushes.Gold, Bounds);
        }
    }
}
