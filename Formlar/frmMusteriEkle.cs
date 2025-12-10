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
    public partial class frmMusteriEkle : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmMusteriEkle()
        {
            InitializeComponent();
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {

                string query = "INSERT INTO Musteri (AdiSoyadi,Telefon,Adres,Email)" +
                               "VALUES (@AdiSoyadi,@Telefon,@Adres,@Email)";

                SqlCommand command = new SqlCommand(query, baglanti);

                // Parametreler
                command.Parameters.AddWithValue("@AdiSoyadi",txtAdiSoyadi.Text);
                command.Parameters.AddWithValue("@Telefon",maskedTelefon.Text);
                command.Parameters.AddWithValue("@Adres",txtAdres.Text);
                command.Parameters.AddWithValue("@Email",txtEmail.Text);
               

                
               
                baglanti.Open();
                command.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Müşteri başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmMusteriEkle_Load(object sender, EventArgs e)
        {
            txtAdiSoyadi.Focus();
            
            this.AcceptButton = btnEkle; // Enter tuşunu butona bağla
        }
    }
}
