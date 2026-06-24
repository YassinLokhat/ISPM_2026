using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace SoundBank
{
    public class Categorie
    {
        public List<String> MusicPath { get; private set; }
        public List<String> MusicName { get; private set; }
        public String CatName { get; private set; }

        private static bool continuer = true;

        public Categorie(String catName)
        {
            this.CatName = catName;
            MusicPath = new List<String>(File.ReadAllLines("Categories/" + catName));
            MusicName = new List<String>();

            for (int i = 0; i < MusicPath.Count; i++)
            {
			    String path = MusicPath[i];
                MusicName.Add(Path.GetFileNameWithoutExtension(path));
                if (!File.Exists(path))
                {
                    if (continuer)
                    {
                        if (MessageBox.Show("\"" + path + "\"\nLe fichier est introuvable et va être supprimé de la Banque.\nVoulez-vous ignorer les autres fichiers manquants?", "Fichier manquant.", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
                            continuer = false;
                    }
                    this.Remove(Path.GetFileNameWithoutExtension(path));
                    i--;
                }
            }

            this.Sort();
        }

        public void Sort()
        {
            for (int i = 0; i < MusicName.Count; i++)
            {
                int iMax = i;
                for (int j = i + 1; j < MusicName.Count; j++)
                {
                    String sMax = MusicName[iMax];
                    String sJ = MusicName[j];
                    int Compar = sMax.CompareTo(sJ);
                    if (Compar < 0)
                        iMax = j;
                }

                String temp = MusicName[iMax];
                MusicName.RemoveAt(iMax);
                MusicName.Insert(0, temp);

                temp = MusicPath[iMax];
                MusicPath.RemoveAt(iMax);
                MusicPath.Insert(0, temp);
            }
        }

        public void Remove(String rmv)
        {
            int index = MusicName.IndexOf(rmv);

            if (index < 0)
                return;

            MusicName.RemoveAt(index);
            MusicPath.RemoveAt(index);

            String fileName = "Categories/" + CatName;
            File.Delete("Categories/" + CatName);
            File.CreateText(fileName).Close();

            TextWriter writer = File.AppendText(fileName);
            foreach (String music in MusicPath)
                writer.WriteLine(music);
            writer.Close();
        }
    }
}