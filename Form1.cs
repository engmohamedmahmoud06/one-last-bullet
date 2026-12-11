namespace OneLastBullet
{
    public partial class Form1 : Form
    {
        Image playerImage = LoadImage("up.png");
        Image zombieImage = LoadImage("zdown.png");
        Image ammoImage = LoadImage("ammo-Image.png");

        Player player;
        List<GameObject> zombies = new List<GameObject>();
        List<Bullet> bullets = new List<Bullet>();
        GameObject ammoBox;
        Heart heart;
        Random random = new Random();

        bool goLeft, goRight, paused;
        int kills, lives, ammo, spawnCounter;
        string message = "ONE LAST BULLET\n\nPress Enter to start";

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true; // stops flickering
        }

        static Image LoadImage(string name)
        {
            return Image.FromFile(Path.Combine(AppContext.BaseDirectory, "Resources", name));
        }

        void StartGame()
        {
            player = new Player(playerImage, 365, ClientSize.Height - 110);
            zombies.Clear();
            bullets.Clear();
            ammoBox = null;
            heart = null;

            kills = 0;
            lives = 3;
            ammo = 15;
            spawnCounter = 0;
            goLeft = false;
            goRight = false;
            message = "";

            GameTimer.Start();
        }

        // the game loop: runs every 20 milliseconds
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (goLeft) player.MoveLeft();
            if (goRight) player.MoveRight(ClientSize.Width);

            SpawnZombie();
            MoveBullets();
            MoveZombies();
            MoveItems();

            if (lives <= 0)
            {
                GameTimer.Stop();
                message = "GAME OVER\n\nKills: " + kills + "\n\nPress Enter to play again";
            }

            Invalidate(); // redraw the screen
        }

        void SpawnZombie()
        {
            spawnCounter++;

            if (spawnCounter == 50)
            {
                int x = random.Next(0, ClientSize.Width - zombieImage.Width);
                int speed = 3 + kills / 10; // faster every 10 kills
                zombies.Add(new GameObject(zombieImage, x, 0, speed));
                spawnCounter = 0;
            }
        }

        void MoveBullets()
        {
            // loop backwards so removing an item is safe
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Move();

                if (bullets[i].Y < 0)
                {
                    bullets.RemoveAt(i);
                }
            }
        }

        void MoveZombies()
        {
            for (int i = zombies.Count - 1; i >= 0; i--)
            {
                GameObject zombie = zombies[i];
                zombie.Move();

                // the zombie hit the player or reached the bottom
                if (zombie.Bounds.IntersectsWith(player.Bounds) || zombie.Y + zombie.Height >= ClientSize.Height)
                {
                    zombies.RemoveAt(i);
                    lives--;
                    continue;
                }

                // check if a bullet hit this zombie
                for (int j = bullets.Count - 1; j >= 0; j--)
                {
                    if (bullets[j].Bounds.IntersectsWith(zombie.Bounds))
                    {
                        bullets.RemoveAt(j);
                        zombies.RemoveAt(i);
                        AddKill();
                        break;
                    }
                }
            }
        }

        void AddKill()
        {
            kills++;

            // a heart drops every 10 kills
            if (kills % 10 == 0)
            {
                heart = new Heart(random.Next(0, ClientSize.Width - 40));
            }
        }

        void MoveItems()
        {
            // drop an ammo box when ammo is low
            if (ammoBox == null && ammo <= 3)
            {
                int x = random.Next(0, ClientSize.Width - ammoImage.Width);
                ammoBox = new GameObject(ammoImage, x, 0, 4);
            }

            if (ammoBox != null)
            {
                ammoBox.Move();

                if (ammoBox.Bounds.IntersectsWith(player.Bounds))
                {
                    ammo += 10;
                    ammoBox = null;
                }
                else if (ammoBox.Y > ClientSize.Height)
                {
                    ammoBox = null; // missed
                }
            }

            if (heart != null)
            {
                heart.Move();

                if (heart.Bounds.IntersectsWith(player.Bounds))
                {
                    lives++;
                    heart = null;
                }
                else if (heart.Y > ClientSize.Height)
                {
                    heart = null; // missed
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) goLeft = true;
            if (e.KeyCode == Keys.Right) goRight = true;

            // Enter starts a game when none is running
            if (e.KeyCode == Keys.Enter && !GameTimer.Enabled && !paused)
            {
                StartGame();
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) goLeft = false;
            if (e.KeyCode == Keys.Right) goRight = false;

            // one bullet for each press of Space
            if (e.KeyCode == Keys.Space && GameTimer.Enabled && ammo > 0)
            {
                bullets.Add(new Bullet(player.X + player.Width / 2, player.Y));
                ammo--;
            }

            if (e.KeyCode == Keys.P && (GameTimer.Enabled || paused))
            {
                paused = !paused;
                GameTimer.Enabled = !paused;
                message = paused ? "PAUSED\n\nPress P to continue" : "";
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            using Font font = new Font("Segoe UI", 14, FontStyle.Bold);

            if (player != null)
            {
                foreach (GameObject zombie in zombies) zombie.Draw(g);
                foreach (Bullet bullet in bullets) bullet.Draw(g);
                if (ammoBox != null) ammoBox.Draw(g);
                if (heart != null) heart.Draw(g);
                player.Draw(g);

                g.DrawString("Kills: " + kills + "     Lives: " + lives + "     Ammo: " + ammo,
                    font, Brushes.White, 10, 10);
            }

            g.DrawString(message, font, Brushes.White, 270, 260);
        }
    }
}
