using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Bilgisayar_Satis_Otomasyonu
{
    public partial class frmYeniKullanici : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmYeniKullanici()
        {
            InitializeComponent();
        }
        
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAdiSoyadi.Text=="" || maskedTelefon.Text=="" || txtAdres.Text==""||txtEmail.Text==""||txtKullaniciAdi.Text==""||txtSifre.Text==""||txtSifreTekrar.Text==""||txtGorevi.Text=="")
            {
                MessageBox.Show("Lütfen tüm alanları eksiksiz doldurunuz!! ", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    baglanti.Open();
                    SqlCommand komut = new SqlCommand( "insert into Kullanici values('" + txtAdiSoyadi.Text + "','" + maskedTelefon.Text + "','" + txtAdres.Text  + "','" + txtEmail.Text + "','" + txtKullaniciAdi.Text + "','" + txtSifre.Text + "','" + txtSifreTekrar.Text + "','" + txtGorevi.Text + "','"+pictureBoxResim.ImageLocation+"')",baglanti);

                    komut.ExecuteNonQuery();
                    MessageBox.Show("Üye Başarıyla Eklendi");

                    Temizle();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
                finally {
                    baglanti.Close();
                }

            }

        }

        private void Temizle()
        {
            txtAdiSoyadi.Clear();
            maskedTelefon.Clear();
            txtAdres.Clear();
            txtEmail.Clear();
            txtKullaniciAdi.Clear();
            txtSifre.Clear();
            txtSifreTekrar.Clear();
            txtGorevi.Clear();
            
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog file= new OpenFileDialog();
            file.ShowDialog();
            if (file.ShowDialog()==DialogResult.OK)
            {
                pictureBoxResim.ImageLocation = file.FileName;
            }
        }

        private void frmYeniKullanici_Load(object sender, EventArgs e)
        {
            txtKullaniciAdi.Focus();
            this.AcceptButton = btnEkle;// Enter tuşunu butona bağla
            
        }
    }
}
