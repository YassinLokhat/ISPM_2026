using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace JPEG
{
    public class Random
    {
        int seed = Environment.TickCount % Environment.ProcessorCount;
        private SoundBank.Form1 parent;
        private System.Random rd;

        public Random(SoundBank.Form1 parent, int seed = -1)
        {
            this.parent = parent;

            if (seed != -1)
                this.seed = seed;
            else
                this.seed = (int)Math.Abs(this.seed % Screenshot().Height);

            rd = new System.Random(this.seed);
        }

        public int Next()
        {
            Bitmap screen = Screenshot();
            double screenshotFactor = 0.0;
            Point mousePos;
            mousePos =parent.MousePos;

            int step = (int)((double)mousePos.X / (double)mousePos.Y) + 2;

            for (int i = 0; i < screen.Width; i = (int)Math.Abs(i + step))
            {
                for (int j = 0; j < screen.Height; j = (int)Math.Abs(j + step))
                {
                    Color c = screen.GetPixel(i, j);
                    screenshotFactor += (Math.Sin(c.R + c.G) - Math.Cos(c.B + c.G));
                }
            }
            if (screenshotFactor < 0)
                screenshotFactor *= -1;
            screenshotFactor /= 100;

            int rdNext = rd.Next(1000);
            double exp = Math.Exp(Environment.ProcessorCount);
            double log = Math.Log(Environment.TickCount);
            int output = (int)((rdNext * (mousePos.X * exp)) / (mousePos.Y * log));
            if (output < 0)
                output = -1 * output;

            int SystemRandFactor = rd.Next();

            return output + (int)screenshotFactor + SystemRandFactor;
        }

        public int Next(int d, int f)
        {
            try
            {
                return Next() % (f - d) + d;
            }
            catch { }
            return 0;
        }

        public int Next(int f)
        {
            return Next(0, f);
        }

        private Bitmap Screenshot()
        {
            //Create a bitmap with the same dimensions like the screen
            Bitmap screen = new Bitmap(SystemInformation.VirtualScreen.Width,
                                                 SystemInformation.VirtualScreen.Height);

            //Create graphics object from bitmap
            Graphics g = Graphics.FromImage(screen);

            //Paint the screen on the bitmap
            g.CopyFromScreen(SystemInformation.VirtualScreen.X,
                                     SystemInformation.VirtualScreen.Y,
                                     0, 0, screen.Size);
            g.Dispose();

            //return bitmap object / screenshot
            return screen;
        }
    }
}
