using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace GorselProg2025.DosyaKlasorIslemleri
{
    public partial class FrmFileInfo : Form
    {
        public FrmFileInfo()
        {
            InitializeComponent();
        }

        string Yol = Directory.GetParent(Application.StartupPath).Parent.FullName +
                            @"\DosyaKlasorIslemleri\Klasorler";
        private void FrmFileInfo_Load(object sender, EventArgs e)
        {
            //Tek dosya üzerinde işlem yapmak istiyorsak
            FileInfo Dosyam = new FileInfo(Yol + @"\Filiz.txt");
            //Belirtilen yolda klasör ile ilgili bilgileri getirir.
            DirectoryInfo Klasor = new DirectoryInfo(Yol);
            //GetFiles() Metodu ile FileInfo[] Sınıfı Dizi olarak getirir 
            //FileInfo Sınıfı şlede dosya ile ilgili tüm bilgilere erişmiş oluruz.
            FileInfo[] Dosyalar = Klasor.GetFiles();
            foreach (var Dosya in Dosyalar)
            {
                //Name Özelliği, Dosyanın adını verir
                //Extension Özelliği, dosyanın uzantısını verir
                //Length Özelliği, dosyanın boyutunu byte cinsinden verir
                //CretionTime Özelliği dosyanın oluşturulma tarihini verir.
                LstBoxDosyalar.Items.Add(Dosya.Name + " - " + Dosya.Extension + " - " +
                    Dosya.Length / 1024 + " Kb" + " - " + Dosya.CreationTime);
            }
        }
    }
}