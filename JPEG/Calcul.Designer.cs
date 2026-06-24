namespace JPEG
{
    partial class Calcul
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calcul));
            this.lSA = new System.Windows.Forms.Label();
            this.tSA = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lWA = new System.Windows.Forms.Label();
            this.tWA = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lWC = new System.Windows.Forms.Label();
            this.tWC = new System.Windows.Forms.TextBox();
            this.lSC = new System.Windows.Forms.Label();
            this.tSC = new System.Windows.Forms.TextBox();
            this.bOK = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lSA
            // 
            this.lSA.AutoSize = true;
            this.lSA.Location = new System.Drawing.Point(6, 28);
            this.lSA.Name = "lSA";
            this.lSA.Size = new System.Drawing.Size(40, 13);
            this.lSA.TabIndex = 0;
            this.lSA.Text = "Force :";
            // 
            // tSA
            // 
            this.tSA.Location = new System.Drawing.Point(99, 25);
            this.tSA.Name = "tSA";
            this.tSA.Size = new System.Drawing.Size(46, 20);
            this.tSA.TabIndex = 1;
            this.tSA.Text = "1";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lWA);
            this.groupBox1.Controls.Add(this.tWA);
            this.groupBox1.Controls.Add(this.lSA);
            this.groupBox1.Controls.Add(this.tSA);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(151, 79);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Lanceur";
            // 
            // lWA
            // 
            this.lWA.AutoSize = true;
            this.lWA.Location = new System.Drawing.Point(6, 54);
            this.lWA.Name = "lWA";
            this.lWA.Size = new System.Drawing.Size(49, 13);
            this.lWA.TabIndex = 2;
            this.lWA.Text = "Volonté :";
            // 
            // tWA
            // 
            this.tWA.Location = new System.Drawing.Point(99, 51);
            this.tWA.Name = "tWA";
            this.tWA.Size = new System.Drawing.Size(46, 20);
            this.tWA.TabIndex = 3;
            this.tWA.Text = "1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lWC);
            this.groupBox2.Controls.Add(this.tWC);
            this.groupBox2.Controls.Add(this.lSC);
            this.groupBox2.Controls.Add(this.tSC);
            this.groupBox2.Location = new System.Drawing.Point(169, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(151, 79);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cible";
            // 
            // lWC
            // 
            this.lWC.AutoSize = true;
            this.lWC.Location = new System.Drawing.Point(6, 54);
            this.lWC.Name = "lWC";
            this.lWC.Size = new System.Drawing.Size(49, 13);
            this.lWC.TabIndex = 2;
            this.lWC.Text = "Volonté :";
            // 
            // tWC
            // 
            this.tWC.Location = new System.Drawing.Point(99, 51);
            this.tWC.Name = "tWC";
            this.tWC.Size = new System.Drawing.Size(46, 20);
            this.tWC.TabIndex = 3;
            this.tWC.Text = "1";
            // 
            // lSC
            // 
            this.lSC.AutoSize = true;
            this.lSC.Location = new System.Drawing.Point(6, 28);
            this.lSC.Name = "lSC";
            this.lSC.Size = new System.Drawing.Size(65, 13);
            this.lSC.TabIndex = 0;
            this.lSC.Text = "Endurance :";
            // 
            // tSC
            // 
            this.tSC.Location = new System.Drawing.Point(99, 25);
            this.tSC.Name = "tSC";
            this.tSC.Size = new System.Drawing.Size(46, 20);
            this.tSC.TabIndex = 1;
            this.tSC.Text = "1";
            // 
            // bOK
            // 
            this.bOK.Location = new System.Drawing.Point(258, 97);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(62, 25);
            this.bOK.TabIndex = 5;
            this.bOK.Text = "Calculer";
            this.bOK.UseVisualStyleBackColor = true;
            // 
            // Calcul
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(332, 136);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Calcul";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calcul de dégats physique";
            this.TopMost = true;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lSA;
        private System.Windows.Forms.TextBox tSA;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lWA;
        private System.Windows.Forms.TextBox tWA;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lWC;
        private System.Windows.Forms.TextBox tWC;
        private System.Windows.Forms.Label lSC;
        private System.Windows.Forms.TextBox tSC;
        private System.Windows.Forms.Button bOK;
    }
}