using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GorselProg2025.DosyaKlasorIslemleri;
using GorselProg2025.FormKontrolleri;
using GorselProg2025.RichTextBoxIslemleri;
using GorselProg2025.VeritabaniIslemleri;

namespace GorselProg2025
{
    public partial class FrmKonular : Form
    {
        public FrmKonular()
        {
            InitializeComponent();
        }

        private void FrmKonular_Load(object sender, EventArgs e)
        {
            TreeView ana = new TreeView();
            ana.Width = 300;
            ana.Height = 300;
            ana.Location = new Point(10, 10);
            ana.NodeMouseClick += Ana_NodeMouseClick;

            TreeNode konular = new TreeNode("Konular");

            TreeNode DosyaKlasorIslemleri = new TreeNode("Dosya Klasör İşlemleri");
            DosyaKlasorIslemleri.Nodes.Add("Directory", "Directory Info");
            DosyaKlasorIslemleri.Nodes.Add("DirectoryInfo", "DirectoryInfo Sınıfı");
            DosyaKlasorIslemleri.Nodes.Add("File", "File Sınıfı");
            DosyaKlasorIslemleri.Nodes.Add("FileInfo", "FileInfo Sınıfı");
            DosyaKlasorIslemleri.Nodes.Add("Stream", "Stream Reader ve StreamWriter Sınıfı");

            TreeNode FormKontrolleri = new TreeNode("Form Kontrolleri");
            FormKontrolleri.Nodes.Add("MaskedTextBox", "MaskedTextBox Kontrolü");
            FormKontrolleri.Nodes.Add("DateTimePicker", "DateTimePicker Kontrolü");
            FormKontrolleri.Nodes.Add("DamaTahtasi", "Dama Tahtası Uygulaması");
            FormKontrolleri.Nodes.Add("NotifyIcon", "NotifyIcon Kontrolü");

            TreeNode RichTextBoxIslemleri = new TreeNode("RichTextBox İşlemleri");
            RichTextBoxIslemleri.Nodes.Add("RichTextBox", "RichTextBox Uygulaması");

            TreeNode Veritabani = new TreeNode("Veritabanı İşlemleri");
            Veritabani.Nodes.Add("Veritabani", "Veritabanı Kontrolleri");
            Veritabani.Nodes.Add("VeritabaniSinifi", "Veritabanı Sınıfı");
            
            konular.Nodes.Add(DosyaKlasorIslemleri);
            konular.Nodes.Add(FormKontrolleri);
            konular.Nodes.Add(RichTextBoxIslemleri);
            konular.Nodes.Add(Veritabani);

            ana.Nodes.Add(konular);
            ana.ExpandAll();
            Controls.Add(ana);
        }

        private void Ana_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            switch(e.Node.Name)
            {

                case "Directory":
                    FrmDirectory DirectoryFormu = new FrmDirectory();
                    DirectoryFormu.ShowDialog();
                    break;
                case "DirectoryInfo":
                    FrmDirectoryInfo DirectoryInfoFormu = new FrmDirectoryInfo();
                    DirectoryInfoFormu.ShowDialog();
                    break;
                case "File":
                    FrmFile FileFormu = new FrmFile();
                    FileFormu.ShowDialog();
                    break;
                case "FileInfo":
                    FrmFileInfo FileInfoFormu = new FrmFileInfo();
                    FileInfoFormu.ShowDialog();
                    break;
                case "Stream":
                    FrmStream StreamFormu = new FrmStream();
                    StreamFormu.ShowDialog();
                    break;
                case "DamaTahtasi":
                    FrmDamaTahtasi DamaTahtasiFormu = new FrmDamaTahtasi();
                    DamaTahtasiFormu.ShowDialog();
                    break;
                case "DateTimePicker":
                    FrmDateTimePicker DateTimePickerFormu = new FrmDateTimePicker();
                    DateTimePickerFormu.ShowDialog();
                    break;
                case "MaskedTextBox":
                    FrmMaskedTextBox MaskedTextBoxFormu = new FrmMaskedTextBox();
                    MaskedTextBoxFormu.ShowDialog();
                    break;
                case "NotifyIcon":
                    FrmNotifyIcon NotifyIconFormu = new FrmNotifyIcon();
                    NotifyIconFormu.ShowDialog();
                    break;
                case "RichTextBox":
                    FrmRichTextBox RichTextBoxFormu = new FrmRichTextBox();
                    RichTextBoxFormu.ShowDialog();
                    break;
                case "Veritabani":
                    FrmVeritabani VeritabaniFormu = new FrmVeritabani();
                    VeritabaniFormu.ShowDialog();
                    break;
                case "VeritabaniSinifi":
                    FrmVeritabaniSinifi VeritabaniSinifiFormu = new FrmVeritabaniSinifi();
                    VeritabaniSinifiFormu.ShowDialog();
                    break;
            }
        }
    }
}
