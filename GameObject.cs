namespace OneLastBullet
{
    // Anything on the screen. Zombies and ammo boxes use this class directly.
    public class GameObject
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public int Speed;
        private Image image;

        public GameObject(Image image, int x, int y, int speed)
        {
            this.image = image;
            X = x;
            Y = y;
            Speed = speed;

            if (image != null)
            {
                Width = image.Width;
                Height = image.Height;
            }
        }

        // the rectangle around the object, used to check collisions
        public Rectangle Bounds
        {
            get { return new Rectangle(X, Y, Width, Height); }
        }

        // most objects fall down
        public virtual void Move()
        {
            Y += Speed;
        }

        public virtual void Draw(Graphics g)
        {
            g.DrawImage(image, Bounds);
        }
    }
}
