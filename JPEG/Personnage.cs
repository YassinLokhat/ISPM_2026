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
    public class Personnage : IDisposable
    {
        public Label lName = null;
        public Image avatar = null;
        public String imagePath = "";
        public Rectangle rect;
        protected MainForm parent = null;

        public Personnage(String path, Point pos, MainForm parent, String text = "")
        {
            this.parent = parent;
            imagePath = path;

            avatar = Image.FromFile(path);
            Size s = new Size((int)((75.0 / avatar.Height) * avatar.Width), 75);
            rect = new Rectangle(pos, s);

            if (text != "")
            {
                lName = new Label();
                lName.Text = text;
                lName.Font = new System.Drawing.Font("Commodore 64", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
                lName.AutoSize = true;
                lName.Location = new Point(0, 125);

                parent.Controls.Add(lName);
                parent.Refresh();
            }
        }

        new public void Dispose()
        {
            if (lName != null)
            {
                parent.Controls.Remove(lName);
                lName.Dispose();
            }
            avatar.Dispose();
        }
    }
}
