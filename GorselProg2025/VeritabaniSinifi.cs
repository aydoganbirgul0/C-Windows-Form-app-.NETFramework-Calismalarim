using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GorselProg2025
{
    public static class VeritabaniSinifi
    {
        static SqlConnection Baglanti()
        {
            SqlConnection Baglan = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString());
            Baglan.Open();
            return Baglan;
        }

        public static SqlDataReader OkuYaz(String Sql, SqlParameter[] Param = null)
        {
            SqlConnection Baglan = Baglanti();
            SqlCommand Yonet = new SqlCommand(Sql, Baglan);
            if (Param != null)
                Yonet.Parameters.AddRange(Param);
            SqlDataReader OkuYaz = Yonet.ExecuteReader(CommandBehavior.CloseConnection);
            Yonet.Dispose();
            return OkuYaz;
        } 

        public static DataTable VeriTablosu(string Sql, SqlParameter[] Param = null)
        {
            DataTable Tablo = new DataTable();
            SqlConnection Baglan = Baglanti();
            SqlCommand Yonet = new SqlCommand(Sql, Baglan);
            if (Param != null)
                Yonet.Parameters.AddRange(Param);
            SqlDataAdapter VeriAdaptoru = new SqlDataAdapter(Yonet);
            VeriAdaptoru.Fill(Tablo);
            Yonet.Dispose();
            Yonet.Parameters.Clear();
            Baglan.Close();
            Baglan.Dispose();
            return Tablo;
        }
    }
}
