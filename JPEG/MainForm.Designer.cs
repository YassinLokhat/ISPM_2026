namespace JPEG
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         components = new System.ComponentModel.Container();
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
         menuStrip1 = new MenuStrip();
         fichierToolStripMenuItem = new ToolStripMenuItem();
         ouvrirToolStripMenuItem = new ToolStripMenuItem();
         personnageToolStripMenuItem = new ToolStripMenuItem();
         mapToolStripMenuItem = new ToolStripMenuItem();
         nouvelleMapToolStripMenuItem = new ToolStripMenuItem();
         personnagesToolStripMenuItem = new ToolStripMenuItem();
         fermerToolStripMenuItem = new ToolStripMenuItem();
         calculToolStripMenuItem = new ToolStripMenuItem();
         dégatsPhysiqueToolStripMenuItem = new ToolStripMenuItem();
         dégatsMentauxToolStripMenuItem = new ToolStripMenuItem();
         soinToolStripMenuItem = new ToolStripMenuItem();
         outilsToolStripMenuItem = new ToolStripMenuItem();
         désToolStripMenuItem = new ToolStripMenuItem();
         unDé6ToolStripMenuItem = new ToolStripMenuItem();
         unDé18ToolStripMenuItem = new ToolStripMenuItem();
         lancéDeDéToolStripMenuItem = new ToolStripMenuItem();
         label1 = new Label();
         panel1 = new Panel();
         bPerso = new Button();
         bSoin = new Button();
         bDegatMental = new Button();
         bDegatPhysique = new Button();
         tMapH = new Label();
         tMapW = new Label();
         tMapY = new Label();
         tMapX = new Label();
         tZoom = new Label();
         label6 = new Label();
         label5 = new Label();
         label4 = new Label();
         label3 = new Label();
         label2 = new Label();
         contextMenuStrip1 = new ContextMenuStrip(components);
         attaquerToolStripMenuItem = new ToolStripMenuItem();
         physiqueToolStripMenuItem = new ToolStripMenuItem();
         mentalToolStripMenuItem = new ToolStripMenuItem();
         soinsToolStripMenuItem = new ToolStripMenuItem();
         menuStrip1.SuspendLayout();
         panel1.SuspendLayout();
         contextMenuStrip1.SuspendLayout();
         SuspendLayout();
         // 
         // menuStrip1
         // 
         menuStrip1.Items.AddRange(new ToolStripItem[] { fichierToolStripMenuItem, calculToolStripMenuItem, outilsToolStripMenuItem, lancéDeDéToolStripMenuItem });
         menuStrip1.Location = new Point(0, 0);
         menuStrip1.Name = "menuStrip1";
         menuStrip1.Padding = new Padding(7, 2, 0, 2);
         menuStrip1.RenderMode = ToolStripRenderMode.System;
         menuStrip1.Size = new Size(1060, 24);
         menuStrip1.TabIndex = 0;
         menuStrip1.Text = "JPEG.EXE";
         // 
         // fichierToolStripMenuItem
         // 
         fichierToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ouvrirToolStripMenuItem, nouvelleMapToolStripMenuItem, personnagesToolStripMenuItem, fermerToolStripMenuItem });
         fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
         fichierToolStripMenuItem.Size = new Size(54, 20);
         fichierToolStripMenuItem.Text = "Fichier";
         // 
         // ouvrirToolStripMenuItem
         // 
         ouvrirToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { personnageToolStripMenuItem, mapToolStripMenuItem });
         ouvrirToolStripMenuItem.Name = "ouvrirToolStripMenuItem";
         ouvrirToolStripMenuItem.Size = new Size(179, 22);
         ouvrirToolStripMenuItem.Text = "Ouvrir";
         // 
         // personnageToolStripMenuItem
         // 
         personnageToolStripMenuItem.Name = "personnageToolStripMenuItem";
         personnageToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
         personnageToolStripMenuItem.Size = new Size(146, 22);
         personnageToolStripMenuItem.Text = "Objet";
         personnageToolStripMenuItem.Click += personnageToolStripMenuItem_Click;
         // 
         // mapToolStripMenuItem
         // 
         mapToolStripMenuItem.Name = "mapToolStripMenuItem";
         mapToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.M;
         mapToolStripMenuItem.Size = new Size(146, 22);
         mapToolStripMenuItem.Text = "Map";
         mapToolStripMenuItem.Click += mapToolStripMenuItem_Click;
         // 
         // nouvelleMapToolStripMenuItem
         // 
         nouvelleMapToolStripMenuItem.Name = "nouvelleMapToolStripMenuItem";
         nouvelleMapToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
         nouvelleMapToolStripMenuItem.Size = new Size(179, 22);
         nouvelleMapToolStripMenuItem.Text = "Sauvegarder";
         nouvelleMapToolStripMenuItem.Click += nouvelleMapToolStripMenuItem_Click;
         // 
         // personnagesToolStripMenuItem
         // 
         personnagesToolStripMenuItem.Name = "personnagesToolStripMenuItem";
         personnagesToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
         personnagesToolStripMenuItem.Size = new Size(179, 22);
         personnagesToolStripMenuItem.Text = "Charger";
         personnagesToolStripMenuItem.Click += personnagesToolStripMenuItem_Click;
         // 
         // fermerToolStripMenuItem
         // 
         fermerToolStripMenuItem.Name = "fermerToolStripMenuItem";
         fermerToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.W;
         fermerToolStripMenuItem.Size = new Size(179, 22);
         fermerToolStripMenuItem.Text = "Fermer";
         fermerToolStripMenuItem.Click += fermerToolStripMenuItem_Click;
         // 
         // calculToolStripMenuItem
         // 
         calculToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { dégatsPhysiqueToolStripMenuItem, dégatsMentauxToolStripMenuItem, soinToolStripMenuItem });
         calculToolStripMenuItem.Name = "calculToolStripMenuItem";
         calculToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
         calculToolStripMenuItem.Size = new Size(52, 20);
         calculToolStripMenuItem.Text = "Calcul";
         // 
         // dégatsPhysiqueToolStripMenuItem
         // 
         dégatsPhysiqueToolStripMenuItem.Name = "dégatsPhysiqueToolStripMenuItem";
         dégatsPhysiqueToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;
         dégatsPhysiqueToolStripMenuItem.Size = new Size(236, 22);
         dégatsPhysiqueToolStripMenuItem.Text = "Dégats Physique";
         dégatsPhysiqueToolStripMenuItem.Click += dégatsPhysiqueToolStripMenuItem_Click;
         // 
         // dégatsMentauxToolStripMenuItem
         // 
         dégatsMentauxToolStripMenuItem.Name = "dégatsMentauxToolStripMenuItem";
         dégatsMentauxToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.M;
         dégatsMentauxToolStripMenuItem.Size = new Size(236, 22);
         dégatsMentauxToolStripMenuItem.Text = "Dégats Mentaux";
         dégatsMentauxToolStripMenuItem.Click += dégatsMentauxToolStripMenuItem_Click;
         // 
         // soinToolStripMenuItem
         // 
         soinToolStripMenuItem.Name = "soinToolStripMenuItem";
         soinToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
         soinToolStripMenuItem.Size = new Size(236, 22);
         soinToolStripMenuItem.Text = "Soin";
         soinToolStripMenuItem.Click += soinToolStripMenuItem_Click;
         // 
         // outilsToolStripMenuItem
         // 
         outilsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { désToolStripMenuItem });
         outilsToolStripMenuItem.Name = "outilsToolStripMenuItem";
         outilsToolStripMenuItem.Size = new Size(50, 20);
         outilsToolStripMenuItem.Text = "Outils";
         // 
         // désToolStripMenuItem
         // 
         désToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { unDé6ToolStripMenuItem, unDé18ToolStripMenuItem });
         désToolStripMenuItem.Name = "désToolStripMenuItem";
         désToolStripMenuItem.Size = new Size(93, 22);
         désToolStripMenuItem.Text = "Dés";
         // 
         // unDé6ToolStripMenuItem
         // 
         unDé6ToolStripMenuItem.Name = "unDé6ToolStripMenuItem";
         unDé6ToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
         unDé6ToolStripMenuItem.Size = new Size(193, 22);
         unDé6ToolStripMenuItem.Text = "Un dé 6";
         unDé6ToolStripMenuItem.Click += unDé6ToolStripMenuItem_Click;
         // 
         // unDé18ToolStripMenuItem
         // 
         unDé18ToolStripMenuItem.Name = "unDé18ToolStripMenuItem";
         unDé18ToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.R;
         unDé18ToolStripMenuItem.Size = new Size(193, 22);
         unDé18ToolStripMenuItem.Text = "Un dé 16";
         unDé18ToolStripMenuItem.Click += unDé18ToolStripMenuItem_Click;
         // 
         // lancéDeDéToolStripMenuItem
         // 
         lancéDeDéToolStripMenuItem.Name = "lancéDeDéToolStripMenuItem";
         lancéDeDéToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D;
         lancéDeDéToolStripMenuItem.Size = new Size(82, 20);
         lancéDeDéToolStripMenuItem.Text = "Lancé de dé";
         lancéDeDéToolStripMenuItem.Click += lancéDeDéToolStripMenuItem_Click;
         // 
         // label1
         // 
         label1.AutoSize = true;
         label1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 2);
         label1.Location = new Point(1108, 10);
         label1.Margin = new Padding(4, 0, 4, 0);
         label1.Name = "label1";
         label1.Size = new Size(103, 15);
         label1.TabIndex = 3;
         label1.Text = "JPEG.EXE";
         // 
         // panel1
         // 
         panel1.BorderStyle = BorderStyle.FixedSingle;
         panel1.Controls.Add(bPerso);
         panel1.Controls.Add(bSoin);
         panel1.Controls.Add(bDegatMental);
         panel1.Controls.Add(bDegatPhysique);
         panel1.Controls.Add(tMapH);
         panel1.Controls.Add(tMapW);
         panel1.Controls.Add(tMapY);
         panel1.Controls.Add(tMapX);
         panel1.Controls.Add(tZoom);
         panel1.Controls.Add(label6);
         panel1.Controls.Add(label5);
         panel1.Controls.Add(label4);
         panel1.Controls.Add(label3);
         panel1.Controls.Add(label2);
         panel1.Dock = DockStyle.Right;
         panel1.Location = new Point(934, 24);
         panel1.Margin = new Padding(4, 3, 4, 3);
         panel1.Name = "panel1";
         panel1.Size = new Size(126, 651);
         panel1.TabIndex = 4;
         // 
         // bPerso
         // 
         bPerso.FlatStyle = FlatStyle.Flat;
         bPerso.Location = new Point(7, 294);
         bPerso.Margin = new Padding(4, 3, 4, 3);
         bPerso.Name = "bPerso";
         bPerso.Size = new Size(112, 28);
         bPerso.TabIndex = 17;
         bPerso.Text = "Personnages";
         bPerso.UseVisualStyleBackColor = true;
         // 
         // bSoin
         // 
         bSoin.FlatStyle = FlatStyle.Flat;
         bSoin.Location = new Point(7, 260);
         bSoin.Margin = new Padding(4, 3, 4, 3);
         bSoin.Name = "bSoin";
         bSoin.Size = new Size(112, 28);
         bSoin.TabIndex = 16;
         bSoin.Text = "Soins";
         bSoin.UseVisualStyleBackColor = true;
         // 
         // bDegatMental
         // 
         bDegatMental.FlatStyle = FlatStyle.Flat;
         bDegatMental.Location = new Point(7, 225);
         bDegatMental.Margin = new Padding(4, 3, 4, 3);
         bDegatMental.Name = "bDegatMental";
         bDegatMental.Size = new Size(112, 28);
         bDegatMental.TabIndex = 15;
         bDegatMental.Text = "Dégats Mentaux";
         bDegatMental.UseVisualStyleBackColor = true;
         // 
         // bDegatPhysique
         // 
         bDegatPhysique.FlatStyle = FlatStyle.Flat;
         bDegatPhysique.Location = new Point(7, 190);
         bDegatPhysique.Margin = new Padding(4, 3, 4, 3);
         bDegatPhysique.Name = "bDegatPhysique";
         bDegatPhysique.Size = new Size(113, 28);
         bDegatPhysique.TabIndex = 14;
         bDegatPhysique.Text = "Dégats Physique";
         bDegatPhysique.UseVisualStyleBackColor = true;
         // 
         // tMapH
         // 
         tMapH.BorderStyle = BorderStyle.FixedSingle;
         tMapH.Location = new Point(63, 149);
         tMapH.Margin = new Padding(4, 0, 4, 0);
         tMapH.Name = "tMapH";
         tMapH.Size = new Size(46, 26);
         tMapH.TabIndex = 13;
         tMapH.Text = "0";
         tMapH.TextAlign = ContentAlignment.MiddleRight;
         // 
         // tMapW
         // 
         tMapW.BorderStyle = BorderStyle.FixedSingle;
         tMapW.Location = new Point(63, 119);
         tMapW.Margin = new Padding(4, 0, 4, 0);
         tMapW.Name = "tMapW";
         tMapW.Size = new Size(46, 26);
         tMapW.TabIndex = 12;
         tMapW.Text = "0";
         tMapW.TextAlign = ContentAlignment.MiddleRight;
         // 
         // tMapY
         // 
         tMapY.BackColor = SystemColors.Window;
         tMapY.BorderStyle = BorderStyle.FixedSingle;
         tMapY.Location = new Point(63, 89);
         tMapY.Margin = new Padding(4, 0, 4, 0);
         tMapY.Name = "tMapY";
         tMapY.Size = new Size(46, 26);
         tMapY.TabIndex = 11;
         tMapY.Text = "0";
         tMapY.TextAlign = ContentAlignment.MiddleRight;
         // 
         // tMapX
         // 
         tMapX.BackColor = SystemColors.Window;
         tMapX.BorderStyle = BorderStyle.FixedSingle;
         tMapX.Location = new Point(63, 59);
         tMapX.Margin = new Padding(4, 0, 4, 0);
         tMapX.Name = "tMapX";
         tMapX.Size = new Size(46, 26);
         tMapX.TabIndex = 10;
         tMapX.Text = "0";
         tMapX.TextAlign = ContentAlignment.MiddleRight;
         // 
         // tZoom
         // 
         tZoom.BackColor = SystemColors.Window;
         tZoom.BorderStyle = BorderStyle.FixedSingle;
         tZoom.Location = new Point(63, 29);
         tZoom.Margin = new Padding(4, 0, 4, 0);
         tZoom.Name = "tZoom";
         tZoom.Size = new Size(46, 26);
         tZoom.TabIndex = 9;
         tZoom.Text = "1.0";
         tZoom.TextAlign = ContentAlignment.MiddleRight;
         // 
         // label6
         // 
         label6.AutoSize = true;
         label6.Location = new Point(4, 155);
         label6.Margin = new Padding(4, 0, 4, 0);
         label6.Name = "label6";
         label6.Size = new Size(49, 15);
         label6.TabIndex = 8;
         label6.Text = "Map H :";
         // 
         // label5
         // 
         label5.AutoSize = true;
         label5.Location = new Point(4, 125);
         label5.Margin = new Padding(4, 0, 4, 0);
         label5.Name = "label5";
         label5.Size = new Size(51, 15);
         label5.TabIndex = 6;
         label5.Text = "Map W :";
         // 
         // label4
         // 
         label4.AutoSize = true;
         label4.Location = new Point(4, 95);
         label4.Margin = new Padding(4, 0, 4, 0);
         label4.Name = "label4";
         label4.Size = new Size(47, 15);
         label4.TabIndex = 4;
         label4.Text = "Map Y :";
         // 
         // label3
         // 
         label3.AutoSize = true;
         label3.Location = new Point(4, 65);
         label3.Margin = new Padding(4, 0, 4, 0);
         label3.Name = "label3";
         label3.Size = new Size(47, 15);
         label3.TabIndex = 2;
         label3.Text = "Map X :";
         // 
         // label2
         // 
         label2.AutoSize = true;
         label2.Location = new Point(4, 35);
         label2.Margin = new Padding(4, 0, 4, 0);
         label2.Name = "label2";
         label2.Size = new Size(45, 15);
         label2.TabIndex = 0;
         label2.Text = "Zoom :";
         // 
         // contextMenuStrip1
         // 
         contextMenuStrip1.Items.AddRange(new ToolStripItem[] { attaquerToolStripMenuItem, soinsToolStripMenuItem });
         contextMenuStrip1.Name = "contextMenuStrip1";
         contextMenuStrip1.Size = new Size(111, 48);
         // 
         // attaquerToolStripMenuItem
         // 
         attaquerToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { physiqueToolStripMenuItem, mentalToolStripMenuItem });
         attaquerToolStripMenuItem.Name = "attaquerToolStripMenuItem";
         attaquerToolStripMenuItem.Size = new Size(110, 22);
         attaquerToolStripMenuItem.Text = "Dégats";
         // 
         // physiqueToolStripMenuItem
         // 
         physiqueToolStripMenuItem.Name = "physiqueToolStripMenuItem";
         physiqueToolStripMenuItem.Size = new Size(122, 22);
         physiqueToolStripMenuItem.Text = "Physique";
         physiqueToolStripMenuItem.Click += dégatsPhysiqueToolStripMenuItem_Click;
         // 
         // mentalToolStripMenuItem
         // 
         mentalToolStripMenuItem.Name = "mentalToolStripMenuItem";
         mentalToolStripMenuItem.Size = new Size(122, 22);
         mentalToolStripMenuItem.Text = "Mental";
         mentalToolStripMenuItem.Click += dégatsMentauxToolStripMenuItem_Click;
         // 
         // soinsToolStripMenuItem
         // 
         soinsToolStripMenuItem.Name = "soinsToolStripMenuItem";
         soinsToolStripMenuItem.Size = new Size(110, 22);
         soinsToolStripMenuItem.Text = "Soins";
         soinsToolStripMenuItem.Click += soinToolStripMenuItem_Click;
         // 
         // MainForm
         // 
         AutoScaleDimensions = new SizeF(7F, 15F);
         AutoScaleMode = AutoScaleMode.Font;
         BackColor = SystemColors.Control;
         ClientSize = new Size(1060, 675);
         ContextMenuStrip = contextMenuStrip1;
         Controls.Add(panel1);
         Controls.Add(menuStrip1);
         Controls.Add(label1);
         DoubleBuffered = true;
         FormBorderStyle = FormBorderStyle.None;
         Icon = (Icon)resources.GetObject("$this.Icon");
         KeyPreview = true;
         MainMenuStrip = menuStrip1;
         Margin = new Padding(4, 3, 4, 3);
         Name = "MainForm";
         StartPosition = FormStartPosition.Manual;
         Text = "JPEG.EXE";
         WindowState = FormWindowState.Maximized;
         menuStrip1.ResumeLayout(false);
         menuStrip1.PerformLayout();
         panel1.ResumeLayout(false);
         panel1.PerformLayout();
         contextMenuStrip1.ResumeLayout(false);
         ResumeLayout(false);
         PerformLayout();

      }

      #endregion

      private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nouvelleMapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem personnagesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fermerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ouvrirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem personnageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mapToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem calculToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dégatsPhysiqueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dégatsMentauxToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem soinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem outilsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem désToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem unDé6ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem unDé18ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lancéDeDéToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label tMapH;
        private System.Windows.Forms.Label tMapW;
        private System.Windows.Forms.Label tMapY;
        private System.Windows.Forms.Label tMapX;
        private System.Windows.Forms.Label tZoom;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem attaquerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem physiqueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mentalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem soinsToolStripMenuItem;
        private System.Windows.Forms.Button bPerso;
        private System.Windows.Forms.Button bSoin;
        private System.Windows.Forms.Button bDegatMental;
        private System.Windows.Forms.Button bDegatPhysique;
    }
}