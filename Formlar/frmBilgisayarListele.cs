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

namespace Bilgisayar_Satis_Otomasyonu.Formlar
{
    public partial class frmBilgisayarListele : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmBilgisayarListele()
        {
            InitializeComponent();

        }
        int key = 0;
        
        private void ListeleUrunler()
        {
            try
            {
              
                    string query = "SELECT Id, marka, model, serino, uretimtarihi, alistarihi, alisfiyati, satisfiyati, kdv, islemci, isletimsistemi, bellek, ekrankarti, renk,resim, miktar " +
                                   "FROM Urun";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, baglanti);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    BilgisarlistDgv.DataSource = dataTable; // DataGridView'e veriyi bağlama
             
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MarkaDoldur()
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT * FROM TBLMarka", baglanti);
                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                baglanti.Close();
                comboMarka.DataSource = dt; // Veriyi ComboBox'a bağla
                comboMarka.DisplayMember = "Marka"; // Görünecek olan sütun
                comboMarka.ValueMember = "id"; // Arka planda ID tutulacak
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

        private void ModelDoldur(int markaID)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT id, Model FROM TBLModel WHERE Markaid = @MarkaId", baglanti);
                komut.Parameters.AddWithValue("@MarkaId", markaID);
                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                baglanti.Close();
                comboModel.DataSource = dt; // Veriyi ComboBox'a bağla
                comboModel.DisplayMember = "Model"; // Görünecek olan sütun
                comboModel.ValueMember = "id"; // Arka planda ID tutulacak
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

        private void frmBilgisayarListele_Load(object sender, EventArgs e)
        {
            ListeleUrunler();
            Hesapla();
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.ShowDialog();
            pictureBox1.ImageLocation=dlg.FileName;
        }

        private void btnMarkaModelGuncelle_Click(object sender, EventArgs e)
        {
            lblYeniMarka.Text=comboMarka.Text;
            lblYeniMarka.Text=comboModel.Text;
        }

        private void BilgisarlistDgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            MarkaDoldur();
            DataGridViewRow row = BilgisarlistDgv.Rows[e.RowIndex];
            key = Convert.ToInt32(row.Cells[0].Value);
            txtID.Text=row.Cells[0].Value.ToString();
            lblYeniMarka.Text = row.Cells[1].Value.ToString();
            lblYeniModel.Text = row.Cells[2].Value.ToString();
            txtSeriNo.Text = row.Cells[3].Value.ToString();
            txtAlısFiyati.Text = row.Cells[6].Value.ToString();
            txtSatisFiyati.Text = row.Cells[7].Value.ToString();
            txtKDV.Text = row.Cells[8].Value.ToString();
            txtİslemci.Text = row.Cells[9].Value.ToString();
            txtİsletimSistemi.Text = row.Cells[10].Value.ToString();
            txtHafiza.Text = row.Cells[11].Value.ToString();
            txtEkranKarti.Text = row.Cells[12].Value.ToString();
            txtrRenk.Text = row.Cells[13].Value.ToString();
            pictureBox1.ImageLocation = row.Cells[14].Value.ToString();
            txtMiktar.Text = row.Cells[15].Value.ToString();
        }

        private void comboMarka_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboMarka.SelectedValue != null)
            {
                int markaID = Convert.ToInt32(comboMarka.SelectedIndex);
                ModelDoldur(markaID + 1); // Model doldur metoduna ID'yi gönder
            }  
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncelleme yapılacak veriler
            string yeniMarka = lblYeniMarka.Text;
            string yeniModel = lblYeniModel.Text;
            string yeniSeriNo = txtSeriNo.Text;
            decimal alisFiyati = Convert.ToDecimal(txtAlısFiyati.Text);
            decimal satisFiyati = Convert.ToDecimal(txtSatisFiyati.Text);
            decimal kdv = Convert.ToDecimal(txtKDV.Text);
            string islemci = txtİslemci.Text;
            string isletimSistemi = txtİsletimSistemi.Text;
            string bellek = txtHafiza.Text;
            string ekranKarti = txtEkranKarti.Text;
            string renk = txtrRenk.Text;
            int miktar = Convert.ToInt32(txtMiktar.Text);
            string resim = pictureBox1.ImageLocation;

            if (key == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                    baglanti.Open();

                    // SQL UPDATE sorgusu
                    string query = "UPDATE Urun " +
                                   "SET marka = @marka, model = @model, serino = @serino, alisfiyati = @alisfiyati, " +
                                   "satisfiyati = @satisfiyati, kdv = @kdv, islemci = @islemci, isletimsistemi = @isletimsistemi, " +
                                   "bellek = @bellek, ekrankarti = @ekrankarti, renk = @renk, miktar = @miktar, resim = @resim " +
                                   "WHERE Id = @id";

                    using (SqlCommand command = new SqlCommand(query, baglanti))
                    {
                        // Parametreleri ekliyoruz
                        command.Parameters.AddWithValue("@marka", yeniMarka);
                        command.Parameters.AddWithValue("@model", yeniModel);
                        command.Parameters.AddWithValue("@serino", yeniSeriNo);
                        command.Parameters.AddWithValue("@alisfiyati", alisFiyati);
                        command.Parameters.AddWithValue("@satisfiyati", satisFiyati);
                        command.Parameters.AddWithValue("@kdv", kdv);
                        command.Parameters.AddWithValue("@islemci", islemci);
                        command.Parameters.AddWithValue("@isletimsistemi", isletimSistemi);
                        command.Parameters.AddWithValue("@bellek", bellek);
                        command.Parameters.AddWithValue("@ekrankarti", ekranKarti);
                        command.Parameters.AddWithValue("@renk", renk);
                        command.Parameters.AddWithValue("@miktar", miktar);
                        command.Parameters.AddWithValue("@resim", resim);
                        command.Parameters.AddWithValue("@id", key); // Güncellenen ürünün Id'si

                        // Sorguyu çalıştırıyoruz
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Ürün başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListeleUrunler(); // Güncellenmiş listeyi yeniden yükler
                        }
                        else
                        {
                            MessageBox.Show("Ürün güncellenemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Hesapla();
        }
        private void AramaYap(string seriNo)
        {
            try
            {

                baglanti.Open();

                // Seri numarasına göre filtreleme sorgusu
                string query = "SELECT * FROM Urun WHERE serino LIKE @serino";

                using (SqlCommand command = new SqlCommand(query, baglanti))
                {
                    // Parametre ekleme
                    command.Parameters.AddWithValue("@serino", "%" + seriNo + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // DataGridView'e sonuçları bağlama
                        BilgisarlistDgv.DataSource = dataTable;
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { baglanti.Close(); }
        }
        void Hesapla()
        {
            double geneltutar = 0;
            for (int i = 0; i < BilgisarlistDgv.Rows.Count - 1; i++)
            {
                double miktari = double.Parse(BilgisarlistDgv.Rows[i].Cells["miktar"].Value.ToString());
                double alisfiyati = double.Parse(BilgisarlistDgv.Rows[i].Cells["alisfiyati"].Value.ToString());
                double tutar=miktari*alisfiyati;
                geneltutar += tutar;
            }
            lblToplamMaliyet.Text = "Toplam Maliyet=" + geneltutar.ToString("C");
            lblToplamBilSayisi.Text=(BilgisarlistDgv.Rows.Count-1)+"Kayıt Listelendi";
         }
        private void btnSıl_Click(object sender, EventArgs e)
        {
         
            if (key == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Kullanıcıdan silme işlemi için onay al
                DialogResult dialogResult = MessageBox.Show("Seçilen ürünü silmek istediğinizden emin misiniz?",
                                                            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    
                        baglanti.Open();

                        // Silme işlemi için SQL sorgusu
                        string query = "DELETE FROM Urun WHERE Id = @id";

                        using (SqlCommand command = new SqlCommand(query, baglanti))
                        {
                            // Parametre ekliyoruz
                            command.Parameters.AddWithValue("@id", key);

                            // Sorguyu çalıştırıyoruz
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Ürün başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ListeleUrunler(); // Güncellenmiş listeyi yeniden yükler
                            }
                            else
                            {
                                MessageBox.Show("Ürün silinemedi. Lütfen tekrar deneyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Hesapla();
        }

        private void txtSeriNoImei_TextChanged(object sender, EventArgs e)
        {
            AramaYap(txtSeriNoImei.Text);
        }

        private void txtSeriNoImei_Click(object sender, EventArgs e)
        {
            txtSeriNoImei.Text = "";
        }

        private void lblToplamMaliyet_Click(object sender, EventArgs e)
        {

        }
    }
}
    

