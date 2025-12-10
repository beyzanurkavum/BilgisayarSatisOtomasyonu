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

namespace Bilgisayar_Satis_Otomasyonu
{
    public partial class frmBilgisayarEkle : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);

        public frmBilgisayarEkle()
        {
            InitializeComponent();
        }

        private void frmBilgisayarEkle_Load(object sender, EventArgs e)
        {
            comboMarka.Focus();
            this.AcceptButton = btnEkle; // Enter tuşunu butona bağla
            MarkaDoldur();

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

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {

                string query = "INSERT INTO Urun (marka, model, serino, uretimtarihi, alistarihi, alisfiyati, satisfiyati, kdv, islemci, isletimsistemi, bellek, ekrankarti, renk, resim,miktar) " +
                               "VALUES (@marka, @model, @serino, @uretimtarihi, @alistarihi, @alisfiyati, @satisfiyati, @kdv, @islemci, @isletimsistemi, @bellek, @ekrankarti, @renk, @resim,@miktar)";

                SqlCommand command = new SqlCommand(query, baglanti);

                // Parametreler
                command.Parameters.AddWithValue("@marka", comboMarka.Text);
                command.Parameters.AddWithValue("@model", comboModel.Text);
                command.Parameters.AddWithValue("@serino", txtSeriNo.Text);
                command.Parameters.AddWithValue("@uretimtarihi", dateUretim.Value);
                command.Parameters.AddWithValue("@alistarihi", dateGelis.Value);
                command.Parameters.AddWithValue("@alisfiyati", Math.Round(decimal.Parse(txtAlısFiyati.Text), 2));
                command.Parameters.AddWithValue("@satisfiyati", Math.Round(decimal.Parse(txtSatisFiyati.Text), 2));
                //command.Parameters.AddWithValue("@alisfiyati", decimal.Parse(txtAlısFiyati.Text));
                //command.Parameters.AddWithValue("@satisfiyati", decimal.Parse(txtSatisFiyati.Text));
                command.Parameters.AddWithValue("@kdv", decimal.Parse(txtKDV.Text));
                command.Parameters.AddWithValue("@islemci", txtİslemci.Text);
                command.Parameters.AddWithValue("@isletimsistemi", txtİsletimSistemi.Text);
                command.Parameters.AddWithValue("@bellek", txtHafiza.Text);
                command.Parameters.AddWithValue("@ekrankarti", txtEkranKarti.Text);
                command.Parameters.AddWithValue("@renk", txtrRenk.Text);
              
                command.Parameters.AddWithValue("@miktar", int.Parse(txtMiktar.Text));


                // Resim dosya yolunu sakla
                string resimYolu = pictureBox1.ImageLocation;
                if (string.IsNullOrEmpty(resimYolu))
                {
                    MessageBox.Show("Lütfen bir resim seçiniz.", "Hata");
                    return;
                }
                command.Parameters.AddWithValue("@resim", resimYolu);

               
                baglanti.Open();
                command.ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Bilgisayar başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }




        private void btnResimSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.ShowDialog();
            pictureBox1.ImageLocation=file.FileName;
        }

        private void comboMarka_Click(object sender, EventArgs e)
        {
            comboMarka.Text = "";
        }

        private void comboModel_Click(object sender, EventArgs e)
        {
            comboModel.Text = "";
        }
    }
}
