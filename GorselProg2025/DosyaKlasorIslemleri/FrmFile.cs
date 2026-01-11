using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProg2025.DosyaKlasorIslemleri
{
    public partial class FrmFile : Form
    {
        public FrmFile()
        {
            InitializeComponent();
        }

        string Yol = Directory.GetParent(Application.StartupPath).Parent.FullName + @"\DosyaKlasorIslemleri\Klasorler";
        private void FrmFile_Load(object sender, EventArgs e)
        {
            string[] Dosyalar = Directory.GetFiles(Yol);
            foreach (var Dosya in Dosyalar)
            {
                LstBoxDosyalar.Items.Add(Dosya);
            }
        }

        private void BtnDosyaOlustur_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtDosyaAdi.Text))
            {
                MessageBox.Show("Lütfen Dosya Adını Yazınız.");
            }
            else if (CmBoxUzantilar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen Dosya Uzantısını Seçin!");
            }
            else
            {
                //Create() metodu
                //Belirtilen klasör içinde dosya oluşturma işlemi için kullanılır.
                //Hangi uzantı seçilmişse o uzantıda dosya oluşturulur.
                File.Create(Yol + @"\" + TxtDosyaAdi.Text + CmBoxUzantilar.SelectedItem.ToString());
                MessageBox.Show($"{TxtDosyaAdi.Text}{CmBoxUzantilar.SelectedItem}" + $"adlı dosyanız oluşturuldu");

                //Eklenen dosyaları eş zxamanlı okumak için
                LstBoxDosyalar.Items.Clear();
                string[] Dosyalar = Directory.GetFiles(Yol);
                foreach (var item in Dosyalar)
                {
                    LstBoxDosyalar.Items.Add(item);
                }
            }
        }

        private void BtnDosyaAdiDegistir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtDosyaAdi.Text))
            {
                MessageBox.Show("Lütfen Dosya adını yazınız.");
            }
            else if (CmBoxUzantilar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen dosya uzantısını seçiniz");
            }

            //Exists() Metodu
            //Belirtilen yola bakarak dosyanın olup olmadığını kontrol eder.
            //Eğer dosya var ise true döner yoksa false
            else if (!File.Exists(LstBoxDosyalar.SelectedItem.ToString()))
            {
                MessageBox.Show("Belirtilen yolda dosya bulunamadı!");
            }
            else
            {
                //Move() metodu
                //Girilen ilk yol mevcut dosya yolu,
                //Girilen ikinci yol ise dostyanın taşınacak yolu veya
                //Dosyanın bulunduğu klasör yolu aynı ise dosyanın isminin değiştirilmesini sağlar

                File.Move(LstBoxDosyalar.SelectedItem.ToString(), Yol + @"\" + TxtDosyaAdi.Text + CmBoxUzantilar.SelectedItem.ToString());

                MessageBox.Show($"{LstBoxDosyalar.SelectedItem} adlı dosyanız " +
                    $"{TxtDosyaAdi.Text}{CmBoxUzantilar.SelectedItem} " +
                    $"olarak değiştirildi");

                //Güncellenen dosyaları eş zamanlı okumak için
                LstBoxDosyalar.Items.Clear();
                string[] Dosyalar = Directory.GetFiles(Yol);
                foreach (var dosya in Dosyalar)
                {
                    LstBoxDosyalar.Items.Add(dosya);
                }
            }
        }

        private void BtnDosyaSil_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen silinecek dosyayı seçiniz");
            }
            else
            {
                //Delete() metodu
                //Belirtilen yolda bulunan dosyayı silme işlemi yapar.
                File.Delete(LstBoxDosyalar.SelectedIndex.ToString());
                MessageBox.Show($"{LstBoxDosyalar.SelectedItem} adlı dosyanız silindi...");
                LstBoxDosyalar.Items.Remove(LstBoxDosyalar.SelectedIndex);
            }
        }

        private void BtnDosyaKopyala_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen kopyalanacak dosyayı seçiniz.");
            }
            else
            {
                //Copy() metodu dosya kopyalama işlemi için kullanılır.
                //ilk girilen yol mevcut dosya yolu,
                //İkinci girilen yol ise dosyanın kopyalanacağı yoldur.

                File.Copy(LstBoxDosyalar.SelectedItem.ToString(), Yol + @"\Suleyman\" + TxtDosyaAdi.Text + CmBoxUzantilar.SelectedItem.ToString());

                MessageBox.Show("Seçtiğiniz dosya kopyalandı");
            }
        }

        private void BtnDosyayaYaz_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen üzerine yazı yazılacak dosyayı seçiniz!");
            }
            else
            {
                //AppendAllText Metodu
                File.AppendAllText(LstBoxDosyalar.SelectedItem.ToString(), TxtDosyaYazOku.Text);
                MessageBox.Show("Girdiğiniz yazılar dosyaya yazıldı");
            }
        }

        private void BtnDosyadanOku_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen okunacak dosyayı seçiniz!");
            }
            else
            {
                //ReadAllText() metodu
                //Dosyada bulunan tüm metni okuyup geriye string olarak çevirir.

                TxtDosyaYazOku.Text = File.ReadAllText(LstBoxDosyalar.SelectedItem.ToString());
            }
        }

        private void BtnMetinOku_Click(object sender, EventArgs e)
        {
            if (LstBoxDosyalar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen okunacak dosyayı seçiniz!");
            }
            else
            {
                //ReadAllLines() metodu
                //Dosyada bulunan metni satırlar halinde okuyup
                string[] Satirlar = File.ReadAllLines(LstBoxDosyalar.SelectedItem.ToString());
                foreach (var item in Satirlar)
                {
                    LstBoxMetinOkuma.Items.Add(item);
                }
                for (int i = 0; i < Satirlar.Length; i++)
                {
                    if (i == 2)
                    {
                        MessageBox.Show(Satirlar[2]);
                        break;
                    }
                }
            }
        }

        private void BtnDosyaTasi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtDosyaAdi.Text))
            {
                MessageBox.Show("Lütfen dosya adını yazınız");
            }
            else if (CmBoxUzantilar.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen dosya uzantısını seçiniz.");
            }

            ////Exists() metodu
            ////Belirtilen yola bakarak dosyanın olup olmadığını kontrol eder.
            ////Eğer dosya var ise true döner. yok ise false döner
            //else if(!File.Exists(LstBoxDosyalar.SelectedItem.ToString()))
            //{
            //    MessageBox.Show("Belirtilen yolda dosya bulunamadı!");
            //}
            //else
            //{
            //    //Move()
            //    //Girilen ilk yol mevcut dosya yolu,
            //    //girilen ikinci yol ise dosyanın taşınacak yolu veya
            //    //Dosyanın bulunduğu klasör yolu aynı ise dosyanın isminin değiştirilmesini sağlar

            //    File.Move();
            //}
        }
    }
}
