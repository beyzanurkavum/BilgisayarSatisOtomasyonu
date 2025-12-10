using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bilgisayar_Satis_Otomasyonu.Classlar
{
    class Kullanici
    {
        SqlConnection baglanti = new SqlConnection("Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True");

        private string adisoyadi;
        private string telefon;
        string adres;
        string email;
        string kullaniciadi;
        string sifre;
        string gorevi;
        string resim;

        public string AdiSoyadi 
        { get { return adisoyadi; }
            set { adisoyadi = value; } 
        }

        public string Telefon { get => telefon; set => telefon = value; }
        public string Adres { get => adres; set => adres = value; }
        public string Email { get => email; set => email = value; }
        public string Kullaniciadi { get => kullaniciadi; set => kullaniciadi = value; }
        public string Sifre { get => sifre; set => sifre = value; }
        public string Gorevi { get => gorevi; set => gorevi = value; }
        public string Resim { get => resim; set => resim = value; }

        public void KullaciGirisi(TextBox sifretxt,TextBox kullaniciaditxt)
        {
            if(kullaniciaditxt.Text==""||sifretxt.Text=="")
            {
                MessageBox.Show("KUllanıcı Adı ve/veya Şifre Hatalı!!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("select *from kullanici where kullanici adi='"+kullaniciaditxt+"'and sifre='"+sifretxt+"'", baglanti);
                SqlDataReader dr=komut.ExecuteReader();
                if (dr.Read())
                { 
                    frmAnaSayfa anasayfa = new frmAnaSayfa();
                    anasayfa.Show();
                    frmKullaniciGirisi.ActiveForm.Visible = false;

                }
                else
                {
                    MessageBox.Show("Kullanıcı Adı ve/veya Sifrenizi Kontrol Ediniz","Uyarı-2", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                baglanti.Close();
            }
        }
        public void YeniKullanici(string _AdiSoyadi,string _TelNo,string _Adres,string _Email,string _KullaniciAdi,string _Sifre,string _SifreTekrar,string _Gorevi,string _Resim)
        {
            AdiSoyadi = _AdiSoyadi;
            Telefon= _TelNo;
            Adres= _Adres;
            Email= _Email;
            Kullaniciadi = _KullaniciAdi;
            Sifre= _Sifre;
            Gorevi= _Gorevi;
            Resim= _Resim;
            if (Sifre==_SifreTekrar)
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand("insert into kullanici values('" + AdiSoyadi + "','" + Telefon + "','" + Adres + "','" + Email + "','" + Kullaniciadi + "','" + Sifre + "','" + Gorevi + "','" + Resim + "',)");
                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("Yeni Kullanıcı Eklendi", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Şifreler Uyuşmuyor","Uyarı",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
           
        }
    }
}
