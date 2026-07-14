using System.Drawing;
using System.Windows.Forms;

namespace Upsilon.Apps.Tools.Toolkit.Tools
{
    partial class SmartDuplicate
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SmartDuplicate));
            menuStrip1 = new MenuStrip();
            addDestinationToolStripMenuItem = new ToolStripMenuItem();
            removeDestinationToolStripMenuItem = new ToolStripMenuItem();
            _data_dgv = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            statusStrip1 = new StatusStrip();
            tssbPin = new ToolStripSplitButton();
            tssbUnpin = new ToolStripSplitButton();
            tsslStatus = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            _opacity_TB = new TrackBar();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_data_dgv).BeginInit();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_opacity_TB).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Black;
            menuStrip1.Items.AddRange(new ToolStripItem[] { addDestinationToolStripMenuItem, removeDestinationToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(725, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // addDestinationToolStripMenuItem
            // 
            addDestinationToolStripMenuItem.ForeColor = Color.White;
            addDestinationToolStripMenuItem.Name = "addDestinationToolStripMenuItem";
            addDestinationToolStripMenuItem.Size = new Size(103, 20);
            addDestinationToolStripMenuItem.Text = "Add destination";
            addDestinationToolStripMenuItem.Click += _addDestinationToolStripMenuItem_Click;
            // 
            // removeDestinationToolStripMenuItem
            // 
            removeDestinationToolStripMenuItem.Enabled = false;
            removeDestinationToolStripMenuItem.ForeColor = Color.White;
            removeDestinationToolStripMenuItem.Name = "removeDestinationToolStripMenuItem";
            removeDestinationToolStripMenuItem.Size = new Size(124, 20);
            removeDestinationToolStripMenuItem.Text = "Remove destination";
            removeDestinationToolStripMenuItem.Click += _removeDestinationToolStripMenuItem_Click;
            // 
            // _data_dgv
            // 
            _data_dgv.BackgroundColor = Color.Black;
            _data_dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _data_dgv.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            _data_dgv.Dock = DockStyle.Fill;
            _data_dgv.Location = new Point(0, 24);
            _data_dgv.Name = "_data_dgv";
            _data_dgv.RowTemplate.Height = 25;
            _data_dgv.Size = new Size(725, 176);
            _data_dgv.TabIndex = 1;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            Column1.HeaderText = "Source";
            Column1.Name = "Column1";
            Column1.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column1.Width = 49;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            Column2.HeaderText = "Destination 1";
            Column2.Name = "Column2";
            Column2.SortMode = DataGridViewColumnSortMode.NotSortable;
            Column2.Width = 82;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.Black;
            statusStrip1.Items.AddRange(new ToolStripItem[] { tssbPin, tssbUnpin, tsslStatus, toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 178);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(725, 22);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 12;
            statusStrip1.Text = "statusStrip1";
            // 
            // tssbPin
            // 
            tssbPin.BackColor = Color.Black;
            tssbPin.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tssbPin.Image = (Image)resources.GetObject("tssbPin.Image");
            tssbPin.ImageTransparentColor = Color.Magenta;
            tssbPin.Name = "tssbPin";
            tssbPin.Size = new Size(32, 20);
            tssbPin.Text = "Pin";
            // 
            // tssbUnpin
            // 
            tssbUnpin.BackColor = Color.DarkGray;
            tssbUnpin.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tssbUnpin.Image = (Image)resources.GetObject("tssbUnpin.Image");
            tssbUnpin.ImageTransparentColor = Color.Magenta;
            tssbUnpin.Name = "tssbUnpin";
            tssbUnpin.Size = new Size(32, 20);
            tssbUnpin.Text = "Unpin";
            tssbUnpin.Visible = false;
            // 
            // tsslStatus
            // 
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new Size(0, 17);
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(54, 17);
            toolStripStatusLabel1.Text = "Opacity :";
            // 
            // _opacity_TB
            // 
            _opacity_TB.AutoSize = false;
            _opacity_TB.Location = new Point(90, 180);
            _opacity_TB.Maximum = 100;
            _opacity_TB.Name = "_opacity_TB";
            _opacity_TB.Size = new Size(635, 20);
            _opacity_TB.TabIndex = 72;
            // 
            // SmartDuplicate
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(_opacity_TB);
            Controls.Add(statusStrip1);
            Controls.Add(_data_dgv);
            Controls.Add(menuStrip1);
            MinimumSize = new Size(725, 200);
            Name = "SmartDuplicate";
            Size = new Size(725, 200);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_data_dgv).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_opacity_TB).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem addDestinationToolStripMenuItem;
        private ToolStripMenuItem removeDestinationToolStripMenuItem;
        private DataGridView _data_dgv;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private StatusStrip statusStrip1;
        private ToolStripSplitButton tssbPin;
        private ToolStripSplitButton tssbUnpin;
        private ToolStripStatusLabel tsslStatus;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private TrackBar _opacity_TB;
    }
}