using System.IO;
using System.Windows.Forms;
using System;

namespace GorselProg2025.DosyaKlasorIslemleri
{
    public partial class FrmStream : Form
    {
        public FrmStream()
        {
            InitializeComponent();
        }
        string Yol = Directory.GetParent(Application.StartupPath).Parent.FullName +
                    @"\DosyaKlasorIslemleri\Klasorler";
        private void FrmStream_Load(object sender, EventArgs e)
        {
            string[] Dosyalar = Directory.GetFiles(Yol);
            foreach (var Dosya in Dosyalar)
            {
                LstBoxDosyalar.Items.Add(Dosya);
            }
        }

        private void BtnDosyayaYaz_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtDosyaYazOku.Text))
            {
                MessageBox.Show("Lütfen dosyaya yazılacak yazıyı yazınız!");
            }
            else if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen dosyayı seçiniz!");
            }
            else
            {
                //StreamWriter Sınıfı dosyalara metin yazma işlemi için kullanılmaktadır.
                StreamWriter Sw = new StreamWriter(LstBoxDosyalar.SelectedItem.ToString());
                Sw.WriteLine(TxtDosyaYazOku.Text);
                //Kaydet ve dosyayı kapat
                Sw.Close();
                //Dosya bilgisini ramden temizle
                Sw.Dispose();
            }
        }

        private void BtnDosyadanOku_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen dosyayı seçiniz!");
            }
            else
            {
                //StreamReader Sınıfı belirtilen yolda bulunan dosyadan 
                //metin okuma işlemi için kullanılır.
                StreamReader Sr = new StreamReader(LstBoxDosyalar.SelectedItem.ToString());
                //ReadToEnd() Metodu, Dosyada bulunan tüm metni 
                //okuyarak string olarak geri çevirir.
                TxtDosyaYazOku.Text = Sr.ReadToEnd();
                //Dosyayı kapat
                Sr.Close();
                //Dosyayı ramden kaldır.
                Sr.Dispose();
            }
        }

        private void BtnMetinOku_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen dosyayı seçiniz!");
            }
            else
            {
                //StreamReader Sınıfı belirtilen yolda bulunan dosyadan 
                //metin okuma işlemi için kullanılır.
                StreamReader Sr = new StreamReader(LstBoxDosyalar.SelectedItem.ToString());
                //EndOfStream Özelliği, Metindeki tüm yazı okunana kadar True değerini çevirir.
                //Yoksa False değerini çevirir.
                while (!Sr.EndOfStream)
                {
                    //ReadLine Metodu
                    //Dosyadaki metinleri satır satır okuma işlemi yapar.
                    LstBoxMetinOkuma.Items.Add(Sr.ReadLine());
                }
                //Dosyayı kapat
                Sr.Close();
                //Dosyayı ramden kaldır.
                Sr.Dispose();
            }
        }
    }
}