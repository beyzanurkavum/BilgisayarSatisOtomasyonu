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

using QRCoder; // QR kod için gerekli kütüphane
using System.Drawing.Printing; // Yazdırma için gerekli

namespace Bilgisayar_Satis_Otomasyonu.Formlar
{
    public partial class frmSatisYap : Form
    {
        // Veritabanı bağlantı dizesi
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmSatisYap()
        {
            InitializeComponent();// Form bileşenlerini başlatma
        }

        public SqlDataReader MusteriIDAra(SqlCommand komut,TextBox musteriid
            ,TextBox adisoyadi,TextBox telefon,TextBox email)
        {
            string sorgu = "SELECT * FROM Musteri WHERE Id = @Id";
            komut.CommandText = sorgu;
            komut.Connection = baglanti;

            // SQL Injection'dan korunmak için parametre kullanımı
            komut.Parameters.Clear();
            komut.Parameters.AddWithValue("@Id", musteriid.Text);

            if (baglanti.State == System.Data.ConnectionState.Closed)
                baglanti.Open();

            SqlDataReader dr = komut.ExecuteReader();

            if (dr.Read()) // Eğer bir sonuç dönerse
            {
                adisoyadi.Text = dr["AdiSoyadi"].ToString();
                telefon.Text = dr["Telefon"].ToString();
                email.Text = dr["Email"].ToString();
            }
            //else
            //{
            //    MessageBox.Show("Bu ID'ye ait bir müşteri bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            baglanti.Close();

            return dr;
        }

        public SqlDataReader SeriNoAra(SqlCommand komut, TextBox serino,TextBox id,
    TextBox marka, TextBox model, TextBox birimfiyati, TextBox miktari, TextBox toplamfiyati,
    TextBox kdv, TextBox islemci, TextBox isletimsistemi, TextBox ekrankarti)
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

            if (dr.Read()) // Eğer bir sonuç dönerse
            {
                id.Text=dr["serino"].ToString();
                marka.Text = dr["marka"].ToString();
                model.Text = dr["model"].ToString();
                birimfiyati.Text = dr["satisfiyati"].ToString();
                kdv.Text = dr["kdv"].ToString();
                islemci.Text = dr["islemci"].ToString();
                isletimsistemi.Text = dr["isletimsistemi"].ToString();
                ekrankarti.Text = dr["ekrankarti"].ToString();

                // Miktar ve Birim Fiyat Kontrolü
                if (!string.IsNullOrWhiteSpace(miktari.Text) && !string.IsNullOrWhiteSpace(birimfiyati.Text))
                {
                    if (double.TryParse(miktari.Text, out double miktar) && double.TryParse(birimfiyati.Text, out double birimfiyat))
                    {
                        double toplamfiyat = miktar * birimfiyat;
                        toplamfiyati.Text = toplamfiyat.ToString("0.00"); // İki ondalık basamak göster
                    }
                    else
                    {
                        MessageBox.Show("Miktar veya Birim Fiyat geçersiz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    toplamfiyati.Text = "0.00"; // Varsayılan değer
                }
            }
            //else
            //{
            //    MessageBox.Show("Bu ID'ye ait bir ürün bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}

            baglanti.Close();

            return dr;
        }



        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtMusteriIDAra.Text = "";
            txtSeriNoAra.Text = "";

        }

        private void txtMusteriIDAra_TextChanged(object sender, EventArgs e)
        {
            if(txtMusteriIDAra.Text=="")
            {
                foreach (Control item in this.panelMusteri.Controls) if (item is TextBox) item.Text="";

            }
            SqlCommand komut2 = new SqlCommand();
            MusteriIDAra(komut2,txtMusteriIDAra,txtAdiSoyadi,txtTelefon,txtEmail);
        }

        private void txtSeriNoAra_TextChanged(object sender, EventArgs e)
        {
            if(txtSeriNoAra.Text=="")
            {
                foreach (Control item in this.panelUrun.Controls) if (item is TextBox) item.Text = "";

                txtMiktari.Text = "1";
            }
            SqlCommand komut2 = new SqlCommand();
            SeriNoAra(komut2,txtSeriNoAra,txtSeriNo,txtMarka,txtModel,txtBirimFiyati,txtMiktari,txtToplamFiyati
                ,txtKDV,txtİslemci,txtİsletimSistemi,txtEkranKarti);
        }

        private void txtMiktari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double toplamfiyat = double.Parse(txtMiktari.Text) * double.Parse(txtBirimFiyati.Text);
                txtToplamFiyati.Text = toplamfiyat.ToString("0.00");
            }
            catch
            {
                
            }
        }
        public DataTable SepetListele(DataGridView dgrid, string sorgu)
        {
            DataTable tbl = new DataTable();
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                    baglanti.Open();

                SqlDataAdapter adtr = new SqlDataAdapter(sorgu, baglanti);
                adtr.Fill(tbl);

                dgrid.DataSource = tbl;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
            return tbl;
        }

        
        private void Yenile()
        {
            SepetListele(dataGridView1, "select *from sepet");
            lblKayıtSayisi.Text="Toplam"+(dataGridView1.Rows.Count-1)+"Kayıt Listelendi";
            double tutar = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                tutar += double.Parse(dataGridView1.Rows[i].Cells["toplamfiyati"].Value.ToString());
               
            }
            lblToplamTutar.Text = tutar.ToString();
            double geneltutarkdv = 0;
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {
                double toplamfiyati = double.Parse(dataGridView1.Rows[i].Cells["toplamfiyati"].Value.ToString());
                double kdv = double.Parse(dataGridView1.Rows[i].Cells["kdv"].Value.ToString());
                double kdvtutar = toplamfiyati * kdv/100;
                geneltutarkdv += kdvtutar;
            }
            lblKDV.Text =  geneltutarkdv.ToString("C2");

        }
        private void frmSatisYap_Load(object sender, EventArgs e)
        {
            Yenile();
            
        }


        




        public int SepeteEkle(SqlCommand komut, string sorgu)
        {
            int sonuc = 0;
            komut.CommandText = sorgu;
            komut.Connection = baglanti;
            if (baglanti.State == System.Data.ConnectionState.Closed) baglanti.Open();
            try
            {
                sonuc=komut.ExecuteNonQuery();
                MessageBox.Show("İşlem başarılı. ","Bilgi",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {

                string hata = ex.Message;
                MessageBox.Show(hata);
            }
            finally { baglanti.Close(); txtSeriNo.Focus(); }
            return sonuc;
        }
        private void btnSptEkle_Click(object sender, EventArgs e)
        {
            SepetteVarMı(txtSeriNoAra);
            if (durum )
            {
                string sorgu2 = "INSERT INTO Sepet (MusteriId, AdiSoyadi,Telefon,UrunId , Marka, Model, SeriNo, BirimFiyati, Miktari, ToplamFiyati, KDV, Islemci, IsletimSistemi) " +
                        "VALUES (@MusteriID, @AdiSoyadi,@Telefon ,@UrunId, @Marka, @Model, @SeriNo, @BirimFiyati, @Miktari, @ToplamFiyati, @KDV, @Islemci, @IsletimSistemi)";
                SqlCommand komut2 = new SqlCommand(sorgu2,baglanti);

                // Parametre eklemeleri
                komut2.Parameters.AddWithValue("@MusteriID", txtMusteriIDAra.Text);
                komut2.Parameters.AddWithValue("@AdiSoyadi", txtAdiSoyadi.Text);
                komut2.Parameters.AddWithValue("@Telefon", txtTelefon.Text);
                komut2.Parameters.AddWithValue("@UrunId", txtSeriNoAra.Text);
                komut2.Parameters.AddWithValue("@Marka", txtMarka.Text);
                komut2.Parameters.AddWithValue("@Model", txtModel.Text);
                komut2.Parameters.AddWithValue("@SeriNo", txtSeriNo.Text);
                komut2.Parameters.AddWithValue("@BirimFiyati", double.Parse(txtBirimFiyati.Text));
                komut2.Parameters.AddWithValue("@Miktari", int.Parse(txtMiktari.Text));
                komut2.Parameters.AddWithValue("@ToplamFiyati", double.Parse(txtToplamFiyati.Text));
                komut2.Parameters.AddWithValue("@KDV", int.Parse(txtKDV.Text));
                komut2.Parameters.AddWithValue("@Islemci", txtİslemci.Text);
                komut2.Parameters.AddWithValue("@IsletimSistemi", txtİsletimSistemi.Text);

              
                baglanti.Open();
                komut2.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün sepete eklendi.");
            }
            else 
            {
                string sorgu3 = "UPDATE Sepet SET Miktari = Miktari + @Miktari, " +
                        "ToplamFiyati = BirimFiyati * (Miktari + @Miktari) " +
                        "WHERE UrunId = @UrunId";
                SqlCommand komut3 = new SqlCommand(sorgu3, baglanti);
                komut3.Parameters.AddWithValue("@Miktari", int.Parse(txtMiktari.Text));
                komut3.Parameters.AddWithValue("@UrunId", txtSeriNoAra.Text);

                baglanti.Open();
                komut3.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Ürün miktarı güncellendi.");
                txtSeriNoAra.Text = "";
            
            }
            // Sepet tablosunu yenile
            SepetListele(dataGridView1, "SELECT * FROM Sepet");
            Yenile();

        }

        private void txtOdenen_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double tutar=0, odenen=0;
                tutar = double.Parse(lblToplamTutar.Text);
                odenen = double.Parse(txtOdenen.Text);
               
                double paraustu = odenen - tutar;
                txtParaUstu.Text = paraustu.ToString("C2");
            }
            catch { }
        }
        public int ESG(SqlCommand komut,string sorgu)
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
              
            }
            catch (Exception ex)
            {

                string hata = ex.Message;
                MessageBox.Show(hata);
            }
            finally { baglanti.Close(); }
            return sonuc;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex==0)
            {
                string sorgu2 = "DELETE FROM Sepet WHERE Id='" + dataGridView1.CurrentRow.Cells["Id"].Value.ToString() + "'";
                SqlCommand komut2 = new SqlCommand();
                ESG(komut2,sorgu2);
                Yenile();
                
            }
            if (e.ColumnIndex == 1)
            {
                string sorgu2 = "UPDATE Sepet SET Miktari=Miktari+1 WHERE Id='"+ dataGridView1.CurrentRow.Cells["Id"].Value.ToString() + "'";
                SqlCommand komut2 = new SqlCommand();
                ESG(komut2, sorgu2);
                string sorgu3 = "UPDATE Sepet SET  ToplamFiyati=BirimFiyati*Miktari WHERE Id='" + dataGridView1.CurrentRow.Cells["Id"].Value.ToString() + "'";
                SqlCommand komut3 = new SqlCommand();
                ESG(komut3, sorgu3);
                Yenile();
            }
            if (e.ColumnIndex == 2)
            {
                string sorgu2 = "UPDATE Sepet SET Miktari=Miktari-1 WHERE Id='" + dataGridView1.CurrentRow.Cells["Id"].Value.ToString() + "'";
                SqlCommand komut2 = new SqlCommand();
                ESG(komut2, sorgu2);
                string sorgu3 = "UPDATE Sepet SET  ToplamFiyati=BirimFiyati*Miktari WHERE Id='" + dataGridView1.CurrentRow.Cells["Id"].Value.ToString() + "'";
                SqlCommand komut3 = new SqlCommand();
                ESG(komut3, sorgu3);
                Yenile();
            }
        }

        private void btnSatisİptal_Click(object sender, EventArgs e)
        {
            string sorgu2 = "TRUNCATE TABLE Sepet";
            SqlCommand komut2= new SqlCommand();
            ESG(komut2,sorgu2);
            Yenile();
        }

        private void frmSatisYap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1) { comboÖdemeTürü.SelectedIndex = 0;txtOdenen.Focus(); }
            if (e.KeyCode == Keys.F2)
            { 
                comboÖdemeTürü.SelectedIndex = 1; 
                txtOdenen.Text = lblToplamTutar.Text ;
                txtParaUstu.Text = "0.00";
            }
            if (e.KeyCode == Keys.F3) { comboÖdemeTürü.SelectedIndex = 0; txtOdenen.Focus(); }
            if (e.KeyCode == Keys.F4) { btnSatisOnay.PerformClick(); }
            if (e.KeyCode == Keys.F5) { btnSatisİptal.PerformClick(); }
            
            if (e.KeyCode == Keys.F7) { btnUrunİade.PerformClick(); }
           
        }
        private void SatisYap(DataGridView dataGridView1)
        {
            try
            {
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    // Verileri DataGridView'den alıyoruz
                    int MusteriId = int.Parse(dataGridView1.Rows[i].Cells["MusteriId"].Value.ToString());
                    string AdiSoyadi = dataGridView1.Rows[i].Cells["AdiSoyadi"].Value.ToString();
                    string Telefon = dataGridView1.Rows[i].Cells["Telefon"].Value.ToString();
                    int UrunId = int.Parse(dataGridView1.Rows[i].Cells["UrunId"].Value.ToString());
                    string Marka = dataGridView1.Rows[i].Cells["Marka"].Value.ToString();
                    string Model = dataGridView1.Rows[i].Cells["Model"].Value.ToString();
                    string SeriNo = dataGridView1.Rows[i].Cells["SeriNo"].Value.ToString();
                    decimal BirimFiyati = decimal.Parse(dataGridView1.Rows[i].Cells["BirimFiyati"].Value.ToString());
                    int Miktari = int.Parse(dataGridView1.Rows[i].Cells["Miktari"].Value.ToString());
                    decimal ToplamFiyati = decimal.Parse(dataGridView1.Rows[i].Cells["ToplamFiyati"].Value.ToString());
                    int KDV = int.Parse(dataGridView1.Rows[i].Cells["KDV"].Value.ToString());
                    string islemci = dataGridView1.Rows[i].Cells["islemci"].Value.ToString();
                    string isletimsistemi = dataGridView1.Rows[i].Cells["isletimsistemi"].Value.ToString();
                    int SepetId = int.Parse(dataGridView1.Rows[i].Cells["Id"].Value.ToString());

                    // SQL sorgusu
                    string sorgu = "INSERT INTO Satis (MusteriId, AdiSoyadi, Telefon, UrunId, Marka, Model, SeriNo, BirimFiyati, Miktari, ToplamFiyati, KDV, islemci, isletimsistemi, SepetId, Tarih, Saat) " +
                                   "VALUES (@MusteriId, @AdiSoyadi, @Telefon, @UrunId, @Marka, @Model, @SeriNo, @BirimFiyati, @Miktari, @ToplamFiyati, @KDV, @islemci, @isletimsistemi, @SepetId, @Tarih, @Saat)";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);

                    // Parametreleri ekleyin
                    komut.Parameters.AddWithValue("@MusteriId", MusteriId);
                    komut.Parameters.AddWithValue("@AdiSoyadi", AdiSoyadi);
                    komut.Parameters.AddWithValue("@Telefon", Telefon);
                    komut.Parameters.AddWithValue("@UrunId", UrunId);
                    komut.Parameters.AddWithValue("@Marka", Marka);
                    komut.Parameters.AddWithValue("@Model", Model);
                    komut.Parameters.AddWithValue("@SeriNo", SeriNo);
                    komut.Parameters.AddWithValue("@BirimFiyati", BirimFiyati);
                    komut.Parameters.AddWithValue("@Miktari", Miktari);
                    komut.Parameters.AddWithValue("@ToplamFiyati", ToplamFiyati);
                    komut.Parameters.AddWithValue("@KDV", KDV);
                    komut.Parameters.AddWithValue("@islemci", islemci);
                    komut.Parameters.AddWithValue("@isletimsistemi", isletimsistemi);
                    komut.Parameters.AddWithValue("@SepetId", SepetId);
                    komut.Parameters.AddWithValue("@Tarih", DateTime.Now.Date); // Tarih kısmı sadece gün bilgisi
                    komut.Parameters.AddWithValue("@Saat", DateTime.Now); // Tarih ve saat bilgisi

                    // Bağlantıyı kontrol edin ve sorguyu çalıştırın
                    if (baglanti.State == System.Data.ConnectionState.Closed)
                    {
                        baglanti.Open();
                    }
                    komut.ExecuteNonQuery();
                    SqlCommand komut3 = new SqlCommand("UPDATE Urun SET miktar =miktar-'"+Miktari+"'WHERE Id='"+UrunId+"'",baglanti);
                    komut3.ExecuteNonQuery();


                   
                }

                // Sepeti temizleme sorgusu
                SqlCommand komut2 = new SqlCommand("DELETE FROM Sepet", baglanti);
                komut2.ExecuteNonQuery();
                MessageBox.Show("İşlem Başarılı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
        public bool durum;
        public void SepetteVarMı(TextBox serino)
        {
            durum = true;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM Sepet WHERE UrunId = @Urunıd", baglanti);
            komut.Parameters.AddWithValue("@UrunId", serino.Text);
            int count = (int)komut.ExecuteScalar();
            durum = count == 0; // Eğer ürün yoksa durum true
            baglanti.Close();
            
        }

        int satirsayisi = 0;
        private void btnSatisOnay_Click(object sender, EventArgs e)
        {
            SatisYap(dataGridView1);
            Yenile();
        }

        private void btnUrunİade_Click(object sender, EventArgs e)
        {
            frmUrunİade iade=new frmUrunİade();
            iade.Show();
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {

            printPreviewDialog1.Document = printDocument1; // PrintDocument bağlanıyor
            printPreviewDialog1.ShowDialog(); // Önizleme penceresi

        }

        // QR Kod Oluşturma Metodu
        private Bitmap QRKodOlustur(string icerik)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(icerik, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            return qrCode.GetGraphic(5); // 5: QR kod boyutu
        }



        //Fatura Yazdırma
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

                try
                {
                    Font font = new Font("Arial", 20);
                    SolidBrush firca = new SolidBrush(Color.Black);
                    Pen kalem = new Pen(Color.Black);

                    e.Graphics.DrawString("Düzenlenme Tarihi: " + DateTime.Now.ToLongDateString() + " " +
                            "" + DateTime.Now.ToLongTimeString(), font, firca, 50, 25);
                    e.Graphics.DrawLine(kalem, 50, 65, 770, 65);
                    e.Graphics.DrawLine(kalem, 50, 1000, 50, 65);

                    e.Graphics.DrawLine(kalem, 50, 1000, 770, 1000);
                    e.Graphics.DrawLine(kalem, 770, 1000, 770, 65);
                    ////////////////////////////////////////////////////
                   font = new Font("Arial", 20, FontStyle.Bold);
                    e.Graphics.DrawString("Ürün Listesi", font, firca, 350, 75);
                    e.Graphics.DrawLine(kalem, 50, 110, 770, 110);

                    font = new Font("Arial", 15, FontStyle.Bold);
                    e.Graphics.DrawString("Sıra", font, firca, 60, 118);
                    e.Graphics.DrawString("Marka", font, firca, 130, 118);
                    e.Graphics.DrawString("Seri No", font, firca, 240, 118);
                    e.Graphics.DrawString("Birim fiyat", font, firca, 350, 118);
                    e.Graphics.DrawString("Miktar", font, firca, 500, 118);
                    e.Graphics.DrawString("Toplam Fiyat", font, firca, 610, 118);
                    e.Graphics.DrawLine(kalem, 50, 150, 770, 150);
                    ////////////////////////////////////////////////////////
                    e.Graphics.DrawString("Ödenen=" + txtOdenen.Text + "  TL", font, firca, 60, 1025);
                    e.Graphics.DrawString("Paraüstü=" + txtParaUstu.Text + "  TL", font, firca, 60, 1065);
                    e.Graphics.DrawString("Genel Toplam=" + lblToplamTutar.Text + "  TL", font, firca, 480, 1065);
                    /////////////////////////////////////////////////////////
                    
                    // QR Kod İçeriği
                     string qrIcerik = "Müşteri Adı: " + dataGridView1.Rows[0].Cells["AdiSoyadi"].Value.ToString() +
                              "\nParaüstü: " + txtParaUstu.Text +
                              "\nGenel Toplam: " + lblToplamTutar.Text+
                              "\nSeri No:"+dataGridView1.Rows[0].Cells["SeriNo"].Value.ToString()+
                              "\nMiktar:"+dataGridView1.Rows[0].Cells["Miktari"].Value.ToString();


                    // QR Kod Oluşturma
                    Bitmap qrKod = QRKodOlustur(qrIcerik);

                    // QR Kodun Yazdırılması
                    e.Graphics.DrawImage(qrKod, new Rectangle(600, 800, 150, 150)); // Boyut ve konum ayarı
                    ///Ürün Lİstesi
                    int y = 160;

                    font = new Font("Arial", 15);
                    int i = 0;
                    while (i <= dataGridView1.Rows.Count - 2)
                    {
                        e.Graphics.DrawString((i + 1) + ".", font, firca, 60, y);
                        e.Graphics.DrawString(dataGridView1[8, i].Value.ToString(), font, firca, 130, y);
                        e.Graphics.DrawString(dataGridView1[10, i].Value.ToString(), font, firca, 250, y);
                        e.Graphics.DrawString(dataGridView1[11, i].Value.ToString(), font, firca, 360, y);
                        e.Graphics.DrawString(dataGridView1[12, i].Value.ToString(), font, firca, 510, y);
                        e.Graphics.DrawString(dataGridView1[13, i].Value.ToString(), font, firca, 620, y);
                        y = y + 25;
                        i = i + 1;

                        if (y > 1000)
                        {
                            e.Graphics.DrawString("Devamı Diğer Sayfada---->", font, firca, 700, y + 50);
                            y = 50;
                            break;

                        }
                    }
                    if (i < satirsayisi)
                    {
                        e.HasMorePages = true;
                    }
                    else
                    {
                        e.HasMorePages = false;
                        i = 0;
                    }


                    StringFormat strformat = new StringFormat();
                    strformat.Alignment = StringAlignment.Far;
                    return;

                }
                catch
                {
                    ;

                }

        }
    }
}
