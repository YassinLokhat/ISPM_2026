namespace Upsilon.Apps.Tools.Toolkit
{
    partial class MainControl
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
            arguments_TB = new System.Windows.Forms.TextBox();
            tools_LB = new System.Windows.Forms.ListBox();
            open_B = new System.Windows.Forms.Button();
            help_TB = new System.Windows.Forms.TextBox();
            groupBox1 = new System.Windows.Forms.GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // arguments_TB
            // 
            arguments_TB.BackColor = System.Drawing.Color.Black;
            arguments_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            arguments_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            arguments_TB.ForeColor = System.Drawing.Color.White;
            arguments_TB.Location = new System.Drawing.Point(3, 19);
            arguments_TB.Name = "arguments_TB";
            arguments_TB.Size = new System.Drawing.Size(1029, 21);
            arguments_TB.TabIndex = 1;
            // 
            // tools_LB
            // 
            tools_LB.BackColor = System.Drawing.Color.Black;
            tools_LB.Dock = System.Windows.Forms.DockStyle.Left;
            tools_LB.ForeColor = System.Drawing.Color.White;
            tools_LB.ItemHeight = 15;
            tools_LB.Location = new System.Drawing.Point(0, 43);
            tools_LB.Name = "tools_LB";
            tools_LB.Size = new System.Drawing.Size(209, 505);
            tools_LB.Sorted = true;
            tools_LB.TabIndex = 2;
            // 
            // open_B
            // 
            open_B.BackColor = System.Drawing.Color.Black;
            open_B.Dock = System.Windows.Forms.DockStyle.Right;
            open_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            open_B.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            open_B.Location = new System.Drawing.Point(1032, 19);
            open_B.Name = "open_B";
            open_B.Size = new System.Drawing.Size(49, 21);
            open_B.TabIndex = 5;
            open_B.Text = "Open";
            open_B.UseVisualStyleBackColor = false;
            // 
            // help_TB
            // 
            help_TB.BackColor = System.Drawing.Color.Black;
            help_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            help_TB.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            help_TB.ForeColor = System.Drawing.Color.White;
            help_TB.Location = new System.Drawing.Point(209, 43);
            help_TB.Multiline = true;
            help_TB.Name = "help_TB";
            help_TB.ReadOnly = true;
            help_TB.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            help_TB.Size = new System.Drawing.Size(875, 505);
            help_TB.TabIndex = 6;
            help_TB.WordWrap = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(arguments_TB);
            groupBox1.Controls.Add(open_B);
            groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox1.ForeColor = System.Drawing.Color.White;
            groupBox1.Location = new System.Drawing.Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(1084, 43);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Arguments";
            // 
            // MainControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Black;
            Controls.Add(help_TB);
            Controls.Add(tools_LB);
            Controls.Add(groupBox1);
            ForeColor = System.Drawing.Color.White;
            Name = "MainControl";
            Size = new System.Drawing.Size(1084, 548);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox arguments_TB;
        private System.Windows.Forms.ListBox tools_LB;
        private System.Windows.Forms.Button open_B;
        private System.Windows.Forms.TextBox help_TB;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
