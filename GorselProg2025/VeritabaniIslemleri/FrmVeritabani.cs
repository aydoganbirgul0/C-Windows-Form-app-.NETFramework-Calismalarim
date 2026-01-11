using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GorselProg2025.VeritabaniIslemleri
{
    public partial class FrmVeritabani : Form
    {
        public FrmVeritabani()
        {
            InitializeComponent();
        }
        //SqlConnection Baglan = new SqlConnection("Data Source=(local); Initial Catalog=GorselProg; Integrated Security=True;");
        //SqlConnection Baglan = new SqlConnection("Data Source=(local); Initial Catalog=GorselProg; Persist Security Info=True; User ID=sa PasswordO=1");
        SqlConnection Baglan = new SqlConnection(ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString());
        private void BtnAc_Click(object sender, EventArgs e)
        {
            Baglan.Open();
            MessageBox.Show("Bağlantı açık");
        }

        private void BtnKapat_Click(object sender, EventArgs e)
        {
            Baglan.Close();
            MessageBox.Show("Bağlantı kapalı");

        }

        private void BtnKontrol_Click(object sender, EventArgs e)
        {
            if (Baglan.State == ConnectionState.Open)
                MessageBox.Show("Bağlantı açık...");
            else
                MessageBox.Show("Bağlantı kapalı...");
        }

        private void FrmVeritabani_Load(object sender, EventArgs e)
        {
            string Sql = "select * from Kullanici";
            SqlCommand Yonet = new SqlCommand(Sql, Baglan);
            Baglan.Open();
            SqlDataReader oku = Yonet.ExecuteReader();
            //Tek kayıt getirmede kullanılır.
            if (oku.Read())
            {
                LstBoxBilgi.Items.Add(oku["Tc"].ToString() + " " + oku["Ad"].ToString() + " " + oku["Soyad"].ToString());
            }

            //Tüm kayıtları getirmede kullanılır.
            while (oku.Read())
            {
                LstBoxBilgi.Items.Add(oku["Tc"].ToString() + " " + oku["Ad"].ToString() + " " + oku["Soyad"].ToString());
            }

            oku.Close();
            Yonet.Dispose();
            Baglan.Close();
            //Baglan.Dispose();

            //DataTable İle ListBox Doldurma
            //DataTable Nesnesi. Verileri sanal bir tablo şeklinde içinde barındıran yapı.
            DataTable Tablo = new DataTable();
            Sql = "select Id, Ad+space(1)+Soyad AdSoyad from Kullanici";
            Yonet = new SqlCommand(Sql, Baglan);
            Baglan.Open();
            //SqlDataAdapter Nesnesi, Veritabanından okunan veriler üzerinde
            //daha fazla işlem yapmayı sağlayan yapıdır.
            //Örn: Verileri kolon isimleri ile birlikte DataTable nesnesine doldurulur.
            SqlDataAdapter VeriAdaptoru = new SqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Baglan.Close();
            Baglan.Dispose();
            LstBoxBilgi2.DataSource = Tablo;
            LstBoxBilgi2.DisplayMember = "AdSoyad";
            LstBoxBilgi2.ValueMember = "Id";
            Guncelle();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            string sql = "insert into Kullanici(Tc,Ad,Soyad) values('" + TxtTc.Text + "', '" + TxtAd.Text + "', '" + TxtSoyad.Text + "',)";
            //SqlCommand sınıfı. sql sorgularını veritabanına bağlanarak yürüten sınıftır.
            SqlCommand Yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();

            //ExecuteNonQuery() Metodu. Sql Sorgularını yürütür.
            //Geriye etkilenen satır sayısını int türünde çevirir.
            Yonet.ExecuteNonQuery();
            Yonet.Dispose();
            Baglan.Close();
            MessageBox.Show("Kayıt başarılı...");
            TxtTc.Text = "";
            TxtAd.Text = "";
            TxtSoyad.Text = "";

            //DataTable İle ListBox Doldurma
            //DataTable Nesnesi. Verileri sanal bir tablo şeklinde içinde barındıran yapı.
            DataTable Tablo = new DataTable();
            sql = "select Id, Ad+space(1)+Soyad AdSoyad from Kullanici";
            Yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();
            //SqlDataAdapter Nesnesi, Veritabanından okunan veriler üzerinde
            //daha fazla işlem yapmayı sağlayan yapıdır.
            //Örn: Verileri kolon isimleri ile birlikte DataTable nesnesine doldurulur.
            SqlDataAdapter VeriAdaptoru = new SqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Baglan.Close();
            //Baglan.Dispose();
            LstBoxBilgi2.DataSource = Tablo;
            LstBoxBilgi2.DisplayMember = "AdSoyad";
            LstBoxBilgi2.ValueMember = "Id";
            Guncelle();
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            string sql = "update Kullanci set Tc=@Tc, Ad=@Ad, Soyad=@Soyad where Id=@Id";

            SqlCommand Yonet = new SqlCommand(sql, Baglan);
            Yonet.Parameters.AddWithValue("Tc", TxtTc.Text);
            Yonet.Parameters.AddWithValue("Ad", TxtAd.Text);
            Yonet.Parameters.AddWithValue("Soyad", TxtSoyad.Text);
            Yonet.Parameters.AddWithValue("Id", LstBoxBilgi2.SelectedValue);

            Baglan.Open();
            Yonet.ExecuteNonQuery();
            Yonet.Dispose();
            Baglan.Close();
            MessageBox.Show("Güncelleme başarılı...");
            TxtTc.Text = "";
            TxtAd.Text = "";
            TxtSoyad.Text = "";

            //DataTable İle ListBox Doldurma
            //DataTable Nesnesi. Verileri sanal bir tablo şeklinde içinde barındıran yapı.
            DataTable Tablo = new DataTable();
            sql = "select Id, Ad+space(1)+Soyad AdSoyad from Kullanici";
            Yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();
            //SqlDataAdapter Nesnesi, Veritabanından okunan veriler üzerinde
            //daha fazla işlem yapmayı sağlayan yapıdır.
            //Örn: Verileri kolon isimleri ile birlikte DataTable nesnesine doldurulur.
            SqlDataAdapter VeriAdaptoru = new SqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Baglan.Close();
            Baglan.Dispose();
            LstBoxBilgi2.DataSource = Tablo;
            LstBoxBilgi2.DisplayMember = "AdSoyad";
            LstBoxBilgi2.ValueMember = "Id";
            Guncelle();
        }

        private void BtnBilgiGetir_Click(object sender, EventArgs e)
        {
            string sql = "select Tc,Ad,Soyad from Kullanici where Id='" + LstBoxBilgi2.SelectedValue + "'";
            SqlCommand yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();
            SqlDataReader oku = yonet.ExecuteReader();
            if (oku.Read())
            {
                TxtTc.Text = oku["Tc"].ToString();
                TxtAd.Text = oku["Ad"].ToString();
                TxtSoyad.Text = oku["Soyad"].ToString();
            }
            yonet.Dispose();
            Baglan.Close();

        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            string sql = "delete from Kullanici where Id=@Id";
            SqlCommand yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();
            yonet.Parameters.AddWithValue("Id", LstBoxBilgi2.SelectedValue);
            yonet.ExecuteNonQuery();
            yonet.Dispose();
            Baglan.Close();
        }

        void Guncelle()
        {
            //DataTable İle ListBox Doldurma
            //DataTable Nesnesi. Verileri sanal bir tablo şeklinde içinde barındıran yapı.
            DataTable Tablo = new DataTable();
            string sql = "select Id, Ad+space(1)+Soyad AdSoyad from Kullanici";
            SqlCommand Yonet = new SqlCommand(sql, Baglan);
            Baglan.Open();
            //SqlDataAdapter Nesnesi, Veritabanından okunan veriler üzerinde
            //daha fazla işlem yapmayı sağlayan yapıdır.
            //Örn: Verileri kolon isimleri ile birlikte DataTable nesnesine doldurulur.
            SqlDataAdapter VeriAdaptoru = new SqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Baglan.Close();
            Baglan.Dispose();
            LstBoxBilgi2.DataSource = Tablo;
            LstBoxBilgi2.DisplayMember = "AdSoyad";
            LstBoxBilgi2.ValueMember = "Id";
            Guncelle();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }
    }
}
