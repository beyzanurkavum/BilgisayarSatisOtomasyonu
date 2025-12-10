using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilgisayar_Satis_Otomasyonu.Formlar
{
    public partial class frmUrunİade : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmUrunİade()
        {
            InitializeComponent();
        }
        public SqlDataReader UrunIade(SqlCommand komut, TextBox serino, TextBox urunid,
    TextBox marka,  TextBox birimfiyati, TextBox miktari, TextBox toplamfiyati)
        {
            string sorgu = "SELECT * FROM Urun WHERE Id = @Id";
            komut.CommandText = sorgu;
            komut.Connection = baglanti;

            // SQL Injection'dan korunmak için parametre kullanımı
            komut.Parameters.Clear();
            komut.Parameters.AddWithValue("@Id", serino.Text);

            if (baglanti.State == System.Data.ConnectionState.Closed)
                baglanti.Open();

            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read()) // Eğer bir sonuç dönerse
            {
                urunid.Text = dr["Id"].ToString();
                marka.Text = dr["marka"].ToString();
                birimfiyati.Text = dr["satisfiyati"].ToString();
                
               double miktar =double.Parse(miktari.Text);
               double birimfiyat=double.Parse(birimfiyati.Text);
                double toplamfiyat=miktar*birimfiyat;
                toplamfiyati.Text=toplamfiyat.ToString("0.00");

            }

            baglanti.Close();

            return dr;
        }
        private void frmUrunİade_Load(object sender, EventArgs e)
        {

        }

        private void txtMarka_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSeriNoAra_TextChanged(object sender, EventArgs e)
        {
            if (txtSeriNoAra.Text == "")
            {
                foreach (Control item in Controls) if (item is TextBox) item.Text = "";

                txtMiktari.Text = "1";
            }
            SqlCommand komut2 = new SqlCommand();
            UrunIade(komut2, txtSeriNoAra, txtSeriNo, txtMarka,  txtBirimFiyati, txtMiktari, txtToplamFiyati );
        }

        private void txtMiktari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtToplamFiyati.Text = (double.Parse(txtBirimFiyati.Text)*double.Parse(txtMiktari.Text)).ToString("0.00");
               
            }
            catch
            {

            }
        }
        public int ESG(SqlCommand komut, string sorgu)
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
                sonuc = komut.ExecuteNonQuery();
                //  MessageBox.Show("İşlem Başarılı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                string hata = ex.Message;
                MessageBox.Show(hata);
            }
            finally { baglanti.Close(); }
            return sonuc;
        }
        void SatistanDusur()
        {
          
        }
        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            try
            {

                string sorgu2 = "UPDATE Urun SET miktar=miktar+'" + int.Parse(txtMiktari.Text) + "'WHERE Id='" + txtSeriNoAra.Text + "'";
                SqlCommand komut2 = new SqlCommand();
                ESG(komut2, sorgu2);

                // İade bilgisini Satis tablosuna ekleme
                string sorgu3 = "INSERT INTO Satis (MusteriId, AdiSoyadi, Telefon, UrunId, Marka, Model, SeriNo, BirimFiyati, Miktari, ToplamFiyati, KDV, islemci, isletimsistemi, SepetId, Tarih, Saat) " +
                                "VALUES (@MusteriId, @AdiSoyadi, @Telefon, @UrunId, @Marka, @Model, @SeriNo, @BirimFiyati, @Miktari, @ToplamFiyati, @KDV, @islemci, @isletimsistemi, @SepetId, @Tarih, @Saat)";
                SqlCommand komut3 = new SqlCommand(sorgu3, baglanti);

                // Parametre eklemeleri
                komut3.Parameters.AddWithValue("@MusteriId", -1); // İade için -1 müşteri ID
                komut3.Parameters.AddWithValue("@AdiSoyadi", "Genel");
                komut3.Parameters.AddWithValue("@Telefon", "Bilinmiyor");
                komut3.Parameters.AddWithValue("@UrunId", txtSeriNoAra.Text);
                komut3.Parameters.AddWithValue("@Marka", txtMarka.Text);
                komut3.Parameters.AddWithValue("@Model", "Belirtilmedi");
                komut3.Parameters.AddWithValue("@SeriNo", txtSeriNo.Text);
                komut3.Parameters.AddWithValue("@BirimFiyati", double.Parse(txtBirimFiyati.Text));
                komut3.Parameters.AddWithValue("@Miktari", -int.Parse(txtMiktari.Text)); // İade olduğu için negatif miktar
                komut3.Parameters.AddWithValue("@ToplamFiyati", -double.Parse(txtToplamFiyati.Text)); // Negatif toplam fiyat
                komut3.Parameters.AddWithValue("@KDV", 18); // Sabit KDV
                komut3.Parameters.AddWithValue("@islemci", "Belirtilmedi");
                komut3.Parameters.AddWithValue("@isletimsistemi", "Belirtilmedi");
                komut3.Parameters.AddWithValue("@SepetId", -1); // İade için -1 sepet ID
                komut3.Parameters.AddWithValue("@Tarih", DateTime.Now.Date);
                komut3.Parameters.AddWithValue("@Saat", DateTime.Now);

                baglanti.Open();
                komut3.ExecuteNonQuery();
                baglanti.Close();

                // Temizlik işlemi
                foreach (Control item in Controls)
                    if (item is TextBox)
                        item.Text = "";

                txtMiktari.Text = "1";
                MessageBox.Show("İade işlemi başarılı.");
                //string sorgu3 = "İNSERT İNTO Satis VALUES (-1,'Genel','Bilinmiyor','"+txtSeriNoAra.Text+"'" +
                //    ",'"+txtMarka+"','Belirtilmedi','"+txtSeriNo.Text+"'" +
                //    ",@BirimFiyati,@Miktari,@ToplamFiyati,18,'Belirtilmedi','Belirtilmedi',-1,@Tarih,@Saat)";
                //SqlCommand komut3 = new SqlCommand();
                //komut3.Parameters.AddWithValue("@BirimFiyati",double.Parse(txtBirimFiyati.Text));
                //komut3.Parameters.AddWithValue("@Miktari", -int.Parse(txtMiktari.Text));
                //komut3.Parameters.AddWithValue("@ToplamFiyati", -double.Parse(txtToplamFiyati.Text));
                //komut3.Parameters.AddWithValue("@Tarih", DateTime.Parse(DateTime.Now.ToShortDateString()));
                //komut3.Parameters.AddWithValue("@Saat", DateTime.Parse(DateTime.Now.ToString()));
                //ESG(komut3,sorgu3);
                //foreach (Control item in Controls) if (item is TextBox) item.Text = ""; txtMiktari.Text = "1";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == System.Data.ConnectionState.Open)
                    baglanti.Close();
            }
        }
    }
}
