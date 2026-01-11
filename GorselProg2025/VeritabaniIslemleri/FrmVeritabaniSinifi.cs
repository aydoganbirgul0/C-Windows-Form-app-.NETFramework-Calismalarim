using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProg2025.VeritabaniIslemleri
{
    public partial class FrmVeritabaniSinifi : Form
    {
        public FrmVeritabaniSinifi()
        {
            InitializeComponent();
        }

        private void FrmVeritabaniSinifi_Load(object sender, EventArgs e)
        {
            string Sql = "select Tc,Ad,Soyad from KulMelanici";
            SqlDataReader Oku = VeritabaniSinifi.OkuYaz(Sql);
            while (Oku.Read())
            {
                LstBoxBilgi.Items.Add(Oku["Tc"].ToString() + " " + Oku["Ad"].ToString() + " " + Oku["Soyad"].ToString());
            }
            Oku.Close();
            Oku.Dispose();

            BilgiGetir();
            Sorgula("");
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string sql = "insert into Kullanici(Tc,Ad,Soyad) values(@Tc,@Ad,@Soyad)";
            SqlParameter[] Param = { new SqlParameter("Ad", TxtAd.Text), new SqlParameter("Soyad", TxtAd.Text) };

            SqlDataReader OkuYaz = VeritabaniSinifi.OkuYaz(sql, Param);
            OkuYaz.Close();
            OkuYaz.Dispose();
            TxtTc.Text = "";
            TxtAd.Text = "";
            TxtSoyad.Text = "";

            MessageBox.Show("Kayıt Başarılı");
            BilgiGetir();
        }

        private void BtnBilgiGetir_Click(object sender, EventArgs e)
        {
            string sql = "select Tc,Ad,Soyad from Kullanici where Id=@Id";
            SqlParameter[] Param = new SqlParameter[] { new SqlParameter("Id", LstBoxBilgi2.SelectedValue) };
            SqlDataReader OkuYaz = VeritabaniSinifi.OkuYaz(sql, Param);
            if (OkuYaz.Read())
            {
                TxtTc.Text = OkuYaz["Tc"].ToString();
                TxtAd.Text = OkuYaz["Ad"].ToString();
                TxtSoyad.Text = OkuYaz["Soyad"].ToString();
            }
            OkuYaz.Close();
            OkuYaz.Dispose();
        }

        void BilgiGetir()
        {
            string sql = "select Id,Ad+space(1)+Soyad AdSoyad from Kullanici";
            LstBoxBilgi2.DataSource = VeritabaniSinifi.VeriTablosu(sql);
            LstBoxBilgi2.DisplayMember = "AdSoyad";
            LstBoxBilgi2.DataSource = "Id";
        }

        private void TxtTc_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            Sorgula(TxtTc.Text);
        }

        void Sorgula(string Bilgi = null)
        {
            string sql = "Select Tc,Ad,Soyad from Kullanici";
            if (Bilgi != null)
                sql += "where Tc like'%'+@Bilgi+'%' or Ad like'%'+@Bilgi+'%' or Soyad like'%'+@Bilgi+'%'";

            SqlParameter[] Param = { new SqlParameter("Bilgi", Bilgi) };
            dataGridView1.DataSource = VeritabaniSinifi.VeriTablosu(sql, Param);
        }

        private void TxtAd_TextChanged(object sender, EventArgs e)
        {
            Sorgula(TxtAd.Text);
        }

        private void TxtSoyad_TextChanged(object sender, EventArgs e)
        {
            Sorgula(TxtSoyad.Text);
        }

        private void TxtTc_TextChanged(object sender, EventArgs e)
        {
            Sorgula(TxtTc.Text);
        }
    }
}
