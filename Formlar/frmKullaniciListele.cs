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
    public partial class frmKullaniciListele : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmKullaniciListele()
        {
            InitializeComponent();
        }
        private void ListeleKullanici()
        {
            try
            {

                string query = "SELECT Id, AdiSoyadi, TelNo, Adres, Email, KullaniciAdi, Gorevi, Resim " +
                               "FROM Kullanici";

                SqlDataAdapter adapter = new SqlDataAdapter(query, baglanti);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                dataGridView1.DataSource = dataTable; // DataGridView'e veriyi bağlama

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        int key = 0;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            key = Convert.ToInt32(row.Cells[0].Value);
            txtAdiSoyadi.Text = row.Cells[1].Value.ToString();
            txtTelefonNo.Text = row.Cells[2].Value.ToString();
            txtAdres.Text = row.Cells[3].Value.ToString();
            txtEmail.Text = row.Cells[4].Value.ToString();
            txtKullaniciAdi.Text = row.Cells[5].Value.ToString();
            txtGorevi.Text = row.Cells[6].Value.ToString();
            pictureBoxResim.ImageLocation = row.Cells[7].Value.ToString();
            
        }

        private void frmKullaniciListele_Load(object sender, EventArgs e)
        {
            ListeleKullanici();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
