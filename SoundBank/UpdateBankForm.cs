using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.IO;

namespace SoundBank
{
    public partial class UpdateBankForm : Form
    {
        public Form1 Parent { get; set; }
        private List<String> MusicPathList;
        private List<String> MusicNameList;
        private int current = 0;
        private Lecteur_Media.LecteurMedia lecteur;
        private System.Windows.Forms.Timer timer;

        public UpdateBankForm(Form1 Parent)
        {
            InitializeComponent();

            this.Parent = Parent;

            //String MyMusicDir = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            //String MyMusicDir = Directory.GetCurrentDirectory();
            MusicPathList = new List<String>();
            List<string> temp = new List<String>(Directory.GetFiles("./", "*.mp3", SearchOption.AllDirectories));
            MusicNameList = new List<String>();

            for (int i = 0; i < temp.Count; i++)
            {
                String musicPath = temp[i].Replace("\\", "/");
                /*if (!musicPath.StartsWith("/"))
                    musicPath = "/" + musicPath;*/
                String musicName = Path.GetFileNameWithoutExtension(temp[i]);
                if (!Parent.AllMusicPathList.Contains(musicName) && !MusicNameList.Contains(musicName))
                {
                    MusicNameList.Add(musicName);
                    MusicPathList.Add(musicPath);
                }
            }

            if (MusicPathList.Count == 0)
                return;

            lecteur = new Lecteur_Media.LecteurMedia(MusicPathList);

            foreach (String cat in Directory.GetFiles("Categories/"))
            {
                String catName = Path.GetFileNameWithoutExtension(cat);

                if (catName.Substring(0, 1) != "~")
                    cCategories.Items.Add(catName);
            }

            this.Text = "Mise à Jour de la Banque ~ " + MusicNameList.Count + " musiques non-répertoriés";

            tMusicName.Text = MusicNameList[current];
            tMusicPath.Text = MusicPathList[current];
            cCategories.Text = "";
            lecteur.setVolume(tVolume.Value);
            lecteur.playMusic();

            playToolStripMenuItem.Click += playToolStripMenuItem_Click;
            nextToolStripMenuItem.Click += nextToolStripMenuItem_Click;
            jumpToolStripMenuItem.Click += jumpToolStripMenuItem_Click;
            resetToolStripMenuItem.Click += resetToolStripMenuItem_Click;
            cCategories.KeyUp += cCategories_KeyUp;

            tVolume.ValueChanged += tVolume_ValueChanged;
            pPiste.MouseClick += pPlayingCursor_MouseClick;
            timer = new System.Windows.Forms.Timer();
            timer.Tick += Timer_Tick;
            timer.Interval = 300;
            timer.Start();

            this.FormClosed += UpdateBankForm_FormClosed;
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                pPiste.Value = (int)((lecteur.PositionCtrl.CurrentPosition / lecteur.PositionCtrl.Duration) * 100);
            }
            catch { }
        }

        void pPlayingCursor_MouseClick(object sender, MouseEventArgs e)
        {
            float value = (float)e.X / pPiste.Width;

            try
            {
                int playingPos = (int)(lecteur.PositionCtrl.Duration * value);
                value *= 100;
                lecteur.PositionCtrl.CurrentPosition = playingPos;
            }
            catch { }

            pPiste.Value = (int)Math.Round(value);
        }

        void tVolume_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                lecteur.setVolume(tVolume.Value);
            }
            catch { }
        }

        void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lecteur.jumpTo(0);
        }

        void cCategories_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                nextToolStripMenuItem_Click(this, (EventArgs)e);
        }

        void UpdateBankForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Parent.lCategories.Items.Clear();
            foreach (var cat in Parent.CategorieList)
            {
                if (cat.Key[0] != '~')
                    Parent.lCategories.Items.Add(cat.Key);
            }

            if (Parent.lCategories.Items.Count != 0)
                Parent.lCategories.SelectedIndex = 0;

            lecteur.stopMusic();
        }

        void jumpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lecteur.jumpForward(10);
        }

        void nextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String fileName = "Categories/" + (cCategories.Text == "" ? "~Excluded" : cCategories.Text);
            if (!File.Exists(fileName))
                File.CreateText(fileName).Close();

            Parent.AllMusicPathList.Add(tMusicName.Text);
            
            TextWriter writer = File.AppendText(fileName);
            writer.WriteLine(MusicPathList[current]);
            writer.Close();

            if (!cCategories.Items.Contains(Path.GetFileName(fileName)) && Path.GetFileName(fileName) != "~Excluded")
                cCategories.Items.Add(Path.GetFileName(fileName));
            Parent.CategorieList[Path.GetFileName(fileName)] = new Categorie(Path.GetFileName(fileName));

            current++;
            if (current == MusicNameList.Count)
            {
                this.Close();
                return;
            }
            tMusicName.Text = MusicNameList[current];
            tMusicPath.Text = MusicPathList[current];
            cCategories.Text = "";
            lecteur.nextMusic();
            this.Text = "Mise à Jour de la Banque ~ " + (MusicNameList.Count - current) + " musiques non-répertoriés";
        }

        void playToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lecteur.playing)
                lecteur.pauseMusic();
            else
                lecteur.playMusic();
        }
    }
}