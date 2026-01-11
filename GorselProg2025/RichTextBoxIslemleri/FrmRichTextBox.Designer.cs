namespace GorselProg2025.RichTextBoxIslemleri
{
    partial class FrmRichTextBox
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
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnColorDialog = new System.Windows.Forms.Button();
            this.BtnFontDialog = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.SuspendLayout();
            // 
            // BtnSave
            // 
            this.BtnSave.Location = new System.Drawing.Point(412, 341);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(75, 23);
            this.BtnSave.TabIndex = 9;
            this.BtnSave.Text = "Kaydet";
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click_1);
            // 
            // BtnColorDialog
            // 
            this.BtnColorDialog.Location = new System.Drawing.Point(283, 357);
            this.BtnColorDialog.Name = "BtnColorDialog";
            this.BtnColorDialog.Size = new System.Drawing.Size(75, 23);
            this.BtnColorDialog.TabIndex = 8;
            this.BtnColorDialog.Text = "Renk";
            this.BtnColorDialog.UseVisualStyleBackColor = true;
            this.BtnColorDialog.Click += new System.EventHandler(this.BtnColorDialog_Click_1);
            // 
            // BtnFontDialog
            // 
            this.BtnFontDialog.Location = new System.Drawing.Point(258, 287);
            this.BtnFontDialog.Name = "BtnFontDialog";
            this.BtnFontDialog.Size = new System.Drawing.Size(75, 23);
            this.BtnFontDialog.TabIndex = 7;
            this.BtnFontDialog.Text = "Font";
            this.BtnFontDialog.UseVisualStyleBackColor = true;
            this.BtnFontDialog.Click += new System.EventHandler(this.BtnFontDialog_Click_1);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(437, 275);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 24);
            this.comboBox1.TabIndex = 6;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(242, 71);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(316, 144);
            this.richTextBox1.TabIndex = 5;
            this.richTextBox1.Text = "";
            // 
            // FrmRichTextBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.BtnColorDialog);
            this.Controls.Add(this.BtnFontDialog);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.richTextBox1);
            this.Name = "FrmRichTextBox";
            this.Text = "FrmRichTextBox";
            this.Load += new System.EventHandler(this.FrmRichTextBox_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnColorDialog;
        private System.Windows.Forms.Button BtnFontDialog;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}