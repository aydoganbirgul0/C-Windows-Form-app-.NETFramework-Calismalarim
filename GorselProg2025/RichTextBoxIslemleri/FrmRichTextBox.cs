using System.IO;
using System.Windows.Forms;
using System;

namespace GorselProg2025.RichTextBoxIslemleri
{
    public partial class FrmRichTextBox : Form
    {
        public FrmRichTextBox()
        {
            InitializeComponent();
        }

        private void FrmRichTextBox_Load(object sender, EventArgs e)
        {
            
        }

        private void BtnFontDialog_Click_1(object sender, EventArgs e)
        {
            DialogResult Cevap = fontDialog1.ShowDialog();
            if (Cevap == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
            }
        }

        private void BtnColorDialog_Click_1(object sender, EventArgs e)
        {
            DialogResult Cevap = colorDialog1.ShowDialog();
            if (Cevap == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog1.Color;
            }
        }

        private void BtnSave_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex >= 0)
            {
                string Yol = Directory.GetParent(Application.StartupPath).Parent.FullName +
                    @"\RichTextBoxIslemleri";
                if (comboBox1.SelectedItem.ToString() == ".rtf")
                {
                    richTextBox1.SaveFile(Yol + @"\Deneme" + comboBox1.SelectedItem);
                }
                else
                {
                    richTextBox1.SaveFile(Yol + @"\Deneme" + comboBox1.SelectedItem, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Kayıt Başarılı...");
            }
            else
            {
                MessageBox.Show("Lütfen dosya türünü seçiniz...");
            }

        }
    }
}