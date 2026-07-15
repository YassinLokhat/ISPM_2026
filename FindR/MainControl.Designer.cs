namespace Upsilon.Apps.Tools.FindR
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
            workingDirectory_TB = new System.Windows.Forms.TextBox();
            label2 = new System.Windows.Forms.Label();
            browse_B = new System.Windows.Forms.Button();
            maxFileSize_NUD = new System.Windows.Forms.NumericUpDown();
            label1 = new System.Windows.Forms.Label();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            contextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            groupBox1 = new System.Windows.Forms.GroupBox();
            panel4 = new System.Windows.Forms.Panel();
            excludeFileExtension_TB = new System.Windows.Forms.TextBox();
            clearExcludeFileExtension_B = new System.Windows.Forms.Button();
            showExtentionsExclusion_B = new System.Windows.Forms.Button();
            label5 = new System.Windows.Forms.Label();
            panel3 = new System.Windows.Forms.Panel();
            excludeFileName_TB = new System.Windows.Forms.TextBox();
            clearExcludeFileName_B = new System.Windows.Forms.Button();
            label4 = new System.Windows.Forms.Label();
            panel2 = new System.Windows.Forms.Panel();
            excludeFileDirectory_TB = new System.Windows.Forms.TextBox();
            clearExcludeFileDirectory_B = new System.Windows.Forms.Button();
            label3 = new System.Windows.Forms.Label();
            panel1 = new System.Windows.Forms.Panel();
            groupBox2 = new System.Windows.Forms.GroupBox();
            panel5 = new System.Windows.Forms.Panel();
            includeFileExtension_TB = new System.Windows.Forms.TextBox();
            clearIncludeFileExtension_B = new System.Windows.Forms.Button();
            showExtentionsInclusion_B = new System.Windows.Forms.Button();
            label6 = new System.Windows.Forms.Label();
            panel6 = new System.Windows.Forms.Panel();
            includeFileName_TB = new System.Windows.Forms.TextBox();
            clearIncludeFileName_B = new System.Windows.Forms.Button();
            label7 = new System.Windows.Forms.Label();
            panel7 = new System.Windows.Forms.Panel();
            includeFileDirectory_TB = new System.Windows.Forms.TextBox();
            clearIncludeFileDirectory_B = new System.Windows.Forms.Button();
            label8 = new System.Windows.Forms.Label();
            groupBox3 = new System.Windows.Forms.GroupBox();
            panel9 = new System.Windows.Forms.Panel();
            replaceBy_TB = new System.Windows.Forms.TextBox();
            clearReplaceBy_B = new System.Windows.Forms.Button();
            replaceAll_B = new System.Windows.Forms.Button();
            label10 = new System.Windows.Forms.Label();
            panel10 = new System.Windows.Forms.Panel();
            searchPattern_TB = new System.Windows.Forms.TextBox();
            clearSearchPattern_B = new System.Windows.Forms.Button();
            findAll_B = new System.Windows.Forms.Button();
            label11 = new System.Windows.Forms.Label();
            panel8 = new System.Windows.Forms.Panel();
            plainText_RB = new System.Windows.Forms.RadioButton();
            ignoreCase_CKB = new System.Windows.Forms.CheckBox();
            extended_RB = new System.Windows.Forms.RadioButton();
            regex_RB = new System.Windows.Forms.RadioButton();
            matchWord_CKB = new System.Windows.Forms.CheckBox();
            groupBox4 = new System.Windows.Forms.GroupBox();
            searchResult_TV = new System.Windows.Forms.TreeView();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            workingDirectoryTotalFiles_L = new System.Windows.Forms.ToolStripStatusLabel();
            filteredFiles_L = new System.Windows.Forms.ToolStripStatusLabel();
            searchResult_L = new System.Windows.Forms.ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)maxFileSize_NUD).BeginInit();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            groupBox3.SuspendLayout();
            panel9.SuspendLayout();
            panel10.SuspendLayout();
            panel8.SuspendLayout();
            groupBox4.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // workingDirectory_TB
            // 
            workingDirectory_TB.BackColor = System.Drawing.Color.Black;
            workingDirectory_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            workingDirectory_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            workingDirectory_TB.ForeColor = System.Drawing.Color.White;
            workingDirectory_TB.Location = new System.Drawing.Point(202, 0);
            workingDirectory_TB.Name = "workingDirectory_TB";
            workingDirectory_TB.Size = new System.Drawing.Size(376, 26);
            workingDirectory_TB.TabIndex = 10;
            // 
            // label2
            // 
            label2.Dock = System.Windows.Forms.DockStyle.Left;
            label2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label2.Location = new System.Drawing.Point(0, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(202, 26);
            label2.TabIndex = 11;
            label2.Text = "Working directory :";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // browse_B
            // 
            browse_B.Dock = System.Windows.Forms.DockStyle.Right;
            browse_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            browse_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            browse_B.Location = new System.Drawing.Point(578, 0);
            browse_B.Name = "browse_B";
            browse_B.Size = new System.Drawing.Size(87, 26);
            browse_B.TabIndex = 20;
            browse_B.Text = "Browse";
            browse_B.UseVisualStyleBackColor = true;
            // 
            // maxFileSize_NUD
            // 
            maxFileSize_NUD.BackColor = System.Drawing.Color.Black;
            maxFileSize_NUD.Dock = System.Windows.Forms.DockStyle.Right;
            maxFileSize_NUD.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            maxFileSize_NUD.ForeColor = System.Drawing.Color.White;
            maxFileSize_NUD.Location = new System.Drawing.Point(884, 0);
            maxFileSize_NUD.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            maxFileSize_NUD.Name = "maxFileSize_NUD";
            maxFileSize_NUD.Size = new System.Drawing.Size(116, 26);
            maxFileSize_NUD.TabIndex = 30;
            maxFileSize_NUD.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // label1
            // 
            label1.Dock = System.Windows.Forms.DockStyle.Right;
            label1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label1.Location = new System.Drawing.Point(665, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(219, 26);
            label1.TabIndex = 17;
            label1.Text = " Max file size (kb) :";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = System.Drawing.Color.Black;
            menuStrip1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { contextToolStripMenuItem });
            menuStrip1.Location = new System.Drawing.Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(1000, 26);
            menuStrip1.TabIndex = 42;
            menuStrip1.Text = "menuStrip1";
            // 
            // contextToolStripMenuItem
            // 
            contextToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem });
            contextToolStripMenuItem.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            contextToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            contextToolStripMenuItem.Name = "contextToolStripMenuItem";
            contextToolStripMenuItem.Size = new System.Drawing.Size(90, 22);
            contextToolStripMenuItem.Text = "Context";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.BackColor = System.Drawing.Color.Black;
            openToolStripMenuItem.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            openToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            openToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += _openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.BackColor = System.Drawing.Color.Black;
            saveToolStripMenuItem.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            saveToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            saveToolStripMenuItem.Size = new System.Drawing.Size(184, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += _saveToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = System.Drawing.Color.Black;
            groupBox1.Controls.Add(panel4);
            groupBox1.Controls.Add(panel3);
            groupBox1.Controls.Add(panel2);
            groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            groupBox1.ForeColor = System.Drawing.Color.White;
            groupBox1.Location = new System.Drawing.Point(0, 154);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(1000, 102);
            groupBox1.TabIndex = 200;
            groupBox1.TabStop = false;
            groupBox1.Text = "Exclude filters | Pipe separated";
            // 
            // panel4
            // 
            panel4.Controls.Add(excludeFileExtension_TB);
            panel4.Controls.Add(clearExcludeFileExtension_B);
            panel4.Controls.Add(showExtentionsExclusion_B);
            panel4.Controls.Add(label5);
            panel4.Dock = System.Windows.Forms.DockStyle.Top;
            panel4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel4.Location = new System.Drawing.Point(3, 74);
            panel4.Name = "panel4";
            panel4.Size = new System.Drawing.Size(994, 26);
            panel4.TabIndex = 48;
            // 
            // excludeFileExtension_TB
            // 
            excludeFileExtension_TB.BackColor = System.Drawing.Color.Black;
            excludeFileExtension_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            excludeFileExtension_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            excludeFileExtension_TB.ForeColor = System.Drawing.Color.White;
            excludeFileExtension_TB.Location = new System.Drawing.Point(258, 0);
            excludeFileExtension_TB.Name = "excludeFileExtension_TB";
            excludeFileExtension_TB.Size = new System.Drawing.Size(518, 26);
            excludeFileExtension_TB.TabIndex = 60;
            // 
            // clearExcludeFileExtension_B
            // 
            clearExcludeFileExtension_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearExcludeFileExtension_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearExcludeFileExtension_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearExcludeFileExtension_B.Location = new System.Drawing.Point(232, 0);
            clearExcludeFileExtension_B.Name = "clearExcludeFileExtension_B";
            clearExcludeFileExtension_B.Size = new System.Drawing.Size(26, 26);
            clearExcludeFileExtension_B.TabIndex = 50;
            clearExcludeFileExtension_B.Text = "X";
            clearExcludeFileExtension_B.UseVisualStyleBackColor = true;
            // 
            // showExtentionsExclusion_B
            // 
            showExtentionsExclusion_B.Dock = System.Windows.Forms.DockStyle.Right;
            showExtentionsExclusion_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            showExtentionsExclusion_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            showExtentionsExclusion_B.Location = new System.Drawing.Point(776, 0);
            showExtentionsExclusion_B.Name = "showExtentionsExclusion_B";
            showExtentionsExclusion_B.Size = new System.Drawing.Size(218, 26);
            showExtentionsExclusion_B.TabIndex = 70;
            showExtentionsExclusion_B.Text = "Show all extentions";
            showExtentionsExclusion_B.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.Dock = System.Windows.Forms.DockStyle.Left;
            label5.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label5.Location = new System.Drawing.Point(0, 0);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(232, 26);
            label5.TabIndex = 11;
            label5.Text = "Exclude File Extension";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.Controls.Add(excludeFileName_TB);
            panel3.Controls.Add(clearExcludeFileName_B);
            panel3.Controls.Add(label4);
            panel3.Dock = System.Windows.Forms.DockStyle.Top;
            panel3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel3.Location = new System.Drawing.Point(3, 48);
            panel3.Name = "panel3";
            panel3.Size = new System.Drawing.Size(994, 26);
            panel3.TabIndex = 47;
            // 
            // excludeFileName_TB
            // 
            excludeFileName_TB.BackColor = System.Drawing.Color.Black;
            excludeFileName_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            excludeFileName_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            excludeFileName_TB.ForeColor = System.Drawing.Color.White;
            excludeFileName_TB.Location = new System.Drawing.Point(258, 0);
            excludeFileName_TB.Name = "excludeFileName_TB";
            excludeFileName_TB.Size = new System.Drawing.Size(736, 26);
            excludeFileName_TB.TabIndex = 40;
            // 
            // clearExcludeFileName_B
            // 
            clearExcludeFileName_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearExcludeFileName_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearExcludeFileName_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearExcludeFileName_B.Location = new System.Drawing.Point(232, 0);
            clearExcludeFileName_B.Name = "clearExcludeFileName_B";
            clearExcludeFileName_B.Size = new System.Drawing.Size(26, 26);
            clearExcludeFileName_B.TabIndex = 30;
            clearExcludeFileName_B.Text = "X";
            clearExcludeFileName_B.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.Dock = System.Windows.Forms.DockStyle.Left;
            label4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label4.Location = new System.Drawing.Point(0, 0);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(232, 26);
            label4.TabIndex = 11;
            label4.Text = "Exclude File Name";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            panel2.Controls.Add(excludeFileDirectory_TB);
            panel2.Controls.Add(clearExcludeFileDirectory_B);
            panel2.Controls.Add(label3);
            panel2.Dock = System.Windows.Forms.DockStyle.Top;
            panel2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel2.Location = new System.Drawing.Point(3, 22);
            panel2.Name = "panel2";
            panel2.Size = new System.Drawing.Size(994, 26);
            panel2.TabIndex = 45;
            // 
            // excludeFileDirectory_TB
            // 
            excludeFileDirectory_TB.BackColor = System.Drawing.Color.Black;
            excludeFileDirectory_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            excludeFileDirectory_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            excludeFileDirectory_TB.ForeColor = System.Drawing.Color.White;
            excludeFileDirectory_TB.Location = new System.Drawing.Point(258, 0);
            excludeFileDirectory_TB.Name = "excludeFileDirectory_TB";
            excludeFileDirectory_TB.Size = new System.Drawing.Size(736, 26);
            excludeFileDirectory_TB.TabIndex = 20;
            // 
            // clearExcludeFileDirectory_B
            // 
            clearExcludeFileDirectory_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearExcludeFileDirectory_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearExcludeFileDirectory_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearExcludeFileDirectory_B.Location = new System.Drawing.Point(232, 0);
            clearExcludeFileDirectory_B.Name = "clearExcludeFileDirectory_B";
            clearExcludeFileDirectory_B.Size = new System.Drawing.Size(26, 26);
            clearExcludeFileDirectory_B.TabIndex = 10;
            clearExcludeFileDirectory_B.Text = "X";
            clearExcludeFileDirectory_B.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.Dock = System.Windows.Forms.DockStyle.Left;
            label3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label3.Location = new System.Drawing.Point(0, 0);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(232, 26);
            label3.TabIndex = 11;
            label3.Text = "Exclude File Directory";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            panel1.Controls.Add(workingDirectory_TB);
            panel1.Controls.Add(browse_B);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(maxFileSize_NUD);
            panel1.Dock = System.Windows.Forms.DockStyle.Top;
            panel1.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel1.Location = new System.Drawing.Point(0, 26);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(1000, 26);
            panel1.TabIndex = 44;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = System.Drawing.Color.Black;
            groupBox2.Controls.Add(panel5);
            groupBox2.Controls.Add(panel6);
            groupBox2.Controls.Add(panel7);
            groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox2.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            groupBox2.ForeColor = System.Drawing.Color.White;
            groupBox2.Location = new System.Drawing.Point(0, 52);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new System.Drawing.Size(1000, 102);
            groupBox2.TabIndex = 100;
            groupBox2.TabStop = false;
            groupBox2.Text = "Include filters | Pipe separated";
            // 
            // panel5
            // 
            panel5.Controls.Add(includeFileExtension_TB);
            panel5.Controls.Add(clearIncludeFileExtension_B);
            panel5.Controls.Add(showExtentionsInclusion_B);
            panel5.Controls.Add(label6);
            panel5.Dock = System.Windows.Forms.DockStyle.Top;
            panel5.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel5.Location = new System.Drawing.Point(3, 74);
            panel5.Name = "panel5";
            panel5.Size = new System.Drawing.Size(994, 26);
            panel5.TabIndex = 48;
            // 
            // includeFileExtension_TB
            // 
            includeFileExtension_TB.BackColor = System.Drawing.Color.Black;
            includeFileExtension_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            includeFileExtension_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            includeFileExtension_TB.ForeColor = System.Drawing.Color.White;
            includeFileExtension_TB.Location = new System.Drawing.Point(258, 0);
            includeFileExtension_TB.Name = "includeFileExtension_TB";
            includeFileExtension_TB.Size = new System.Drawing.Size(518, 26);
            includeFileExtension_TB.TabIndex = 60;
            // 
            // clearIncludeFileExtension_B
            // 
            clearIncludeFileExtension_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearIncludeFileExtension_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearIncludeFileExtension_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearIncludeFileExtension_B.Location = new System.Drawing.Point(232, 0);
            clearIncludeFileExtension_B.Name = "clearIncludeFileExtension_B";
            clearIncludeFileExtension_B.Size = new System.Drawing.Size(26, 26);
            clearIncludeFileExtension_B.TabIndex = 50;
            clearIncludeFileExtension_B.Text = "X";
            clearIncludeFileExtension_B.UseVisualStyleBackColor = true;
            // 
            // showExtentionsInclusion_B
            // 
            showExtentionsInclusion_B.Dock = System.Windows.Forms.DockStyle.Right;
            showExtentionsInclusion_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            showExtentionsInclusion_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            showExtentionsInclusion_B.Location = new System.Drawing.Point(776, 0);
            showExtentionsInclusion_B.Name = "showExtentionsInclusion_B";
            showExtentionsInclusion_B.Size = new System.Drawing.Size(218, 26);
            showExtentionsInclusion_B.TabIndex = 70;
            showExtentionsInclusion_B.Text = "Show all extentions";
            showExtentionsInclusion_B.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.Dock = System.Windows.Forms.DockStyle.Left;
            label6.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label6.Location = new System.Drawing.Point(0, 0);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(232, 26);
            label6.TabIndex = 11;
            label6.Text = "Include File Extension";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel6
            // 
            panel6.Controls.Add(includeFileName_TB);
            panel6.Controls.Add(clearIncludeFileName_B);
            panel6.Controls.Add(label7);
            panel6.Dock = System.Windows.Forms.DockStyle.Top;
            panel6.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel6.Location = new System.Drawing.Point(3, 48);
            panel6.Name = "panel6";
            panel6.Size = new System.Drawing.Size(994, 26);
            panel6.TabIndex = 47;
            // 
            // includeFileName_TB
            // 
            includeFileName_TB.BackColor = System.Drawing.Color.Black;
            includeFileName_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            includeFileName_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            includeFileName_TB.ForeColor = System.Drawing.Color.White;
            includeFileName_TB.Location = new System.Drawing.Point(258, 0);
            includeFileName_TB.Name = "includeFileName_TB";
            includeFileName_TB.Size = new System.Drawing.Size(736, 26);
            includeFileName_TB.TabIndex = 40;
            // 
            // clearIncludeFileName_B
            // 
            clearIncludeFileName_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearIncludeFileName_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearIncludeFileName_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearIncludeFileName_B.Location = new System.Drawing.Point(232, 0);
            clearIncludeFileName_B.Name = "clearIncludeFileName_B";
            clearIncludeFileName_B.Size = new System.Drawing.Size(26, 26);
            clearIncludeFileName_B.TabIndex = 30;
            clearIncludeFileName_B.Text = "X";
            clearIncludeFileName_B.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.Dock = System.Windows.Forms.DockStyle.Left;
            label7.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label7.Location = new System.Drawing.Point(0, 0);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(232, 26);
            label7.TabIndex = 11;
            label7.Text = "Include File Name";
            label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel7
            // 
            panel7.Controls.Add(includeFileDirectory_TB);
            panel7.Controls.Add(clearIncludeFileDirectory_B);
            panel7.Controls.Add(label8);
            panel7.Dock = System.Windows.Forms.DockStyle.Top;
            panel7.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel7.Location = new System.Drawing.Point(3, 22);
            panel7.Name = "panel7";
            panel7.Size = new System.Drawing.Size(994, 26);
            panel7.TabIndex = 45;
            // 
            // includeFileDirectory_TB
            // 
            includeFileDirectory_TB.BackColor = System.Drawing.Color.Black;
            includeFileDirectory_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            includeFileDirectory_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            includeFileDirectory_TB.ForeColor = System.Drawing.Color.White;
            includeFileDirectory_TB.Location = new System.Drawing.Point(258, 0);
            includeFileDirectory_TB.Name = "includeFileDirectory_TB";
            includeFileDirectory_TB.Size = new System.Drawing.Size(736, 26);
            includeFileDirectory_TB.TabIndex = 20;
            // 
            // clearIncludeFileDirectory_B
            // 
            clearIncludeFileDirectory_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearIncludeFileDirectory_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearIncludeFileDirectory_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearIncludeFileDirectory_B.Location = new System.Drawing.Point(232, 0);
            clearIncludeFileDirectory_B.Name = "clearIncludeFileDirectory_B";
            clearIncludeFileDirectory_B.Size = new System.Drawing.Size(26, 26);
            clearIncludeFileDirectory_B.TabIndex = 10;
            clearIncludeFileDirectory_B.Text = "X";
            clearIncludeFileDirectory_B.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.Dock = System.Windows.Forms.DockStyle.Left;
            label8.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label8.Location = new System.Drawing.Point(0, 0);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(232, 26);
            label8.TabIndex = 11;
            label8.Text = "Include File Directory";
            label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = System.Drawing.Color.Black;
            groupBox3.Controls.Add(panel9);
            groupBox3.Controls.Add(panel10);
            groupBox3.Controls.Add(panel8);
            groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            groupBox3.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            groupBox3.ForeColor = System.Drawing.Color.White;
            groupBox3.Location = new System.Drawing.Point(0, 256);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new System.Drawing.Size(1000, 102);
            groupBox3.TabIndex = 300;
            groupBox3.TabStop = false;
            groupBox3.Text = "Content";
            // 
            // panel9
            // 
            panel9.Controls.Add(replaceBy_TB);
            panel9.Controls.Add(clearReplaceBy_B);
            panel9.Controls.Add(replaceAll_B);
            panel9.Controls.Add(label10);
            panel9.Dock = System.Windows.Forms.DockStyle.Top;
            panel9.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel9.Location = new System.Drawing.Point(3, 74);
            panel9.Name = "panel9";
            panel9.Size = new System.Drawing.Size(994, 26);
            panel9.TabIndex = 54;
            // 
            // replaceBy_TB
            // 
            replaceBy_TB.BackColor = System.Drawing.Color.Black;
            replaceBy_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            replaceBy_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            replaceBy_TB.ForeColor = System.Drawing.Color.White;
            replaceBy_TB.Location = new System.Drawing.Point(178, 0);
            replaceBy_TB.Name = "replaceBy_TB";
            replaceBy_TB.Size = new System.Drawing.Size(683, 26);
            replaceBy_TB.TabIndex = 80;
            // 
            // clearReplaceBy_B
            // 
            clearReplaceBy_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearReplaceBy_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearReplaceBy_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearReplaceBy_B.Location = new System.Drawing.Point(152, 0);
            clearReplaceBy_B.Name = "clearReplaceBy_B";
            clearReplaceBy_B.Size = new System.Drawing.Size(26, 26);
            clearReplaceBy_B.TabIndex = 70;
            clearReplaceBy_B.Text = "X";
            clearReplaceBy_B.UseVisualStyleBackColor = true;
            // 
            // replaceAll_B
            // 
            replaceAll_B.Dock = System.Windows.Forms.DockStyle.Right;
            replaceAll_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            replaceAll_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            replaceAll_B.Location = new System.Drawing.Point(861, 0);
            replaceAll_B.Name = "replaceAll_B";
            replaceAll_B.Size = new System.Drawing.Size(133, 26);
            replaceAll_B.TabIndex = 90;
            replaceAll_B.Text = "Replace All";
            replaceAll_B.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.Dock = System.Windows.Forms.DockStyle.Left;
            label10.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label10.Location = new System.Drawing.Point(0, 0);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(152, 26);
            label10.TabIndex = 11;
            label10.Text = "Replace by";
            label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel10
            // 
            panel10.Controls.Add(searchPattern_TB);
            panel10.Controls.Add(clearSearchPattern_B);
            panel10.Controls.Add(findAll_B);
            panel10.Controls.Add(label11);
            panel10.Dock = System.Windows.Forms.DockStyle.Top;
            panel10.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel10.Location = new System.Drawing.Point(3, 48);
            panel10.Name = "panel10";
            panel10.Size = new System.Drawing.Size(994, 26);
            panel10.TabIndex = 45;
            // 
            // searchPattern_TB
            // 
            searchPattern_TB.BackColor = System.Drawing.Color.Black;
            searchPattern_TB.Dock = System.Windows.Forms.DockStyle.Fill;
            searchPattern_TB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            searchPattern_TB.ForeColor = System.Drawing.Color.White;
            searchPattern_TB.Location = new System.Drawing.Point(178, 0);
            searchPattern_TB.Name = "searchPattern_TB";
            searchPattern_TB.Size = new System.Drawing.Size(683, 26);
            searchPattern_TB.TabIndex = 50;
            // 
            // clearSearchPattern_B
            // 
            clearSearchPattern_B.Dock = System.Windows.Forms.DockStyle.Left;
            clearSearchPattern_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            clearSearchPattern_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            clearSearchPattern_B.Location = new System.Drawing.Point(152, 0);
            clearSearchPattern_B.Name = "clearSearchPattern_B";
            clearSearchPattern_B.Size = new System.Drawing.Size(26, 26);
            clearSearchPattern_B.TabIndex = 40;
            clearSearchPattern_B.Text = "X";
            clearSearchPattern_B.UseVisualStyleBackColor = true;
            // 
            // findAll_B
            // 
            findAll_B.Dock = System.Windows.Forms.DockStyle.Right;
            findAll_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            findAll_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            findAll_B.Location = new System.Drawing.Point(861, 0);
            findAll_B.Name = "findAll_B";
            findAll_B.Size = new System.Drawing.Size(133, 26);
            findAll_B.TabIndex = 60;
            findAll_B.Text = "Find All";
            findAll_B.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.Dock = System.Windows.Forms.DockStyle.Left;
            label11.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            label11.Location = new System.Drawing.Point(0, 0);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(152, 26);
            label11.TabIndex = 11;
            label11.Text = "Search pattern";
            label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel8
            // 
            panel8.Controls.Add(plainText_RB);
            panel8.Controls.Add(ignoreCase_CKB);
            panel8.Controls.Add(extended_RB);
            panel8.Controls.Add(regex_RB);
            panel8.Controls.Add(matchWord_CKB);
            panel8.Dock = System.Windows.Forms.DockStyle.Top;
            panel8.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            panel8.Location = new System.Drawing.Point(3, 22);
            panel8.Name = "panel8";
            panel8.Size = new System.Drawing.Size(994, 26);
            panel8.TabIndex = 10;
            // 
            // plainText_RB
            // 
            plainText_RB.AutoSize = true;
            plainText_RB.Checked = true;
            plainText_RB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            plainText_RB.Location = new System.Drawing.Point(152, 4);
            plainText_RB.Name = "plainText_RB";
            plainText_RB.Size = new System.Drawing.Size(126, 22);
            plainText_RB.TabIndex = 10;
            plainText_RB.TabStop = true;
            plainText_RB.Text = "Plain text";
            plainText_RB.UseVisualStyleBackColor = true;
            // 
            // ignoreCase_CKB
            // 
            ignoreCase_CKB.AutoSize = true;
            ignoreCase_CKB.Checked = true;
            ignoreCase_CKB.CheckState = System.Windows.Forms.CheckState.Checked;
            ignoreCase_CKB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            ignoreCase_CKB.Location = new System.Drawing.Point(608, 6);
            ignoreCase_CKB.Name = "ignoreCase_CKB";
            ignoreCase_CKB.Size = new System.Drawing.Size(137, 22);
            ignoreCase_CKB.TabIndex = 20;
            ignoreCase_CKB.Text = "Ignore Case";
            ignoreCase_CKB.UseVisualStyleBackColor = true;
            // 
            // extended_RB
            // 
            extended_RB.AutoSize = true;
            extended_RB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            extended_RB.Location = new System.Drawing.Point(284, 5);
            extended_RB.Name = "extended_RB";
            extended_RB.Size = new System.Drawing.Size(106, 22);
            extended_RB.TabIndex = 11;
            extended_RB.Text = "Extended";
            extended_RB.UseVisualStyleBackColor = true;
            // 
            // regex_RB
            // 
            regex_RB.AutoSize = true;
            regex_RB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            regex_RB.Location = new System.Drawing.Point(396, 5);
            regex_RB.Name = "regex_RB";
            regex_RB.Size = new System.Drawing.Size(206, 22);
            regex_RB.TabIndex = 12;
            regex_RB.Text = "Regular Expression";
            regex_RB.UseVisualStyleBackColor = true;
            // 
            // matchWord_CKB
            // 
            matchWord_CKB.AutoSize = true;
            matchWord_CKB.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            matchWord_CKB.Location = new System.Drawing.Point(751, 6);
            matchWord_CKB.Name = "matchWord_CKB";
            matchWord_CKB.Size = new System.Drawing.Size(127, 22);
            matchWord_CKB.TabIndex = 30;
            matchWord_CKB.Text = "Match word";
            matchWord_CKB.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(searchResult_TV);
            groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            groupBox4.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            groupBox4.ForeColor = System.Drawing.Color.White;
            groupBox4.Location = new System.Drawing.Point(0, 358);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new System.Drawing.Size(1000, 220);
            groupBox4.TabIndex = 400;
            groupBox4.TabStop = false;
            groupBox4.Text = "Search result";
            // 
            // searchResult_TV
            // 
            searchResult_TV.BackColor = System.Drawing.Color.Black;
            searchResult_TV.Dock = System.Windows.Forms.DockStyle.Fill;
            searchResult_TV.ForeColor = System.Drawing.Color.White;
            searchResult_TV.LineColor = System.Drawing.Color.Gray;
            searchResult_TV.Location = new System.Drawing.Point(3, 22);
            searchResult_TV.Name = "searchResult_TV";
            searchResult_TV.Size = new System.Drawing.Size(994, 195);
            searchResult_TV.TabIndex = 10;
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = System.Drawing.Color.Black;
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { workingDirectoryTotalFiles_L, filteredFiles_L, searchResult_L });
            statusStrip1.Location = new System.Drawing.Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1000, 22);
            statusStrip1.SizingGrip = false;
            statusStrip1.TabIndex = 51;
            statusStrip1.Text = "statusStrip1";
            // 
            // workingDirectoryTotalFiles_L
            // 
            workingDirectoryTotalFiles_L.Name = "workingDirectoryTotalFiles_L";
            workingDirectoryTotalFiles_L.Size = new System.Drawing.Size(162, 17);
            workingDirectoryTotalFiles_L.Text = "Working directory total files : ";
            // 
            // filteredFiles_L
            // 
            filteredFiles_L.Name = "filteredFiles_L";
            filteredFiles_L.Size = new System.Drawing.Size(76, 17);
            filteredFiles_L.Text = "Filtered files :";
            // 
            // searchResult_L
            // 
            searchResult_L.Name = "searchResult_L";
            searchResult_L.Size = new System.Drawing.Size(80, 17);
            searchResult_L.Text = "Search result :";
            // 
            // MainControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Black;
            Controls.Add(groupBox4);
            Controls.Add(statusStrip1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            ForeColor = System.Drawing.Color.White;
            MinimumSize = new System.Drawing.Size(1000, 600);
            Name = "MainControl";
            Size = new System.Drawing.Size(1000, 600);
            ((System.ComponentModel.ISupportInitialize)maxFileSize_NUD).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            groupBox3.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            groupBox4.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox workingDirectory_TB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button browse_B;
        private System.Windows.Forms.NumericUpDown maxFileSize_NUD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem contextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox excludeFileName_TB;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox excludeFileDirectory_TB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TextBox excludeFileExtension_TB;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TextBox includeFileExtension_TB;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.TextBox includeFileName_TB;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.TextBox includeFileDirectory_TB;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.TextBox searchPattern_TB;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox matchWord_CKB;
        private System.Windows.Forms.RadioButton regex_RB;
        private System.Windows.Forms.RadioButton extended_RB;
        private System.Windows.Forms.CheckBox ignoreCase_CKB;
        private System.Windows.Forms.RadioButton plainText_RB;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Button findAll_B;
        private System.Windows.Forms.Button replaceAll_B;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.TextBox replaceBy_TB;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button showExtentionsExclusion_B;
        private System.Windows.Forms.Button showExtentionsInclusion_B;
        private System.Windows.Forms.TreeView searchResult_TV;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel workingDirectoryTotalFiles_L;
        private System.Windows.Forms.ToolStripStatusLabel filteredFiles_L;
        private System.Windows.Forms.ToolStripStatusLabel searchResult_L;
        private System.Windows.Forms.Button clearIncludeFileExtension_B;
        private System.Windows.Forms.Button clearExcludeFileExtension_B;
        private System.Windows.Forms.Button clearExcludeFileName_B;
        private System.Windows.Forms.Button clearExcludeFileDirectory_B;
        private System.Windows.Forms.Button clearIncludeFileName_B;
        private System.Windows.Forms.Button clearIncludeFileDirectory_B;
        private System.Windows.Forms.Button clearReplaceBy_B;
        private System.Windows.Forms.Button clearSearchPattern_B;
    }
}
