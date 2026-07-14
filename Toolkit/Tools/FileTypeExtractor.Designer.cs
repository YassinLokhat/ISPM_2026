namespace Upsilon.Apps.Tools.Toolkit.Tools
{
    partial class FileTypeExtractor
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
            label1 = new System.Windows.Forms.Label();
            fileExtentions_TB = new System.Windows.Forms.TextBox();
            sourceDirectory_TB = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            destinationDirectory_TB = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            extract_B = new System.Windows.Forms.Button();
            browseSource_B = new System.Windows.Forms.Button();
            browseDestination_B = new System.Windows.Forms.Button();
            log_TB = new System.Windows.Forms.TextBox();
            panel1 = new System.Windows.Forms.Panel();
            panel2 = new System.Windows.Forms.Panel();
            panel3 = new System.Windows.Forms.Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = System.Windows.Forms.DockStyle.Left;
            label1.Location = new System.Drawing.Point(0, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(94, 15);
            label1.TabIndex = 0;
            label1.Text = "File extenstions :";
            // 
            // fileExtentions_TB
            // 
            fileExtentions_TB.BackColor = System.Drawing.Color.Black;
            fileExtentions_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            fileExtentions_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            fileExtentions_TB.ForeColor = System.Drawing.Color.White;
            fileExtentions_TB.Location = new System.Drawing.Point(94, 0);
            fileExtentions_TB.Name = "fileExtentions_TB";
            fileExtentions_TB.Size = new System.Drawing.Size(763, 21);
            fileExtentions_TB.TabIndex = 1;
            // 
            // sourceDirectory_TB
            // 
            sourceDirectory_TB.BackColor = System.Drawing.Color.Black;
            sourceDirectory_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            sourceDirectory_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            sourceDirectory_TB.ForeColor = System.Drawing.Color.White;
            sourceDirectory_TB.Location = new System.Drawing.Point(99, 0);
            sourceDirectory_TB.Name = "sourceDirectory_TB";
            sourceDirectory_TB.Size = new System.Drawing.Size(758, 21);
            sourceDirectory_TB.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = System.Windows.Forms.DockStyle.Left;
            label2.Location = new System.Drawing.Point(0, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(99, 15);
            label2.TabIndex = 2;
            label2.Text = "Source directory :";
            // 
            // destinationDirectory_TB
            // 
            destinationDirectory_TB.BackColor = System.Drawing.Color.Black;
            destinationDirectory_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            destinationDirectory_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            destinationDirectory_TB.ForeColor = System.Drawing.Color.White;
            destinationDirectory_TB.Location = new System.Drawing.Point(126, 0);
            destinationDirectory_TB.Name = "destinationDirectory_TB";
            destinationDirectory_TB.Size = new System.Drawing.Size(731, 21);
            destinationDirectory_TB.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = System.Windows.Forms.DockStyle.Left;
            label3.Location = new System.Drawing.Point(0, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(126, 15);
            label3.TabIndex = 4;
            label3.Text = "Destination directory  :";
            // 
            // extract_B
            // 
            extract_B.Dock = System.Windows.Forms.DockStyle.Right;
            extract_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            extract_B.Location = new System.Drawing.Point(857, 0);
            extract_B.Name = "extract_B";
            extract_B.Size = new System.Drawing.Size(75, 23);
            extract_B.TabIndex = 6;
            extract_B.Text = "Extract";
            extract_B.UseVisualStyleBackColor = true;
            // 
            // browseSource_B
            // 
            browseSource_B.Dock = System.Windows.Forms.DockStyle.Right;
            browseSource_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            browseSource_B.Location = new System.Drawing.Point(857, 0);
            browseSource_B.Name = "browseSource_B";
            browseSource_B.Size = new System.Drawing.Size(75, 23);
            browseSource_B.TabIndex = 7;
            browseSource_B.Text = "Browse";
            browseSource_B.UseVisualStyleBackColor = true;
            // 
            // browseDestination_B
            // 
            browseDestination_B.Dock = System.Windows.Forms.DockStyle.Right;
            browseDestination_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            browseDestination_B.Location = new System.Drawing.Point(857, 0);
            browseDestination_B.Name = "browseDestination_B";
            browseDestination_B.Size = new System.Drawing.Size(75, 23);
            browseDestination_B.TabIndex = 8;
            browseDestination_B.Text = "Browse";
            browseDestination_B.UseVisualStyleBackColor = true;
            // 
            // log_TB
            // 
            log_TB.BackColor = System.Drawing.Color.Black;
            log_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            log_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            log_TB.ForeColor = System.Drawing.Color.White;
            log_TB.Location = new System.Drawing.Point(0, 69);
            log_TB.Multiline = true;
            log_TB.Name = "log_TB";
            log_TB.ReadOnly = true;
            log_TB.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            log_TB.Size = new System.Drawing.Size(932, 460);
            log_TB.TabIndex = 9;
            log_TB.WordWrap = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(fileExtentions_TB);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(extract_B);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Location = new System.Drawing.Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(932, 23);
            panel1.TabIndex = 10;
            // 
            // panel2
            // 
            panel2.Controls.Add(sourceDirectory_TB);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(browseSource_B);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Location = new System.Drawing.Point(0, 23);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(932, 23);
            panel2.TabIndex = 11;
            // 
            // panel3
            // 
            panel3.Controls.Add(destinationDirectory_TB);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(browseDestination_B);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Location = new System.Drawing.Point(0, 46);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(932, 23);
            panel3.TabIndex = 12;
            // 
            // FileTypeExtractor
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Black;
            Controls.Add(log_TB);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = System.Drawing.Color.White;
            Name = "FileTypeExtractor";
            Size = new System.Drawing.Size(932, 529);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox fileExtentions_TB;
        private System.Windows.Forms.TextBox sourceDirectory_TB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox destinationDirectory_TB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button extract_B;
        private System.Windows.Forms.Button browseSource_B;
        private System.Windows.Forms.Button browseDestination_B;
        private System.Windows.Forms.TextBox log_TB;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}
