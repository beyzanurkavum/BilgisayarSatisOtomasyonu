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
    public partial class frmSatisListele : Form
    {
        static string connStr = "Data Source=DESKTOP-HMOTRON;Initial Catalog=Bilgisayar;Integrated Security=True";
        SqlConnection baglanti = new SqlConnection(connStr);
        public frmSatisListele()
        {
            InitializeComponent();
        }
        public DataTable Listele(DataGridView dgrid, string sorgu)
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
        private void frmSatisListele_Load(object sender, EventArgs e)
        {
            Listele(dataGridView1,"select *from Satis");
        }

        private void txtUrunIdAra_TextChanged(object sender, EventArgs e)
        {
            if(txtUrunIdAra.Text=="") Listele(dataGridView1, "select *from Satis");
            Listele(dataGridView1, "select *from Satis where UrunId like'%"+txtUrunIdAra.Text+"%'");
        }

        private void txtMarkaAra_TextChanged(object sender, EventArgs e)
        {
            Listele(dataGridView1, "select *from Satis where Marka like '%" + txtMarkaAra.Text + "%'");
        }

        private void dateGunluk_ValueChanged(object sender, EventArgs e)
        {
            Listele(dataGridView1, "select *from Satis where Tarih=convert(date,'"+dateGunluk.Text+"',104)");
        }

        private void btnIkiTarihArasi_Click(object sender, EventArgs e)
        {
            Listele(dataGridView1, "select *from Satis where Tarih between convert(date,'" + dateBaslangıc.Text + "',104) and convert(date,'" + dateBitis.Text + "',104) ");
        }

        private void btnAyGetir_Click(object sender, EventArgs e)
        {
            Listele(dataGridView1, "select *from Satis where month (Tarih)='" + txtAy.Text + "' and year(Tarih)='" + txtYıl.Text + "' ");
        }

        private void btnYilGetir_Click(object sender, EventArgs e)
        {
            Listele(dataGridView1, "select *from Satis where  year(Tarih)='" + txtYil2.Text + "'");
        }

        private void btnExeleAktar_Click(object sender, EventArgs e)
        {
            try
            {
                // Excel uygulaması oluşturuluyor
                Microsoft.Office.Interop.Excel.Application uygulama = new Microsoft.Office.Interop.Excel.Application();
                uygulama.Visible = true;

                // Yeni bir Excel kitabı ve sayfası oluşturuluyor
                Microsoft.Office.Interop.Excel.Workbook kitap = uygulama.Workbooks.Add(System.Reflection.Missing.Value);
                Microsoft.Office.Interop.Excel.Worksheet sayfa = (Microsoft.Office.Interop.Excel.Worksheet)kitap.Sheets[1];

                // Sütun başlıklarını Excel'e yazdır
                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    Microsoft.Office.Interop.Excel.Range range = (Microsoft.Office.Interop.Excel.Range)sayfa.Cells[1, i + 1];
                    range.Value2 = dataGridView1.Columns[i].HeaderText;
                }

                // Hücre verilerini Excel'e yazdır
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    {
                        object value = dataGridView1.Rows[i].Cells[j].Value;

                        // Tarih ve Saat sütunları için özel formatlama
                        if (dataGridView1.Columns[j].HeaderText == "Tarih" && value != null && DateTime.TryParse(value.ToString(), out DateTime tarih))
                        {
                            value = tarih.ToString("dd.MM.yyyy"); // Tarih formatı
                        }
                        else if (dataGridView1.Columns[j].HeaderText == "Saat" && value != null && DateTime.TryParse(value.ToString(), out DateTime saat))
                        {
                            value = saat.ToString("HH:mm:ss"); // Saat formatı
                        }
                        else if (dataGridView1.Columns[j].HeaderText == "UrunId" || dataGridView1.Columns[j].HeaderText == "SeriNo")
                        {
                            // Ürün ID ve Seri No'nun string olarak aktarılmasını sağla
                            value = "'" + value?.ToString(); // Excel'de tam olarak yazdırılması için
                        }

                        // Excel hücresine değer atanıyor
                        Microsoft.Office.Interop.Excel.Range range = (Microsoft.Office.Interop.Excel.Range)sayfa.Cells[i + 2, j + 1];
                        range.Value2 = value;
                    }
                }

                // Sütun formatlarını uygula
                sayfa.Columns["E:E"].NumberFormat = "dd.MM.yyyy"; // Tarih formatı
                sayfa.Columns["H:H"].NumberFormat = "dd.MM.yyyy HH:mm:ss"; // Tarih ve saat formatı
                sayfa.Columns["F:F"].NumberFormat = "#,##0.00"; // Ondalık sayı formatı

                MessageBox.Show("Veriler başarıyla Excel'e aktarıldı!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }

        }
    }

}
