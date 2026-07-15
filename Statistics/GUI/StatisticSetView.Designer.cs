namespace Upsilon.Apps.Tools.Statistics.GUI
{
    partial class StatisticSetView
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
            graphContainer_P = new System.Windows.Forms.Panel();
            graph_PB = new System.Windows.Forms.PictureBox();
            label1 = new System.Windows.Forms.Label();
            minimum_TB = new System.Windows.Forms.TextBox();
            statsContainer_P = new System.Windows.Forms.Panel();
            graphMax_TB = new System.Windows.Forms.TextBox();
            label5 = new System.Windows.Forms.Label();
            sigma_TB = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            average_TB = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            maximum_TB = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            value_TB = new System.Windows.Forms.Label();
            graphContainer_P.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)graph_PB).BeginInit();
            statsContainer_P.SuspendLayout();
            SuspendLayout();
            // 
            // graphContainer_P
            // 
            graphContainer_P.AutoScroll = true;
            graphContainer_P.Controls.Add(graph_PB);
            graphContainer_P.Dock = System.Windows.Forms.DockStyle.Fill;
            graphContainer_P.Location = new System.Drawing.Point(0, 0);
            graphContainer_P.Name = "graphContainer_P";
            graphContainer_P.Size = new System.Drawing.Size(524, 120);
            graphContainer_P.TabIndex = 0;
            // 
            // graph_PB
            // 
            graph_PB.BackColor = System.Drawing.Color.White;
            graph_PB.Location = new System.Drawing.Point(3, 3);
            graph_PB.Name = "graph_PB";
            graph_PB.Size = new System.Drawing.Size(572, 100);
            graph_PB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            graph_PB.TabIndex = 1;
            graph_PB.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(3, 35);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Minimum :";
            // 
            // minimum_TB
            // 
            minimum_TB.Location = new System.Drawing.Point(75, 32);
            minimum_TB.Name = "minimum_TB";
            minimum_TB.ReadOnly = true;
            minimum_TB.Size = new System.Drawing.Size(111, 23);
            minimum_TB.TabIndex = 1;
            // 
            // statsContainer_P
            // 
            statsContainer_P.Controls.Add(graphMax_TB);
            statsContainer_P.Controls.Add(label5);
            statsContainer_P.Controls.Add(sigma_TB);
            statsContainer_P.Controls.Add(label4);
            statsContainer_P.Controls.Add(average_TB);
            statsContainer_P.Controls.Add(label3);
            statsContainer_P.Controls.Add(maximum_TB);
            statsContainer_P.Controls.Add(label2);
            statsContainer_P.Controls.Add(minimum_TB);
            statsContainer_P.Controls.Add(label1);
            statsContainer_P.Dock = System.Windows.Forms.DockStyle.Right;
            statsContainer_P.Location = new System.Drawing.Point(524, 0);
            statsContainer_P.Name = "statsContainer_P";
            statsContainer_P.Size = new System.Drawing.Size(189, 148);
            statsContainer_P.TabIndex = 2;
            // 
            // graphMax_TB
            // 
            graphMax_TB.Location = new System.Drawing.Point(75, 3);
            graphMax_TB.Name = "graphMax_TB";
            graphMax_TB.ReadOnly = true;
            graphMax_TB.Size = new System.Drawing.Size(111, 23);
            graphMax_TB.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(3, 6);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(71, 15);
            label5.TabIndex = 8;
            label5.Text = "Graph Max :";
            // 
            // sigma_TB
            // 
            sigma_TB.Location = new System.Drawing.Point(75, 119);
            sigma_TB.Name = "sigma_TB";
            sigma_TB.ReadOnly = true;
            sigma_TB.Size = new System.Drawing.Size(111, 23);
            sigma_TB.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(3, 122);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(46, 15);
            label4.TabIndex = 6;
            label4.Text = "Sigma :";
            // 
            // average_TB
            // 
            average_TB.Location = new System.Drawing.Point(75, 90);
            average_TB.Name = "average_TB";
            average_TB.ReadOnly = true;
            average_TB.Size = new System.Drawing.Size(111, 23);
            average_TB.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(3, 93);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "Average :";
            // 
            // maximum_TB
            // 
            maximum_TB.Location = new System.Drawing.Point(75, 61);
            maximum_TB.Name = "maximum_TB";
            maximum_TB.ReadOnly = true;
            maximum_TB.Size = new System.Drawing.Size(111, 23);
            maximum_TB.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(3, 64);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(68, 15);
            label2.TabIndex = 2;
            label2.Text = "Maximum :";
            // 
            // value_TB
            // 
            value_TB.Dock = System.Windows.Forms.DockStyle.Bottom;
            value_TB.Location = new System.Drawing.Point(0, 120);
            value_TB.Name = "value_TB";
            value_TB.Size = new System.Drawing.Size(524, 28);
            value_TB.TabIndex = 8;
            value_TB.Text = "Value";
            // 
            // StatisticSetView
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Controls.Add(graphContainer_P);
            Controls.Add(value_TB);
            Controls.Add(statsContainer_P);
            DoubleBuffered = true;
            MaximumSize = new System.Drawing.Size(0, 150);
            MinimumSize = new System.Drawing.Size(0, 150);
            Name = "StatisticSetView";
            Size = new System.Drawing.Size(713, 148);
            graphContainer_P.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)graph_PB).EndInit();
            statsContainer_P.ResumeLayout(false);
            statsContainer_P.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel graphContainer_P;
        private System.Windows.Forms.PictureBox graph_PB;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox minimum_TB;
        private System.Windows.Forms.Panel statsContainer_P;
        private System.Windows.Forms.TextBox average_TB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox maximum_TB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label value_TB;
        private System.Windows.Forms.TextBox sigma_TB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox graphMax_TB;
        private System.Windows.Forms.Label label5;
    }
}
