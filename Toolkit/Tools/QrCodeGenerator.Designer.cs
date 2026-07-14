namespace Upsilon.Apps.Tools.Toolkit.Tools
{
    partial class QrCodeGenerator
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
            _text_TB = new System.Windows.Forms.TextBox();
            _qrCode_PB = new System.Windows.Forms.PictureBox();
            panel1 = new System.Windows.Forms.Panel();
            _text_GB = new System.Windows.Forms.GroupBox();
            panel2 = new System.Windows.Forms.Panel();
            _save_B = new System.Windows.Forms.Button();
            _scan_B = new System.Windows.Forms.Button();
            _errLvl_NUD = new System.Windows.Forms.NumericUpDown();
            label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)_qrCode_PB).BeginInit();
            panel1.SuspendLayout();
            _text_GB.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_errLvl_NUD).BeginInit();
            SuspendLayout();
            // 
            // _text_TB
            // 
            _text_TB.BackColor = System.Drawing.Color.Black;
            _text_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            _text_TB.ForeColor = System.Drawing.Color.White;
            _text_TB.Location = new System.Drawing.Point(3, 19);
            _text_TB.Multiline = true;
            _text_TB.Name = "_text_TB";
            _text_TB.Size = new System.Drawing.Size(270, 442);
            _text_TB.TabIndex = 10;
            _text_TB.Text = "test";
            // 
            // _qrCode_PB
            // 
            _qrCode_PB.Dock = System.Windows.Forms.DockStyle.Right;
            _qrCode_PB.Location = new System.Drawing.Point(276, 0);
            _qrCode_PB.Name = "_qrCode_PB";
            _qrCode_PB.Size = new System.Drawing.Size(500, 500);
            _qrCode_PB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            _qrCode_PB.TabIndex = 1;
            _qrCode_PB.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(_text_GB);
            panel1.Controls.Add(panel2);
            panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(276, 500);
            panel1.TabIndex = 2;
            // 
            // _text_GB
            // 
            _text_GB.Controls.Add(_text_TB);
            _text_GB.Dock = System.Windows.Forms.DockStyle.Fill;
            _text_GB.ForeColor = System.Drawing.Color.White;
            _text_GB.Location = new System.Drawing.Point(0, 36);
            _text_GB.Name = "_text_GB";
            _text_GB.Size = new System.Drawing.Size(276, 464);
            _text_GB.TabIndex = 2;
            _text_GB.TabStop = false;
            _text_GB.Text = "Text length : ";
            // 
            // panel2
            // 
            panel2.Controls.Add(_save_B);
            panel2.Controls.Add(_scan_B);
            panel2.Controls.Add(_errLvl_NUD);
            panel2.Controls.Add(label2);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(276, 36);
            panel2.TabIndex = 1;
            // 
            // _save_B
            // 
            _save_B.BackColor = System.Drawing.Color.Black;
            _save_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            _save_B.Location = new System.Drawing.Point(222, 7);
            _save_B.Name = "_save_B";
            _save_B.Size = new System.Drawing.Size(44, 23);
            _save_B.TabIndex = 40;
            _save_B.Text = "Save";
            _save_B.UseVisualStyleBackColor = false;
            // 
            // _scan_B
            // 
            _scan_B.BackColor = System.Drawing.Color.Black;
            _scan_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            _scan_B.Location = new System.Drawing.Point(172, 7);
            _scan_B.Name = "_scan_B";
            _scan_B.Size = new System.Drawing.Size(44, 23);
            _scan_B.TabIndex = 30;
            _scan_B.Text = "Scan";
            _scan_B.UseVisualStyleBackColor = false;
            // 
            // _errLvl_NUD
            // 
            _errLvl_NUD.Location = new System.Drawing.Point(133, 7);
            _errLvl_NUD.Maximum = new decimal(new int[] { 3, 0, 0, 0 });
            _errLvl_NUD.Name = "_errLvl_NUD";
            _errLvl_NUD.Size = new System.Drawing.Size(33, 23);
            _errLvl_NUD.TabIndex = 20;
            _errLvl_NUD.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(0, 9);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(127, 15);
            label2.TabIndex = 2;
            label2.Text = "Error Correction Level :";
            // 
            // QrCodeGenerator
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Black;
            Controls.Add(panel1);
            Controls.Add(_qrCode_PB);
            ForeColor = System.Drawing.Color.White;
            MaximumSize = new System.Drawing.Size(776, 500);
            MinimumSize = new System.Drawing.Size(776, 500);
            Name = "QrCodeGenerator";
            Size = new System.Drawing.Size(776, 500);
            ((System.ComponentModel.ISupportInitialize)_qrCode_PB).EndInit();
            panel1.ResumeLayout(false);
            _text_GB.ResumeLayout(false);
            _text_GB.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_errLvl_NUD).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TextBox _text_TB;
        private System.Windows.Forms.PictureBox _qrCode_PB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown _errLvl_NUD;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox _text_GB;
        private System.Windows.Forms.Button _scan_B;
        private System.Windows.Forms.Button _save_B;
    }
}
