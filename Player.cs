namespace OneLastBullet
{
    public class Player : GameObject
    {
        public Player(Image image, int x, int y) : base(image, x, y, 10)
        {
        }

        public void MoveLeft()
        {
            if (X > 0) X -= Speed;
        }

        public void MoveRight(int screenWidth)
        {
            if (X + Width < screenWidth) X += Speed;
        }
    }
}
