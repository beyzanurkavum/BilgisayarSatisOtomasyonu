using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilgisayar_Satis_Otomasyonu.Classlar
{
    class Bilgisayar
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public int ESG(SqlCommand komut,string sorgu,ComboBox marka,ComboBox model,TextBox serino,DateTimePicker dateuretim,DateTimePicker dategelis,TextBox alisifyati ,TextBox satisfiyati,TextBox kdv,TextBox islemci,TextBox isletimsistemi,TextBox hafiza,TextBox cozunurluk,TextBox renk,PictureBox resim)
        {
            int sonuc = 0;
            komut.CommandText = sorgu;
            komut.Connection = baglanti;
            if (baglanti.State == System.Data.ConnectionState.Closed)
            {
                baglanti.Open();
            }
            try
            {
                sonuc=komut.ExecuteNonQuery();
                MessageBox.Show("İşlem Başarılı.","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                string hata = ex.Message;
            }
            finally { baglanti.Close(); }
            return sonuc;
        }
    }
}
