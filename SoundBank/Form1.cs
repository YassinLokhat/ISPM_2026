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
using Timer = System.Windows.Forms.Timer;

namespace SoundBank
{
    public partial class Form1 : Form
    {
        public List<String> AllMusicPathList { get; set; }
        public Dictionary<String, Categorie> CategorieList { get; set; }
        public Lecteur_Media.LecteurMedia Lecteur { get; private set; }
        public Point MousePos { get; private set; }
        
        private Timer Timer;
        private JPEG.Random random;

        public Form1()
        {
            InitializeComponent();

            AllMusicPathList = new List<String>();
            CategorieList = new Dictionary<String, Categorie>();

            if (!Directory.Exists("Categories"))
                Directory.CreateDirectory("Categories");

            foreach (String cat in Directory.GetFiles("Categories"))
            {
                String cat2 = Path.GetFileName(cat);
                Categorie categorie = new Categorie(cat2);
                CategorieList[cat2] = categorie;
                AllMusicPathList.AddRange(categorie.MusicName);
        
                if (categorie.MusicName.Count == 0)
                {
                    MessageBox.Show("La catégorie \"" + categorie.CatName + "\" ne contient aucune musique. Cette catégorie va être supprimée", "Catégorie vide", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    File.Delete("Categories/" + categorie.CatName);

                    CategorieList.Remove(categorie.CatName);
                }
                else if (cat2.Substring(0, 1) != "~")
                    lCategories.Items.Add(cat2);
            }
            
            Lecteur = new Lecteur_Media.LecteurMedia(new List<String>());

            playToolStripMenuItem.Click += playToolStripMenuItem_Click;
            stopToolStripMenuItem.Click += stopToolStripMenuItem_Click;
            jumpToolStripMenuItem.Click += jumpToolStripMenuItem_Click;
            updateToolStripMenuItem.Click += updateToolStripMenuItem_Click;

            bPlay.Click += playToolStripMenuItem_Click;
            bStop.Click += stopToolStripMenuItem_Click;
            bJump.Click += jumpToolStripMenuItem_Click;
            bUpdate.Click += updateToolStripMenuItem_Click;
            
            randomModeToolStripMenuItem.Click += randomModeToolStripMenuItem_Click;
            loopModeToolStripMenuItem.Click += loopModeToolStripMenuItem_Click;

            rRandomMode.CheckedChanged += rRandomMode_CheckedChanged;

            tVolume.ValueChanged += tVolume_ValueChanged;
            pPlayingCursor.MouseClick += pPlayingCursor_MouseClick;
            
            lCategories.SelectedIndexChanged += lCategories_SelectedIndexChanged;
            lCategories.KeyUp += lCategories_KeyUp;
            lCategories.DoubleClick += lCategories_DoubleClick;
            lMusicName.DoubleClick += MusicList_DoubleClick;
            lMusicName.KeyUp += lMusicName_KeyUp;

            Timer = new Timer();
            Timer.Tick += Timer_Tick;
            Timer.Interval = 300;
            Timer.Start();

            random = new JPEG.Random(this);

            this.MouseMove += Form1_MouseMove;

            if (lCategories.Items.Count != 0)
                lCategories.SelectedIndex = 0;
        }

        void rRandomMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rRandomMode.Checked)
            {
                try
                {
                    if (Lecteur.playing)
                    {
                        for (int i = Lecteur.MusicVolume - 1; i >= 0; i -= 4)
                        {
                            Lecteur.setVolume(i);
                            System.Threading.Thread.Sleep(100);
                        }

                        Lecteur.stopMusic();
                    }
                    int rnd = (int)Math.Abs(random.Next(lMusicName.Items.Count)) % lMusicName.Items.Count;
                    rnd = (int)Math.Abs(random.Next(lMusicName.Items.Count)) % lMusicName.Items.Count;
                    //MessageBox.Show("" + rnd);
                    lMusicName.SelectedIndex = rnd;
                    String MusicPath = CategorieList[lCategories.SelectedItem.ToString()].MusicPath[lMusicName.SelectedIndex];
                    this.Text = "Background Music Bank 2.0 ~ " + lCategories.SelectedItem + "/" + lMusicName.SelectedItem;
                    Lecteur.playlist.Clear();
                    Lecteur.addToPlaylist(MusicPath);
                    Lecteur.setVolume(tVolume.Value);
                }
                catch { }
            }
        }

        void lCategories_DoubleClick(object sender, EventArgs e)
        {
            if (rRandomMode.Checked)
                rRandomMode_CheckedChanged(sender, e);

            lMusicName.Focus();
        }

        void loopModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rLoopMode.Checked = true;
        }

        void randomModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rRandomMode.Checked)
                rRandomMode_CheckedChanged(sender, e);

            rRandomMode.Checked = true;
        }

        void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            MousePos = new Point(e.X, e.Y);
        }

        void pPlayingCursor_MouseClick(object sender, MouseEventArgs e)
        {
            float value = (float)e.X / pPlayingCursor.Width;

            try
            {
                int playingPos = (int)(Lecteur.PositionCtrl.Duration * value);
                value *= 100;
                Lecteur.PositionCtrl.CurrentPosition = playingPos;
            }
            catch {}

            pPlayingCursor.Value = (int)Math.Round(value);
        }

        void lMusicName_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                MusicList_DoubleClick(sender, e);
            if (e.KeyCode != Keys.Delete)
                return;

            String cat = lCategories.SelectedItem.ToString();
            String muz = lMusicName.SelectedItem.ToString();

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer la musique \"" + muz + "\" ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != System.Windows.Forms.DialogResult.Yes)
                return;

            if (Lecteur.playing)
                Lecteur.stopMusic();

            CategorieList[cat].Remove(muz);
            CategorieList[cat] = new Categorie(cat);
            if (CategorieList[cat].MusicName.Count != 0)
            {
                AllMusicPathList.Remove(muz);

                lCategories.SelectedIndex = 0;
                lCategories.SelectedItem = cat;
            }
            else
            {
                lCategories_KeyUp(sender, e);
            }
        }

        void lCategories_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                lCategories_DoubleClick(sender, e);

            if (e.KeyCode != Keys.Delete)
                return;

            String cat = lCategories.SelectedItem.ToString();

            if (MessageBox.Show("Êtes-vous sûr de vouloir supprimer la catégorie \"" + cat + "\" ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != System.Windows.Forms.DialogResult.Yes)
                return;

            if (Lecteur.playing)
                Lecteur.stopMusic();

            File.Delete("Categories/" + cat);

            foreach (String music in CategorieList[cat].MusicName)
                AllMusicPathList.Remove(music);
            
            CategorieList.Remove(cat);
            lCategories.Items.Clear();
            foreach (var categorie in CategorieList)
                if (categorie.Key.Substring(0, 1) != "~")
                    lCategories.Items.Add(categorie.Key);
            if (lCategories.Items.Count > 0)
                lCategories.SelectedIndex = 0;
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                pPlayingCursor.Value = (int)((Lecteur.PositionCtrl.CurrentPosition / Lecteur.PositionCtrl.Duration) * 100);

                if (rRandomMode.Checked && Lecteur.PositionCtrl.CurrentPosition >= Lecteur.PositionCtrl.Duration - 1)
                    rRandomMode_CheckedChanged(sender, e);
            }
            catch { }
        }
        void MusicList_DoubleClick(object sender, EventArgs e)
        {
            if (lMusicName.SelectedIndex == -1)
                return;

            String MusicPath = CategorieList[lCategories.SelectedItem.ToString()].MusicPath[lMusicName.SelectedIndex];
            if (Lecteur.playing)
            {
                for (int i = Lecteur.MusicVolume - 1; i >= 0; i -= 4)
                {
                    Lecteur.setVolume(i);
                    System.Threading.Thread.Sleep(100);
                }

                Lecteur.stopMusic();
            }
            Lecteur.playlist.Clear();
            Lecteur.addToPlaylist(MusicPath);
            Lecteur.setVolume(tVolume.Value);

            this.Text = "Background Music Bank 2.0 ~ " + lCategories.SelectedItem + "/" + lMusicName.SelectedItem;
        }   

        void lCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            lMusicName.Items.Clear();
            Categorie categorie = CategorieList[lCategories.SelectedItem.ToString()];
            lMusicName.Items.AddRange(categorie.MusicName.ToArray());
        }

        void tVolume_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                Lecteur.setVolume(tVolume.Value);
            }
            catch { }
        }

        void jumpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Lecteur.playing)
                Lecteur.jumpForward(10);
        }

        void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new UpdateBankForm(this).Show();
        }

        void stopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = Lecteur.MusicVolume - 1; i >= 0; i-=4)
            {
                Lecteur.setVolume(i);
                System.Threading.Thread.Sleep(100);
            }
            Lecteur.stopMusic();
        }

        void playToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Lecteur.playing)
                    Lecteur.playMusic();
                else
                    Lecteur.pauseMusic();
                Lecteur.setVolume(tVolume.Value);
            }
            catch (Exception) { }
        }
    }
}