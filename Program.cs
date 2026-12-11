namespace OneLastBullet
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // let Windows scale the whole window, so the game looks the same on every screen
            Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
    }
}
