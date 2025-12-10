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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bilgisayar_Satis_Otomasyonu
{
    public partial class frmKullaniciGirisi : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        static string cmdStr = string.Empty;
        int ID = 0;
        public frmKullaniciGirisi()
        {
            InitializeComponent();
        }

        private void lblYeniKullanici_Click(object sender, EventArgs e)
        {
            frmYeniKullanici yk=new frmYeniKullanici();
            yk.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.CheckState == CheckState.Checked)
            {
                txtSifre.UseSystemPasswordChar = true;
                checkBox1.Text = "Gizle";
            }
           else if (checkBox1.CheckState == CheckState.Unchecked)
            {
                txtSifre.UseSystemPasswordChar = false;
                checkBox1.Text = "Göster";
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtKullaniciAdi.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("KUllanıcı Adı ve/veya Şifre Hatalı!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("select * from Kullanici where KullaniciAdi='" + txtKullaniciAdi.Text + "'and Sifre='" + txtSifre.Text + "'", baglanti);
                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    frmAnaSayfa anasayfa = new frmAnaSayfa();
                    anasayfa.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Kullanıcı Adı ve/veya Sifrenizi Kontrol Ediniz", "Uyarı-2", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                baglanti.Close();
            }
        }

        private void btnİptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmKullaniciGirisi_Load(object sender, EventArgs e)
        {
            txtKullaniciAdi.Focus();
            txtSifre.TabIndex = 1;
            this.AcceptButton = btnGiris; // Enter tuşunu butona bağla

        }

        private void txtSifre_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
