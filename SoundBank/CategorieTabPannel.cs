using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SoundBank
{
    public class CategorieTabPannel
    {
        public Form1 Container { get; set; }
        public TabPage TabPage { get; private set; }
        public ListBox MusicList { get; private set; }


        public CategorieTabPannel(Form1 Container, String CatName)
        {
            this.Container = Container;

            MusicList = new ListBox();

            MusicList.Dock = System.Windows.Forms.DockStyle.Fill;
            MusicList.FormattingEnabled = true;
            MusicList.Location = new System.Drawing.Point(3, 3);
            MusicList.Name = CatName + "MusicList";
            MusicList.Size = new System.Drawing.Size(851, 278);
            //MusicList.TabIndex = Container.tabControl.Controls.Count;
            MusicList.DoubleClick += MusicList_DoubleClick;
            MusicList.KeyUp += MusicList_KeyUp;

            TabPage = new TabPage();
            TabPage.Controls.Add(MusicList);
            TabPage.Location = new System.Drawing.Point(4, 22);
            TabPage.Name = CatName + "TabPage";
            TabPage.Padding = new System.Windows.Forms.Padding(3);
            TabPage.Size = new System.Drawing.Size(857, 284);
            //MusicList.TabIndex = Container.tabControl.Controls.Count;
            TabPage.Text = CatName;
            TabPage.UseVisualStyleBackColor = true;

            //Container.tabControl.Controls.Add(TabPage);

            /*foreach (String path in Container.CategoriesDico[CatName])
                MusicList.Items.Add(Path.GetFileNameWithoutExtension(path));*/
        }

        void MusicList_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                MusicList_DoubleClick(this, (EventArgs)e);
        }

        void MusicList_DoubleClick(object sender, EventArgs e)
        {
            if (MusicList.SelectedIndex == -1)
                return;
            /*
            String MusicPath = Container.CategoriesDico[TabPage.Text][MusicList.SelectedIndex];
            if (Container.Lecteur.playing)
            {
                for (int i = Container.Lecteur.MusicVolume - 1; i >= 0; i -= 4)
                {
                    Container.Lecteur.setVolume(i);
                    System.Threading.Thread.Sleep(100);
                }

                Container.Lecteur.stopMusic();
                Container.Lecteur.setVolume(Container.tVolume.Value);
            }
            Container.Lecteur.playlist.Clear();
            Container.Lecteur.addToPlaylist(MusicPath);*/
        }   
    }
}