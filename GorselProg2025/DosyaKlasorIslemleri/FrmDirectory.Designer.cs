namespace GorselProg2025.DosyaKlasorIslemleri
{
    partial class FrmDirectory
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtnKlasorAdiDegistir = new System.Windows.Forms.Button();
            this.BtnKlasorSil = new System.Windows.Forms.Button();
            this.BtnKlasorOlustur = new System.Windows.Forms.Button();
            this.TxtKlasorAdi = new System.Windows.Forms.TextBox();
            this.LstBoxKlasorBilgi = new System.Windows.Forms.ListBox();
            this.LstBoxKlasorler = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnKlasorAdiDegistir);
            this.groupBox1.Controls.Add(this.BtnKlasorSil);
            this.groupBox1.Controls.Add(this.BtnKlasorOlustur);
            this.groupBox1.Controls.Add(this.TxtKlasorAdi);
            this.groupBox1.Controls.Add(this.LstBoxKlasorBilgi);
            this.groupBox1.Controls.Add(this.LstBoxKlasorler);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1102, 512);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Klasör İşlemleri";
            // 
            // BtnKlasorAdiDegistir
            // 
            this.BtnKlasorAdiDegistir.Location = new System.Drawing.Point(291, 405);
            this.BtnKlasorAdiDegistir.Name = "BtnKlasorAdiDegistir";
            this.BtnKlasorAdiDegistir.Size = new System.Drawing.Size(137, 44);
            this.BtnKlasorAdiDegistir.TabIndex = 5;
            this.BtnKlasorAdiDegistir.Text = "Klasör Adı Değiştir";
            this.BtnKlasorAdiDegistir.UseVisualStyleBackColor = true;
            // 
            // BtnKlasorSil
            // 
            this.BtnKlasorSil.Location = new System.Drawing.Point(291, 324);
            this.BtnKlasorSil.Name = "BtnKlasorSil";
            this.BtnKlasorSil.Size = new System.Drawing.Size(137, 44);
            this.BtnKlasorSil.TabIndex = 4;
            this.BtnKlasorSil.Text = "Klasör Sil";
            this.BtnKlasorSil.UseVisualStyleBackColor = true;
            // 
            // BtnKlasorOlustur
            // 
            this.BtnKlasorOlustur.Location = new System.Drawing.Point(40, 377);
            this.BtnKlasorOlustur.Name = "BtnKlasorOlustur";
            this.BtnKlasorOlustur.Size = new System.Drawing.Size(137, 44);
            this.BtnKlasorOlustur.TabIndex = 3;
            this.BtnKlasorOlustur.Text = "Klasör Oluştur";
            this.BtnKlasorOlustur.UseVisualStyleBackColor = true;
            // 
            // TxtKlasorAdi
            // 
            this.TxtKlasorAdi.Location = new System.Drawing.Point(40, 293);
            this.TxtKlasorAdi.Name = "TxtKlasorAdi";
            this.TxtKlasorAdi.Size = new System.Drawing.Size(194, 22);
            this.TxtKlasorAdi.TabIndex = 2;
            // 
            // LstBoxKlasorBilgi
            // 
            this.LstBoxKlasorBilgi.FormattingEnabled = true;
            this.LstBoxKlasorBilgi.ItemHeight = 16;
            this.LstBoxKlasorBilgi.Location = new System.Drawing.Point(520, 30);
            this.LstBoxKlasorBilgi.Name = "LstBoxKlasorBilgi";
            this.LstBoxKlasorBilgi.Size = new System.Drawing.Size(545, 212);
            this.LstBoxKlasorBilgi.TabIndex = 1;
            // 
            // LstBoxKlasorler
            // 
            this.LstBoxKlasorler.FormattingEnabled = true;
            this.LstBoxKlasorler.ItemHeight = 16;
            this.LstBoxKlasorler.Location = new System.Drawing.Point(20, 30);
            this.LstBoxKlasorler.Name = "LstBoxKlasorler";
            this.LstBoxKlasorler.Size = new System.Drawing.Size(372, 212);
            this.LstBoxKlasorler.TabIndex = 0;
            // 
            // FrmDirectory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 552);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmDirectory";
            this.Text = "FrmDirectory";
            this.Load += new System.EventHandler(this.FrmDirectory_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button BtnKlasorAdiDegistir;
        private System.Windows.Forms.Button BtnKlasorSil;
        private System.Windows.Forms.Button BtnKlasorOlustur;
        private System.Windows.Forms.TextBox TxtKlasorAdi;
        private System.Windows.Forms.ListBox LstBoxKlasorBilgi;
        private System.Windows.Forms.ListBox LstBoxKlasorler;
    }
}