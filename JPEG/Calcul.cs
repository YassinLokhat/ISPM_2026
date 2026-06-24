using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JPEG
{
    public partial class Calcul : Form
    {
        String type;

        public Calcul(String type)
        {
            InitializeComponent();

            this.type = type;

            if (type == "soin")
            {
                this.Text = "Calcul de soin";
                lSA.Text = "Concentration :";
            }
            else if (type == "mental")
            {
                this.Text = "Calcul de dégats mentaux";
                lSA.Text = "Concentration :";
                lSC.Text = "Concentration :";
            }

            tSA.KeyUp += text_TextChanged;
            tSC.KeyUp += text_TextChanged;
            tWA.KeyUp += text_TextChanged;
            tWC.KeyUp += text_TextChanged;
            bOK.Click += bOK_Click;
            this.KeyUp += Calcul_KeyUp;
        }

        private void Calcul_KeyUp(Object sender, KeyEventArgs arg)
        {
            if (arg.KeyCode == Keys.Escape)
                this.Close();
        }

        private void bOK_Click(Object sender, EventArgs e)
        {
            int CA, VA, CC, VC;
            
            CA = int.Parse(tSA.Text);
            VA = int.Parse(tWA.Text);
            CC = int.Parse(tSC.Text);
            VC = int.Parse(tWC.Text);

            if (type == "physique")
                MessageBox.Show("Dégats : " + MainForm.degatsPhysique(CA, VA, CC, VC), "Dégats physique");
            else if (type == "mental")
                MessageBox.Show("Dégats : " + MainForm.degatsMental(CA, VA, CC, VC), "Dégats mentaux");
            else if (type == "soin")
                MessageBox.Show("Soins : " + MainForm.degatsPhysique(CA, VA, CC, VC), "Soins");

            this.Close();
        }

        private void text_TextChanged(Object sender, KeyEventArgs e)
        {
            int val = 0;
            TextBox Sender = (TextBox)sender;

            if (!int.TryParse(Sender.Text, out val))
            {
                Sender.Text = "1";
                return;
            }

            if (e.KeyCode == Keys.Enter)
                bOK_Click(sender, (EventArgs)e);
        }

        public static void CalculerPosistions(ref Personnage pers, Point mapPos, float Z)
        {
            int xM = mapPos.X, yM = mapPos.Y, xC0 = pers.rect.X, yC0 = pers.rect.Y, xC1, yC1;

            xC1 = (int)Math.Round((float)(xC0 - xM) * Z) + xM;
            yC1 = (int)Math.Round((float)(yC0 - yM) * Z) + yM;

            pers.rect.Location = new Point(xC1, yC1);
            pers.lName.Location = new Point(xC1, yC1 + 75);
        }
    }
}
