using System;
using System.IO;
using System.Windows.Forms;

namespace GorselProg2025.DosyaKlasorIslemleri
{
    public partial class FrmDirectoryInfo : Form
    {
        public FrmDirectoryInfo()
        {
            InitializeComponent();
        }

        string Yol = Directory.GetParent(Application.StartupPath).
        Parent.FullName + "\\DosyaKlasorIslemleri\\Klasorler";
        private void FrmDirectoryInfo_Load(object sender, EventArgs e)
        {
            DirectoryInfo KlasorlerBilgi = new DirectoryInfo(Yol);
            DirectoryInfo[] Klasorler = KlasorlerBilgi.GetDirectories();
            foreach (var Klasor in Klasorler)
            {
                LstBoxKlasorler.Items.Add(Klasor.Name);
                //Klasörün oluşturulma tarihi ve mevcut klasörün ana klasörü
                listBox1.Items.Add(Klasor.CreationTime + " - " + Klasor.Parent);
            }
        }

        private void BtnAltKlasorOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtKlasorAdi.Text))
            {
                MessageBox.Show("Lütfen klasör adını yazınız.");
            }
            else
            {
                DirectoryInfo KlasorlerBilgi = new DirectoryInfo(Yol);
                //CreateSubDirectory() Metodu
                //Mevcut klasör altında klasör oluşturma işlemi için kullanılır.
                KlasorlerBilgi.CreateSubdirectory(TxtKlasorAdi.Text);

                //Klasorleri okuma
                DirectoryInfo[] Klasorler = KlasorlerBilgi.GetDirectories();
                listBox1.Items.Clear();
                LstBoxKlasorler.Items.Clear();

                foreach (var Klasor in Klasorler)
                {
                    LstBoxKlasorler.Items.Add(Klasor.Name);
                    //Klasörün oluşturulma tarihi ve mevcut klasörün ana klasörü
                    listBox1.Items.Add(Klasor.CreationTime + " - " + Klasor.Parent);
                }
            }
        }
    }
}
