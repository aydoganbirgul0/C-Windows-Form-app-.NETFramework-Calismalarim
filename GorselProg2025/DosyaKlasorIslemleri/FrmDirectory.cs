using System;
using System.IO;
using System.Windows.Forms;

namespace GorselProg2025.DosyaKlasorIslemleri
{
    public partial class FrmDirectory : Form
    {
        public FrmDirectory()
        {
            InitializeComponent();
        }

        string Yol = Directory.GetParent(Application.StartupPath).Parent.FullName;
        //string Yol = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.FullName;
        private void FrmDirectory_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(Application.StartupPath);
            //MessageBox.Show(Directory.GetCurrentDirectory());
            //MessageBox.Show(Yol);

            //Exists() Metodu
            //Belirtilen yola göre klasörün olup olmadığı bilgisini verir.
            //Eğer varsa true yoksa false değerini gönderir.
            if (Directory.Exists(Yol + "\\DosyaKlasorIslemleri\\Klasorler"))
            {
                //GetDirectories() Metodu
                //Belirtilen Yola göre, mevcut klasörün 
                //altında bulunan tüm klasörlerin listesini string dizi olarak verir.
                string[] Klsorler = Directory.GetDirectories(
                    Yol + "\\DosyaKlasorIslemleri\\Klasorler");
                foreach (var Klasor in Klsorler)
                {
                    LstBoxKlasorler.Items.Add(Klasor);
                }
            }

            //GetCretionTime() metodu
            //Girilen yola göre Klasörün oluşturulma Tarihini verir.
            LstBoxKlasorBilgi.Items.Add(Directory.GetCreationTime(Yol +
                "\\DosyaKlasorIslemleri\\Klasorler"));

            //GetCurrentDirectory() metodu
            //Mevcut klasör bilgisini verir.
            LstBoxKlasorBilgi.Items.Add(Directory.GetCurrentDirectory());

            //GetFiles() Metodu
            //Girilen yola göre klasördeki dosyaları string dizi olarak getirir.
            //Desen girilmeyen. Yani dosya sorgusu olmayan
            if (Directory.Exists(Yol + "\\DosyaKlasorIslemleri\\Klasorler"))
            {
                string[] Dosyalar = Directory.GetFiles(Yol +
                    "\\DosyaKlasorIslemleri\\Klasorler");
                foreach (var Dosya in Dosyalar)
                {
                    LstBoxKlasorBilgi.Items.Add(Dosya);
                }

                ////Desen girilen. Yani dosya sorgusu olan
                ////Başında D karakterleri olanları getir.
                //string[] Dosyalar = Directory.GetFiles(Yol +
                //    "\\DosyaKlasorIslemleri\\Klasorler", "*.txt");
                //foreach (var Dosya in Dosyalar)
                //{
                //    LstBoxKlasorBilgi.Items.Add(Dosya);
                //}
            }
            //GetLogicalDrives() Metodu
            //Bilgisayardaki sürücülerin Listesini string dizi olarak çevirir.
            string[] Suruculer = Directory.GetLogicalDrives();
            foreach (var Surucu in Suruculer)
            {
                LstBoxKlasorBilgi.Items.Add(Surucu);
            }
        }

        private void BtnKlasorOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtKlasorAdi.Text))
            {
                MessageBox.Show("Lütfen klasör adını yazınız!");
            }
            else
            {
                if (Directory.Exists(Yol + "\\DosyaKlasorIslemleri\\Klasorler"))
                {
                    //CreateDirectory() Metodu
                    //Belirtilen yola göre girilen isimde klasör oluşturur.
                    Directory.CreateDirectory(Yol + "\\DosyaKlasorIslemleri\\Klasorler\\"
                        + TxtKlasorAdi.Text);
                    MessageBox.Show($"{TxtKlasorAdi.Text} adlı klasör oluşturuldu");

                    LstBoxKlasorler.Items.Clear();
                    string[] Klsorler = Directory.GetDirectories(Yol
                        + "\\DosyaKlasorIslemleri\\Klasorler");
                    foreach (var Klasor in Klsorler)
                    {
                        LstBoxKlasorler.Items.Add(Klasor);
                    }
                }
                else
                {
                    Directory.CreateDirectory(Yol + "\\DosyaKlasorIslemleri\\Klasorler");
                    MessageBox.Show($"Klasorler adlı klasör oluşturuldu");
                }
            }
        }

        private void BtnKlasorSil_Click(object sender, EventArgs e)
        {
            if (LstBoxKlasorler.SelectedIndex >= 0)
            {
                //Delete() Metodu
                //Belirtilen yola göre klasör silme işlemi yapar.

                ////Tek Tek Silme
                //Directory.Delete(LstBoxKlasorler.SelectedItem.ToString());
                //LstBoxKlasorler.Items.Remove(LstBoxKlasorler.SelectedItem);

                //Çoklu Silme
                for (int i = LstBoxKlasorler.SelectedItems.Count - 1; i >= 0; i--)
                {
                    Directory.Delete(LstBoxKlasorler.SelectedItems[i].ToString());
                    LstBoxKlasorler.Items.Remove(LstBoxKlasorler.SelectedItems[i]);
                }

            }
        }

        private void BtnKlasorAdiDegistir_Click(object sender, EventArgs e)
        {
            if (LstBoxKlasorler.SelectedIndex >= 0)
            {
                //Move() Metodu
                //Birinci parametre üzerinde işlem yapılacak klasör yolu
                //ikinci parametre ismi değiştirilecek klasör veya taşınacak klasörün yolu
                //Eğer ikinci parametre aynı klasör içinde değilse taşıma işlemi yapar.
                //aynı klasör içindeyse isim değiştirme işlemi yapar.
                Directory.Move(LstBoxKlasorler.SelectedItem.ToString(),
                    Yol + "\\DosyaKlasorIslemleri\\Klasorler\\"
                        + TxtKlasorAdi.Text);

                LstBoxKlasorler.Items.Clear();
                string[] Klasorler = Directory.GetDirectories(Yol
                    + "\\DosyaKlasorIslemleri\\Klasorler");
                foreach (var Klasor in Klasorler)
                {
                    LstBoxKlasorler.Items.Add(Klasor);
                }

            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
