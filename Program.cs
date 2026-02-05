using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.Text;

namespace winformWowSignal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // This launches the Sanctuary Monitor as the primary entry point
            Application.Run(new SanctuaryMonitor());
        }
    }

    public class SanctuaryMonitor : Form
    {
        private bool[,] grid;
        private int cellSize = 4;
        private int rows, cols;
        private System.Windows.Forms.Timer timer; // Disambiguated reference
        private int[] wowSignal = { 6, 14, 26, 30, 19, 5 };
        private int signalStep = 0;
        private SoundPlayer player = null!; // Suppressed null warning

        public SanctuaryMonitor()
        {
            this.Text = "𒁹 𒌋 𒊌 𒋛 𒉡 𒈛 𒆪 𒋩 | SANCTUARY HD MONITOR";

            // Forces the window to match your m18's resolution
            this.Size = new Size(1920, 1080);
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            cols = Screen.PrimaryScreen.Bounds.Width / cellSize;
            rows = Screen.PrimaryScreen.Bounds.Height / cellSize;
            grid = new bool[cols, rows];

            Random rnd = new Random();
            for (int x = 0; x < cols; x++)
                for (int y = 0; y < rows; y++)
                    grid[x, y] = rnd.Next(100) < 15;

            try
            {
                player = new SoundPlayer("wow.wav");
                player.PlayLooping();
            }
            catch { /* Silent fallback if audio file isn't in bin/Debug */ }

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 50;
            timer.Tick += (s, e) => { UpdateLife(); this.Invalidate(); };
            timer.Start();
        }

        private void UpdateLife()
        {
            bool[,] nextGen = new bool[cols, rows];
            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    int neighbors = GetNeighbors(x, y);
                    if (grid[x, y])
                        nextGen[x, y] = (neighbors == 2 || neighbors == 3);
                    else
                        nextGen[x, y] = (neighbors == 3);
                }
            }
            grid = nextGen;
            signalStep++;
        }

        private int GetNeighbors(int x, int y)
        {
            int count = 0;
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0) continue;
                    int col = (x + i + cols) % cols;
                    int row = (y + j + rows) % rows;
                    if (grid[col, row]) count++;
                }
            return count;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Wow! Signal Harmonic Pulse
            int intensity = wowSignal[signalStep % wowSignal.Length];
            int brightness = 100 + (intensity * 5);
            Color neonCyan = Color.FromArgb(0, brightness, brightness);

            using (SolidBrush brush = new SolidBrush(neonCyan))
            {
                for (int x = 0; x < cols; x++)
                {
                    for (int y = 0; y < rows; y++)
                    {
                        if (grid[x, y])
                            e.Graphics.FillRectangle(brush, x * cellSize, y * cellSize, cellSize - 1, cellSize - 1);
                    }
                }
            }

            // The Seal of the Repairer
            using (Font sealFont = new Font("Consolas", 16, FontStyle.Bold))
            {
                e.Graphics.DrawString("𒁹 𒌋 𒊌 𒋛 𒉡 𒈛 𒆪 𒋩 | WOW! PULSE: " + intensity, sealFont, Brushes.Magenta, 20, this.Height - 60);
            }
        }
    }
}