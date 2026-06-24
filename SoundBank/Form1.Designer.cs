namespace SoundBank
{
    partial class Form1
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
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
         contextMenuStrip1 = new ContextMenuStrip(components);
         playToolStripMenuItem = new ToolStripMenuItem();
         stopToolStripMenuItem = new ToolStripMenuItem();
         jumpToolStripMenuItem = new ToolStripMenuItem();
         updateToolStripMenuItem = new ToolStripMenuItem();
         loopModeToolStripMenuItem = new ToolStripMenuItem();
         randomModeToolStripMenuItem = new ToolStripMenuItem();
         bPlay = new Button();
         bStop = new Button();
         bJump = new Button();
         bUpdate = new Button();
         tVolume = new TrackBar();
         lCategories = new ListBox();
         lMusicName = new ListBox();
         pPlayingCursor = new ProgressBar();
         rLoopMode = new RadioButton();
         rRandomMode = new RadioButton();
         contextMenuStrip1.SuspendLayout();
         ((System.ComponentModel.ISupportInitialize)tVolume).BeginInit();
         SuspendLayout();
         // 
         // contextMenuStrip1
         // 
         contextMenuStrip1.Items.AddRange(new ToolStripItem[] { playToolStripMenuItem, stopToolStripMenuItem, jumpToolStripMenuItem, updateToolStripMenuItem, loopModeToolStripMenuItem, randomModeToolStripMenuItem });
         contextMenuStrip1.Name = "contextMenuStrip1";
         contextMenuStrip1.Size = new Size(195, 202);
         // 
         // playToolStripMenuItem
         // 
         playToolStripMenuItem.Name = "playToolStripMenuItem";
         playToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
         playToolStripMenuItem.Size = new Size(194, 22);
         playToolStripMenuItem.Text = "Play";
         // 
         // stopToolStripMenuItem
         // 
         stopToolStripMenuItem.Name = "stopToolStripMenuItem";
         stopToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
         stopToolStripMenuItem.Size = new Size(194, 22);
         stopToolStripMenuItem.Text = "Stop";
         // 
         // jumpToolStripMenuItem
         // 
         jumpToolStripMenuItem.Name = "jumpToolStripMenuItem";
         jumpToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.J;
         jumpToolStripMenuItem.Size = new Size(194, 22);
         jumpToolStripMenuItem.Text = "Jump";
         // 
         // updateToolStripMenuItem
         // 
         updateToolStripMenuItem.Name = "updateToolStripMenuItem";
         updateToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.U;
         updateToolStripMenuItem.Size = new Size(194, 22);
         updateToolStripMenuItem.Text = "Update";
         // 
         // loopModeToolStripMenuItem
         // 
         loopModeToolStripMenuItem.Name = "loopModeToolStripMenuItem";
         loopModeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
         loopModeToolStripMenuItem.Size = new Size(194, 22);
         loopModeToolStripMenuItem.Text = "Loop Mode";
         // 
         // randomModeToolStripMenuItem
         // 
         randomModeToolStripMenuItem.Name = "randomModeToolStripMenuItem";
         randomModeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
         randomModeToolStripMenuItem.Size = new Size(194, 22);
         randomModeToolStripMenuItem.Text = "Random Mode";
         // 
         // bPlay
         // 
         bPlay.Location = new Point(14, 14);
         bPlay.Margin = new Padding(4, 3, 4, 3);
         bPlay.Name = "bPlay";
         bPlay.Size = new Size(94, 27);
         bPlay.TabIndex = 20;
         bPlay.Text = "Play / Pause";
         bPlay.UseVisualStyleBackColor = true;
         // 
         // bStop
         // 
         bStop.Location = new Point(115, 14);
         bStop.Margin = new Padding(4, 3, 4, 3);
         bStop.Name = "bStop";
         bStop.Size = new Size(58, 27);
         bStop.TabIndex = 21;
         bStop.Text = "Stop";
         bStop.UseVisualStyleBackColor = true;
         // 
         // bJump
         // 
         bJump.Location = new Point(181, 14);
         bJump.Margin = new Padding(4, 3, 4, 3);
         bJump.Name = "bJump";
         bJump.Size = new Size(58, 27);
         bJump.TabIndex = 22;
         bJump.Text = "Saut";
         bJump.UseVisualStyleBackColor = true;
         // 
         // bUpdate
         // 
         bUpdate.Location = new Point(246, 14);
         bUpdate.Margin = new Padding(4, 3, 4, 3);
         bUpdate.Name = "bUpdate";
         bUpdate.Size = new Size(58, 27);
         bUpdate.TabIndex = 24;
         bUpdate.Text = "MAJ";
         bUpdate.UseVisualStyleBackColor = true;
         // 
         // tVolume
         // 
         tVolume.Location = new Point(14, 58);
         tVolume.Margin = new Padding(4, 3, 4, 3);
         tVolume.Maximum = 100;
         tVolume.Name = "tVolume";
         tVolume.Size = new Size(290, 45);
         tVolume.TabIndex = 5;
         tVolume.Value = 25;
         // 
         // lCategories
         // 
         lCategories.FormattingEnabled = true;
         lCategories.Location = new Point(14, 107);
         lCategories.Margin = new Padding(4, 3, 4, 3);
         lCategories.Name = "lCategories";
         lCategories.Size = new Size(290, 619);
         lCategories.Sorted = true;
         lCategories.TabIndex = 0;
         // 
         // lMusicName
         // 
         lMusicName.FormattingEnabled = true;
         lMusicName.Location = new Point(312, 107);
         lMusicName.Margin = new Padding(4, 3, 4, 3);
         lMusicName.Name = "lMusicName";
         lMusicName.Size = new Size(426, 619);
         lMusicName.TabIndex = 1;
         // 
         // pPlayingCursor
         // 
         pPlayingCursor.Location = new Point(312, 76);
         pPlayingCursor.Margin = new Padding(4, 3, 4, 3);
         pPlayingCursor.Name = "pPlayingCursor";
         pPlayingCursor.Size = new Size(427, 12);
         pPlayingCursor.Step = 1;
         pPlayingCursor.Style = ProgressBarStyle.Continuous;
         pPlayingCursor.TabIndex = 11;
         // 
         // rLoopMode
         // 
         rLoopMode.AutoSize = true;
         rLoopMode.Checked = true;
         rLoopMode.Location = new Point(312, 17);
         rLoopMode.Margin = new Padding(4, 3, 4, 3);
         rLoopMode.Name = "rLoopMode";
         rLoopMode.Size = new Size(95, 19);
         rLoopMode.TabIndex = 27;
         rLoopMode.TabStop = true;
         rLoopMode.Text = "Mode Boucle";
         rLoopMode.UseVisualStyleBackColor = true;
         // 
         // rRandomMode
         // 
         rRandomMode.AutoSize = true;
         rRandomMode.Location = new Point(312, 44);
         rRandomMode.Margin = new Padding(4, 3, 4, 3);
         rRandomMode.Name = "rRandomMode";
         rRandomMode.Size = new Size(106, 19);
         rRandomMode.TabIndex = 28;
         rRandomMode.Text = "Mode Aléatoire";
         rRandomMode.UseVisualStyleBackColor = true;
         // 
         // Form1
         // 
         AutoScaleDimensions = new SizeF(7F, 15F);
         AutoScaleMode = AutoScaleMode.Font;
         ClientSize = new Size(752, 737);
         ContextMenuStrip = contextMenuStrip1;
         Controls.Add(rRandomMode);
         Controls.Add(rLoopMode);
         Controls.Add(pPlayingCursor);
         Controls.Add(lMusicName);
         Controls.Add(lCategories);
         Controls.Add(bUpdate);
         Controls.Add(bJump);
         Controls.Add(bStop);
         Controls.Add(bPlay);
         Controls.Add(tVolume);
         FormBorderStyle = FormBorderStyle.FixedSingle;
         Icon = (Icon)resources.GetObject("$this.Icon");
         Margin = new Padding(4, 3, 4, 3);
         MaximizeBox = false;
         Name = "Form1";
         StartPosition = FormStartPosition.CenterScreen;
         Text = "Background Music Bank 3.0";
         contextMenuStrip1.ResumeLayout(false);
         ((System.ComponentModel.ISupportInitialize)tVolume).EndInit();
         ResumeLayout(false);
         PerformLayout();

      }

      #endregion

      private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem playToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stopToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jumpToolStripMenuItem;
        private System.Windows.Forms.Button bPlay;
        private System.Windows.Forms.Button bStop;
        private System.Windows.Forms.Button bJump;
        private System.Windows.Forms.Button bUpdate;
        public System.Windows.Forms.TrackBar tVolume;
        private System.Windows.Forms.ListBox lMusicName;
        private System.Windows.Forms.ProgressBar pPlayingCursor;
        public System.Windows.Forms.ListBox lCategories;
        private System.Windows.Forms.RadioButton rLoopMode;
        private System.Windows.Forms.RadioButton rRandomMode;
        private System.Windows.Forms.ToolStripMenuItem loopModeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem randomModeToolStripMenuItem;
    }
}
