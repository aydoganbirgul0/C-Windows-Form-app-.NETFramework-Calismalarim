using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace MySqlUygulamalari
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable Tablo = new DataTable();
            MySqlConnection Baglanti = new MySqlConnection(ConfigurationManager.ConnectionStrings["VeritabaniBaglantisi"].ToString());
            string Sql = "select *  from Kullanici";
            MySqlCommand Yonet = new MySqlCommand(Sql, Baglanti);
            Baglanti.Open();
            MySqlDataAdapter VeriAdaptoru = new MySqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Baglanti.Close();
            Baglanti.Dispose();
            dataGridView1.DataSource = Tablo;

        }
    }
}
