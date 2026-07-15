namespace Upsilon.Apps.Tools.Statistics.GUI
{
    partial class StatisticSetContainer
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new System.Windows.Forms.Panel();
            page_NUD = new System.Windows.Forms.NumericUpDown();
            page_L = new System.Windows.Forms.Label();
            entriesPerPage_NUD = new System.Windows.Forms.NumericUpDown();
            label1 = new System.Windows.Forms.Label();
            container_P = new System.Windows.Forms.Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)page_NUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)entriesPerPage_NUD).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(page_NUD);
            panel1.Controls.Add(page_L);
            panel1.Controls.Add(entriesPerPage_NUD);
            panel1.Controls.Add(label1);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(784, 30);
            panel1.TabIndex = 3;
            // 
            // page_NUD
            // 
            page_NUD.Location = new System.Drawing.Point(249, 3);
            page_NUD.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            page_NUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            page_NUD.Name = "page_NUD";
            page_NUD.Size = new System.Drawing.Size(52, 23);
            page_NUD.TabIndex = 3;
            page_NUD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // page_L
            // 
            page_L.AutoSize = true;
            page_L.Location = new System.Drawing.Point(210, 5);
            page_L.Name = "page_L";
            page_L.Size = new System.Drawing.Size(122, 15);
            page_L.TabIndex = 2;
            page_L.Text = "Page                       of 1";
            // 
            // entriesPerPage_NUD
            // 
            entriesPerPage_NUD.Location = new System.Drawing.Point(115, 3);
            entriesPerPage_NUD.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            entriesPerPage_NUD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            entriesPerPage_NUD.Name = "entriesPerPage_NUD";
            entriesPerPage_NUD.Size = new System.Drawing.Size(89, 23);
            entriesPerPage_NUD.TabIndex = 1;
            entriesPerPage_NUD.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(12, 5);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(97, 15);
            label1.TabIndex = 0;
            label1.Text = "Entries per page :";
            // 
            // container_P
            // 
            container_P.AutoScroll = true;
            container_P.Dock = System.Windows.Forms.DockStyle.Fill;
            container_P.Location = new System.Drawing.Point(0, 30);
            container_P.Name = "container_P";
            container_P.Size = new System.Drawing.Size(784, 511);
            container_P.TabIndex = 4;
            // 
            // StatisticSetContainer
            // 
            Controls.Add(container_P);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "StatisticSetContainer";
            Size = new System.Drawing.Size(784, 541);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)page_NUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)entriesPerPage_NUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown page_NUD;
        private System.Windows.Forms.Label page_L;
        private System.Windows.Forms.NumericUpDown entriesPerPage_NUD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel container_P;
    }
}
