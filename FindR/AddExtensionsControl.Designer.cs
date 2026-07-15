namespace Upsilon.Apps.Tools.FindR
{
    partial class AddExtensionsControl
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
            insert_B = new System.Windows.Forms.Button();
            extensions_CLB = new System.Windows.Forms.CheckedListBox();
            uncheckAll_B = new System.Windows.Forms.Button();
            checkAll_B = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // insert_B
            // 
            insert_B.DialogResult = System.Windows.Forms.DialogResult.OK;
            insert_B.Dock = System.Windows.Forms.DockStyle.Bottom;
            insert_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            insert_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            insert_B.Location = new System.Drawing.Point(0, 274);
            insert_B.Name = "insert_B";
            insert_B.Size = new System.Drawing.Size(150, 26);
            insert_B.TabIndex = 21;
            insert_B.Text = "Insert";
            insert_B.UseVisualStyleBackColor = true;
            // 
            // extensions_CLB
            // 
            extensions_CLB.BackColor = System.Drawing.Color.Black;
            extensions_CLB.CheckOnClick = true;
            extensions_CLB.Dock = System.Windows.Forms.DockStyle.Fill;
            extensions_CLB.ForeColor = System.Drawing.Color.White;
            extensions_CLB.FormattingEnabled = true;
            extensions_CLB.Location = new System.Drawing.Point(0, 0);
            extensions_CLB.Name = "extensions_CLB";
            extensions_CLB.Size = new System.Drawing.Size(150, 222);
            extensions_CLB.TabIndex = 22;
            // 
            // uncheckAll_B
            // 
            uncheckAll_B.Dock = System.Windows.Forms.DockStyle.Bottom;
            uncheckAll_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            uncheckAll_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            uncheckAll_B.Location = new System.Drawing.Point(0, 248);
            uncheckAll_B.Name = "uncheckAll_B";
            uncheckAll_B.Size = new System.Drawing.Size(150, 26);
            uncheckAll_B.TabIndex = 23;
            uncheckAll_B.Text = "Uncheck all";
            uncheckAll_B.UseVisualStyleBackColor = true;
            // 
            // checkAll_B
            // 
            checkAll_B.Dock = System.Windows.Forms.DockStyle.Bottom;
            checkAll_B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            checkAll_B.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            checkAll_B.Location = new System.Drawing.Point(0, 222);
            checkAll_B.Name = "checkAll_B";
            checkAll_B.Size = new System.Drawing.Size(150, 26);
            checkAll_B.TabIndex = 24;
            checkAll_B.Text = "Check all";
            checkAll_B.UseVisualStyleBackColor = true;
            // 
            // AddExtensionsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Black;
            Controls.Add(extensions_CLB);
            Controls.Add(checkAll_B);
            Controls.Add(uncheckAll_B);
            Controls.Add(insert_B);
            ForeColor = System.Drawing.Color.White;
            MaximumSize = new System.Drawing.Size(150, 300);
            MinimumSize = new System.Drawing.Size(150, 300);
            Name = "AddExtensionsControl";
            Size = new System.Drawing.Size(150, 300);
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button insert_B;
        private System.Windows.Forms.CheckedListBox extensions_CLB;
        private System.Windows.Forms.Button uncheckAll_B;
        private System.Windows.Forms.Button checkAll_B;
    }
}
