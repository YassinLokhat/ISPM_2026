using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace JPEG
{
    public partial class MainForm : Form
    {
        Image screenMap = null;
        Rectangle mapRect;
        Point mapPos;
        public Point mousePos;
        float mapZoom = 1.0f;
        String mapPath;
        public List<Personnage> lPersos {get; set;}
        Personnage persoInMoove = null, focusedPerso = null;
        OpenFileDialog o = new OpenFileDialog();
        SaveFileDialog s = new SaveFileDialog();
        int moovSpeed = 1;
        Point mouse = new Point();
        Random rd;
        bool SpaceIsDown = false;

        public MainForm(String loadPath)
        {
            InitializeComponent();
            rd = new Random(this); 
            lPersos = new List<Personnage>();
            s.Filter = "Partie|*.JPEG_EXE_sav";
            s.InitialDirectory = "F:\\Documents and Settings\\Documents\\Jeux\\JPEG.EXE\\Save";
            s.Title = "Sauvegarder";

            this.Focus();

            this.Paint += backgroundPanel_Paint;
            this.MouseWheel += backgroundPanel_MouseWheel;
            this.MouseDown += Form1_MouseDown;
            this.MouseUp += Form1_MouseUp;
            this.MouseMove += MainForm_MouseMove;
            this.KeyDown += MainForm_KeyDown;
            this.KeyUp += MainForm_KeyUp;
            this.FormClosing += MainForm_FormClosing;
            bDegatPhysique.Click += dégatsPhysiqueToolStripMenuItem_Click;
            bDegatMental.Click += dégatsMentauxToolStripMenuItem_Click;
            bSoin.Click += soinToolStripMenuItem_Click;
            tMapX.DoubleClick += tMap_DoubleClick;
            tMapY.DoubleClick += tMap_DoubleClick;
            tZoom.DoubleClick += tMap_DoubleClick;

            if (loadPath != "")
            {
                if (Path.GetExtension(loadPath) == ".JPEG_EXE_sav")
                    loadGame(loadPath);
                else if (".jpg.jpeg.bmp.png".Contains(Path.GetExtension(loadPath)))
                    loadMap(loadPath);
            }
            else if (File.Exists(@"F:\Documents and Settings\Documents\Jeux\JPEG.EXE\Save\autosave.JPEG_EXE_sav"))
                loadGame(@"F:\Documents and Settings\Documents\Jeux\JPEG.EXE\Save\autosave.JPEG_EXE_sav");
        }

        void MainForm_MouseMove(object sender, MouseEventArgs e)
        {
            mousePos = e.Location;
        }

        public static int degatsPhysique(int SA, int WA, int EC, int WC)
        {
            float fSA = (float)SA, fWA = (float)WA, fEC = (float)EC, fWC = (float)WC;

            float res = 3 * fSA * ((fSA + fWA) / (fWC + 0.08f * fEC));
            res++;

            return (int)res;
        }

        public static int degatsMental(int CA, int WA, int CC, int WC)
        {
            float fCA = (float)CA, fWA = (float)WA, fCC = (float)CC, fWC = (float)WC;

            float res = 3 * fCA * ((fCA + fWA) / (fWC + fCC));
            res /= 2;
            res++;

            return (int) res;
        }

        private void MainForm_FormClosing(object sender, EventArgs e)
        {
            saveGame(@"F:\Documents and Settings\Documents\Jeux\JPEG.EXE\Save\autosave.JPEG_EXE_sav");
        }

        private void tMap_DoubleClick(object sender, EventArgs e)
        {
            Label Sender = (Label)sender;
         float Value = 0;

         if (Sender == tZoom)
         {
            float z = 0f;

            if (Value >= 0)
               mapZoom = Value;
         }
         else
         {
            if (Sender == tMapX)
               moovMap(new Point((int)Value, mapPos.Y));
            else if (Sender == tMapY)
               moovMap(new Point(mapPos.X, (int)Value));
         }

            this.Refresh();
        }

        public void moovMap (Point newLoc)
        {
            foreach (Personnage p in lPersos)
            {
                Point pt = new Point(p.rect.Location.X - (mapPos.X - newLoc.X), p.rect.Location.Y - (mapPos.Y - newLoc.Y));
                p.rect.Location = pt;
                pt.Y += 75;
                if (p.lName != null)
                    p.lName.Location = pt;
            }

            mapPos = newLoc;
        }

        private void MainForm_KeyUp(object sender, KeyEventArgs e)
        {
            SpaceIsDown = false;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.NumPad0: mapPos.Y = mapPos.X = 0; break;
                case Keys.NumPad1: mapPos.Y += moovSpeed; mapPos.X -= moovSpeed; break;
                case Keys.NumPad2: mapPos.Y += moovSpeed; break;
                case Keys.NumPad3: mapPos.Y += moovSpeed; mapPos.X += moovSpeed; break;
                case Keys.NumPad4: mapPos.X -= moovSpeed; break;
                case Keys.NumPad5: mapZoom = 1.0f; break;
                case Keys.NumPad6: mapPos.X += moovSpeed; break;
                case Keys.NumPad7: mapPos.X -= moovSpeed; mapPos.Y -= moovSpeed; break;
                case Keys.NumPad8: mapPos.Y -= moovSpeed; break;
                case Keys.NumPad9: mapPos.Y -= moovSpeed; mapPos.X += moovSpeed; break;
                case Keys.Add: moovSpeed++; break;
                case Keys.Subtract: moovSpeed--; if (moovSpeed < 1) moovSpeed = 1; break;
                case Keys.Delete: if (focusedPerso != null) { if (focusedPerso.lName != null) this.Controls.Remove(focusedPerso.lName); lPersos.Remove(focusedPerso); focusedPerso = null; } break;
                case Keys.Space: SpaceIsDown = true; break;
            }
            this.Refresh();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            Point temp = new Point();

            focusedPerso = null;
            foreach (Personnage p in lPersos)
                if (p.rect.Contains(e.Location))
                {
                    focusedPerso = p;
                    break;
                }

            if (persoInMoove == null)
            {
                temp.X = mapPos.X - (mouse.X - e.X);
                temp.Y = mapPos.Y - (mouse.Y - e.Y);
                mapPos = temp;
                
                if (!SpaceIsDown)
                    foreach (Personnage p in lPersos)
                    {
                        Point pt = new Point(p.rect.Location.X - (mouse.X - e.X), p.rect.Location.Y - (mouse.Y - e.Y));
                        p.rect.Location = pt;
                        pt.Y += 75;
                        if (p.lName != null)
                            p.lName.Location = pt;
                    }
            }
            else
            {
                temp.X = persoInMoove.rect.X - (mouse.X - e.X);
                temp.Y = persoInMoove.rect.Y - (mouse.Y - e.Y);
                persoInMoove.rect.Location = temp;
                temp.Y += 75;
                if (persoInMoove.lName != null)
                    persoInMoove.lName.Location = temp;
            }

            this.Cursor = System.Windows.Forms.Cursors.Arrow;

            this.Refresh();
        }
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            persoInMoove = null;

            foreach (Personnage p in lPersos)
                if (p.rect.Contains(e.Location))
                {
                    persoInMoove = p;

                    lPersos.Remove(persoInMoove);
                    lPersos.Add(persoInMoove);
                    break;
                }

            this.Cursor = System.Windows.Forms.Cursors.NoMove2D;

            mouse.X = e.X;
            mouse.Y = e.Y;
        }

        private void backgroundPanel_MouseWheel(object sender, MouseEventArgs e)
        {
            Point centre = new Point(this.Width / 2, this.Height / 2), mapCurrentPos = mapPos;
            float Delta = (float)e.Delta/5000, Z = 1f + Delta;
            mapZoom += Delta;
            /*
            mapPos.X -= centre.X;
            mapPos.Y -= centre.Y;

            mapPos.X = (int)((float)mapPos.X * Z);
            mapPos.Y = (int)((float)mapPos.Y * Z);

            mapPos.X += centre.X;
            mapPos.Y += centre.Y;
            */
            int xM = mapPos.X, yM = mapPos.Y, xC0 = e.X, yC0 = e.Y, xC1, yC1;

            xC1 = (int)Math.Round((float)(xC0 - xM) * Z) + xM;
            yC1 = (int)Math.Round((float)(yC0 - yM) * Z) + yM;

            mapPos.X = xM + xC0 - xC1;
            mapPos.Y = yM + yC0 - yC1;
            
            if (mapZoom < 0)
                mapZoom = 0;

            this.Refresh();
        }

        private void backgroundPanel_Paint(object sender, PaintEventArgs e)
        {
            if (screenMap != null)
            {
                Size mapSize = new System.Drawing.Size((int)(mapZoom * screenMap.Width), (int)(mapZoom * screenMap.Height));
                mapRect = new Rectangle(mapPos, mapSize);

                tZoom.Text = "" + mapZoom;
                tMapX.Text = "" + mapRect.X;
                tMapY.Text = "" + mapRect.Y;
                tMapW.Text = "" + mapRect.Width;
                tMapH.Text = "" + mapRect.Height;

                e.Graphics.DrawImage(screenMap, mapRect);

                foreach (Personnage p in lPersos)
                {
                    e.Graphics.DrawImage(p.avatar, p.rect);
                }
            }
        }

        private void fermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void personnageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            o.Filter = "Image|*.jpeg;*.jpg;*.png;*.bmp;*.gif|Tout les fichiers|*";
            //o.InitialDirectory = "F:\\Documents and Settings\\Documents\\Jeux\\JPEG.EXE\\";
            o.InitialDirectory = "";
            o.Title = "Charger";

            String loadPath = "";

            if (o.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                loadPath = o.FileName;

            if (loadPath == "")
                return;

            Personnage p = new Personnage(loadPath, new Point(0, 0), this, "Nouveau perso");
            lPersos.Add(p);
            this.Refresh();
        }

        private void mapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            o.InitialDirectory = "F:\\Documents and Settings\\Documents\\Jeux\\JPEG.EXE\\Maps";
            o.Filter = "Images|*.jpg;*.bmp;*.png";
            o.Title = "Nouvelle Map";

            if (o.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                loadMap(o.FileName);
            }
        }

        public void loadMap(String loadPath)
        {
            mapPath = loadPath;
            screenMap = Image.FromFile(mapPath);
            this.Refresh();
        }

        private void nouvelleMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String savePath = "";

            if (s.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                savePath = s.FileName;

            if (savePath != "")
                saveGame(savePath);
        }

        public void saveGame(String savePath)
        {
            String saveFile = "";
            saveFile += mapPath + "\n";
            saveFile += mapZoom + "\n";
            saveFile += mapPos.X + "\n";
            saveFile += mapPos.Y + "\n";

            foreach (Personnage p in lPersos)
            {
                saveFile += p.imagePath + "\n";
                saveFile += p.rect.X + "\n";
                saveFile += p.rect.Y + "\n";
                if (p.lName != null)
                    saveFile += p.lName.Text + "\n";
                else
                    saveFile += "\n";
            }

            TextWriter w = new StreamWriter(savePath);
            w.Write(saveFile);
            w.Close();
        }

        private void personnagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            o.Filter = "Partie|*.JPEG_EXE_sav";
            //o.InitialDirectory = "F:\\Documents and Settings\\Documents\\Jeux\\JPEG.EXE\\Save";
            o.InitialDirectory = "";
            o.Title = "Charger";

            String loadPath = "";

            if (o.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                loadPath = o.FileName;

            if (loadPath == "")
                return;

            loadGame(loadPath);
        }

        public void loadGame(String loadPath)
        {
            foreach (Personnage p in lPersos)
                p.Dispose();

            lPersos.Clear();
            if (screenMap != null)
                screenMap.Dispose();
            screenMap = null;
            this.Refresh();

            TextReader r = new StreamReader(loadPath);
            try
            {
                String saveFile = r.ReadToEnd();

                String[] line = saveFile.Split("\n".ToCharArray());

                mapPath = line[0];
                screenMap = Image.FromFile(mapPath);
                mapZoom = float.Parse(line[1]);
                int x = int.Parse(line[2]);
                int y = int.Parse(line[3]);

                mapPos = new Point(x, y);

                for (int i = 4; i < line.Length; i += 4)
                {
                    if (line[i] == "")
                        continue;

                    x = int.Parse(line[i + 1]);
                    y = int.Parse(line[i + 2]);
                    Point pt = new Point(x, y);
                    Personnage p = new Personnage(line[i], pt, this, line[i + 3]);

                    pt.Y += 75;
                    if (p.lName != null)
                        p.lName.Location = pt;
                    lPersos.Add(p);
                }
                r.Close();
            }
            catch
            {
                r.Close();
            }

            this.Refresh();
        }

        private void dégatsPhysiqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Calcul("physique").Show();
        }

        private void dégatsMentauxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Calcul("mental").Show();
        }

        private void soinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new Calcul("soin").Show();
        }

        private void unDé6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("" + rd.Next(1, 7));
        }

        private void unDé18ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("" + rd.Next(1, 17));
        }

        private void lancéDeDéToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("" + rd.Next(3, 18));
        }
    }
}
