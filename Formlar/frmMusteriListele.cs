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
    public partial class frmMusteriListele : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmMusteriListele()
        {
            InitializeComponent();
        }
        private void ListeleMusteri()
        {
            try
            {

                baglanti.Open();

                // Müşteri bilgilerini almak için sorgu
                string query = "SELECT * FROM Musteri";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, baglanti))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // DataGridView'e verileri bağlama
                    dataGridView1.DataSource = dataTable;

            }   }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
      

        private void frmMusteriListele_Load(object sender, EventArgs e)
        {
            ListeleMusteri();
            Hesapla();
        }

       
        int key = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            key = Convert.ToInt32(row.Cells[0].Value);
            txtId.Text = row.Cells[0].Value.ToString();
            txtAdiSoyadi.Text = row.Cells[1].Value.ToString();
            maskedTelefon.Text = row.Cells[2].Value.ToString();
            txtAdres.Text = row.Cells[3].Value.ToString();
            txtEmail.Text = row.Cells[4].Value.ToString();
            
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void Hesapla()
        {
            lblToplamMusSayisi.Text = "Toplam "+(dataGridView1.Rows.Count - 1) + "Müşteri Kayıt Listelendi";
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncelleme yapılacak veriler
            string AdiSoyadi = txtAdiSoyadi.Text;
            string Telefon = maskedTelefon.Text;
            string Adres = txtAdres.Text;
            string Email = txtEmail.Text;
            

            if (key == 0)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                baglanti.Open();

                // SQL UPDATE sorgusu
                string query = "UPDATE Musteri " +
                               "SET AdiSoyadi = @AdiSoyadi, Telefon = @Telefon, Adres = @Adres, Email = @Email, " +
                               "WHERE Id = @Id";

                using (SqlCommand command = new SqlCommand(query, baglanti))
                {
                    // Parametreleri ekliyoruz
                    command.Parameters.AddWithValue("@marka", AdiSoyadi);
                    command.Parameters.AddWithValue("@model", Telefon);
                    command.Parameters.AddWithValue("@serino", Adres);
                    command.Parameters.AddWithValue("@alisfiyati", Email);
                    
                    command.Parameters.AddWithValue("@id", key); // Güncellenen ürünün Id'si

                    // Sorguyu çalıştırıyoruz
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Ürün başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ListeleMusteri(); // Güncellenmiş listeyi yeniden yükler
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

        private void btnSil_Click(object sender, EventArgs e)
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
                    string query = "DELETE FROM Musteri WHERE Id = @Id";

                    using (SqlCommand command = new SqlCommand(query, baglanti))
                    {
                        // Parametre ekliyoruz
                        command.Parameters.AddWithValue("@Id", key);

                        // Sorguyu çalıştırıyoruz
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Ürün başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ListeleMusteri(); // Güncellenmiş listeyi yeniden yükler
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
    }
}
