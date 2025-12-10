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
using Bilgisayar_Satis_Otomasyonu.Formlar;

namespace Bilgisayar_Satis_Otomasyonu
{
    public partial class frmAnaSayfa : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection conn = new SqlConnection(connStr);

        public frmAnaSayfa()
        {
            InitializeComponent();
        }
        private void FormGetir(Form frm)
        {
            panelSayfalar.Controls.Clear();
            frm.MdiParent = this;
            frm.FormBorderStyle= FormBorderStyle.None;
            frm.Dock = DockStyle.Left;
            panelSayfalar.Controls.Add(frm);
            frm.Show();

        }
        private void frmAnaSayfa_Load(object sender, EventArgs e)
        {

        }
        
        private void btnBilgisayarEkle_Click(object sender, EventArgs e)
        {
            frmBilgisayarEkle bilekle = new frmBilgisayarEkle();
            FormGetir(bilekle);
        }

        private void btnKullanıcıEkle_Click(object sender, EventArgs e)
        {
            frmYeniKullanici yeni=new frmYeniKullanici();
            FormGetir(yeni);
        }

        private void btnBilgisayarListele_Click(object sender, EventArgs e)
        {
            frmBilgisayarListele billiste=new frmBilgisayarListele();
            FormGetir(billiste);
        }

        private void btnKullanıcıListele_Click(object sender, EventArgs e)
        {
            frmKullaniciListele kullaniciListele = new frmKullaniciListele();
            FormGetir(kullaniciListele);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("ÇIKMAK İSTİYOR MUSUNUZ?","Çıkış",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if(dialog==DialogResult.Yes)Application.Exit();
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            frmMusteriEkle frmMusteriEkle = new frmMusteriEkle();
            FormGetir(frmMusteriEkle);
        }

        private void btnMusteriListele_Click(object sender, EventArgs e)
        {
            frmMusteriListele frmMusteriListele = new frmMusteriListele();  
            FormGetir(frmMusteriListele);
        }

        private void müşteriListesiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMusteriListele m=new frmMusteriListele();
            FormGetir(m);
        }

        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            frmSatisYap frmsat=new frmSatisYap();
            FormGetir(frmsat);
        }

        private void btnYapilanSatislar_Click(object sender, EventArgs e)
        {
            frmSatisListele frmSatisListele = new frmSatisListele();
            FormGetir(frmSatisListele);
        }

        private void ürünEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBilgisayarEkle fr=new frmBilgisayarEkle();
            FormGetir(fr);
        }

        private void ürünListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBilgisayarListele fa=new frmBilgisayarListele();
            FormGetir(fa);
        }

        private void kullanıcıEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmYeniKullanici yeniKullanici = new frmYeniKullanici();
            FormGetir(yeniKullanici);
        }

        private void kullanıcıListeleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmKullaniciListele KullaniciListele = new frmKullaniciListele();
            FormGetir(KullaniciListele);

        }

        private void müşteriEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMusteriEkle a=new frmMusteriEkle();
            FormGetir(a);
        }

        private void satışYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSatisYap b=new frmSatisYap();    
            FormGetir(b);
        }

        private void yapılanSatışlarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSatisListele c=new frmSatisListele();
            FormGetir(c);
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("ÇIKMAK İSTİYOR MUSUNUZ?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes) Application.Exit();
        }

        private void ürünlerToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
