namespace Bilgisayar_Satis_Otomasyonu
{
    partial class frmAnaSayfa
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAnaSayfa));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCikis = new System.Windows.Forms.Button();
            this.ımageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnBilgisayarEkle = new System.Windows.Forms.Button();
            this.btnBilgisayarListele = new System.Windows.Forms.Button();
            this.btnKullanıcıEkle = new System.Windows.Forms.Button();
            this.btnKullanıcıListele = new System.Windows.Forms.Button();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.btnMusteriListele = new System.Windows.Forms.Button();
            this.btnSatisYap = new System.Windows.Forms.Button();
            this.btnYapilanSatislar = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ürünlerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ürünEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ürünListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kullanıcılarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kullanıcıEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kullanıcıListeleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriListesiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.satışlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.satışYapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yapılanSatışlarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hakkındaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yardımToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panelSayfalar = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RosyBrown;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnCikis);
            this.panel1.Controls.Add(this.btnBilgisayarEkle);
            this.panel1.Controls.Add(this.btnBilgisayarListele);
            this.panel1.Controls.Add(this.btnKullanıcıEkle);
            this.panel1.Controls.Add(this.btnKullanıcıListele);
            this.panel1.Controls.Add(this.btnMusteriEkle);
            this.panel1.Controls.Add(this.btnMusteriListele);
            this.panel1.Controls.Add(this.btnSatisYap);
            this.panel1.Controls.Add(this.btnYapilanSatislar);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1053, 138);
            this.panel1.TabIndex = 0;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCikis.ImageKey = "cıkıs.png";
            this.btnCikis.ImageList = this.ımageList1;
            this.btnCikis.Location = new System.Drawing.Point(913, 36);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(98, 97);
            this.btnCikis.TabIndex = 12;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // ımageList1
            // 
            this.ımageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ımageList1.ImageStream")));
            this.ımageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.ımageList1.Images.SetKeyName(0, "bilg.png");
            this.ımageList1.Images.SetKeyName(1, "billiste.png");
            this.ımageList1.Images.SetKeyName(2, "müşteri ekle.png");
            this.ımageList1.Images.SetKeyName(3, "müşterilistele.png");
            this.ımageList1.Images.SetKeyName(4, "sepet.png");
            this.ımageList1.Images.SetKeyName(5, "musteriele.png");
            this.ımageList1.Images.SetKeyName(6, "yapılansatıslar.png");
            this.ımageList1.Images.SetKeyName(7, "cıkıs.png");
            // 
            // btnBilgisayarEkle
            // 
            this.btnBilgisayarEkle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnBilgisayarEkle.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBilgisayarEkle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnBilgisayarEkle.ImageKey = "bilg.png";
            this.btnBilgisayarEkle.ImageList = this.ımageList1;
            this.btnBilgisayarEkle.Location = new System.Drawing.Point(11, 36);
            this.btnBilgisayarEkle.Name = "btnBilgisayarEkle";
            this.btnBilgisayarEkle.Size = new System.Drawing.Size(107, 97);
            this.btnBilgisayarEkle.TabIndex = 3;
            this.btnBilgisayarEkle.Text = "Bilgisayar Ekle";
            this.btnBilgisayarEkle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBilgisayarEkle.UseVisualStyleBackColor = false;
            this.btnBilgisayarEkle.Click += new System.EventHandler(this.btnBilgisayarEkle_Click);
            // 
            // btnBilgisayarListele
            // 
            this.btnBilgisayarListele.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnBilgisayarListele.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBilgisayarListele.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnBilgisayarListele.ImageKey = "billiste.png";
            this.btnBilgisayarListele.ImageList = this.ımageList1;
            this.btnBilgisayarListele.Location = new System.Drawing.Point(124, 36);
            this.btnBilgisayarListele.Name = "btnBilgisayarListele";
            this.btnBilgisayarListele.Size = new System.Drawing.Size(107, 97);
            this.btnBilgisayarListele.TabIndex = 4;
            this.btnBilgisayarListele.Text = "Bilgisayar Listele";
            this.btnBilgisayarListele.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBilgisayarListele.UseVisualStyleBackColor = false;
            this.btnBilgisayarListele.Click += new System.EventHandler(this.btnBilgisayarListele_Click);
            // 
            // btnKullanıcıEkle
            // 
            this.btnKullanıcıEkle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnKullanıcıEkle.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKullanıcıEkle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnKullanıcıEkle.ImageKey = "müşteri ekle.png";
            this.btnKullanıcıEkle.ImageList = this.ımageList1;
            this.btnKullanıcıEkle.Location = new System.Drawing.Point(237, 36);
            this.btnKullanıcıEkle.Name = "btnKullanıcıEkle";
            this.btnKullanıcıEkle.Size = new System.Drawing.Size(107, 97);
            this.btnKullanıcıEkle.TabIndex = 5;
            this.btnKullanıcıEkle.Text = "Kullanıcı Ekle";
            this.btnKullanıcıEkle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnKullanıcıEkle.UseVisualStyleBackColor = false;
            this.btnKullanıcıEkle.Click += new System.EventHandler(this.btnKullanıcıEkle_Click);
            // 
            // btnKullanıcıListele
            // 
            this.btnKullanıcıListele.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnKullanıcıListele.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKullanıcıListele.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnKullanıcıListele.ImageKey = "müşterilistele.png";
            this.btnKullanıcıListele.ImageList = this.ımageList1;
            this.btnKullanıcıListele.Location = new System.Drawing.Point(348, 36);
            this.btnKullanıcıListele.Name = "btnKullanıcıListele";
            this.btnKullanıcıListele.Size = new System.Drawing.Size(107, 97);
            this.btnKullanıcıListele.TabIndex = 6;
            this.btnKullanıcıListele.Text = "Kullanıcı Listele";
            this.btnKullanıcıListele.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnKullanıcıListele.UseVisualStyleBackColor = false;
            this.btnKullanıcıListele.Click += new System.EventHandler(this.btnKullanıcıListele_Click);
            // 
            // btnMusteriEkle
            // 
            this.btnMusteriEkle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMusteriEkle.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriEkle.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMusteriEkle.ImageKey = "musteriele.png";
            this.btnMusteriEkle.ImageList = this.ımageList1;
            this.btnMusteriEkle.Location = new System.Drawing.Point(461, 36);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(107, 97);
            this.btnMusteriEkle.TabIndex = 7;
            this.btnMusteriEkle.Text = "Müşteri Ekle";
            this.btnMusteriEkle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMusteriEkle.UseVisualStyleBackColor = false;
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);
            // 
            // btnMusteriListele
            // 
            this.btnMusteriListele.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnMusteriListele.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriListele.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMusteriListele.ImageKey = "müşterilistele.png";
            this.btnMusteriListele.ImageList = this.ımageList1;
            this.btnMusteriListele.Location = new System.Drawing.Point(574, 36);
            this.btnMusteriListele.Name = "btnMusteriListele";
            this.btnMusteriListele.Size = new System.Drawing.Size(107, 97);
            this.btnMusteriListele.TabIndex = 8;
            this.btnMusteriListele.Text = "Müşteri Listele";
            this.btnMusteriListele.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnMusteriListele.UseVisualStyleBackColor = false;
            this.btnMusteriListele.Click += new System.EventHandler(this.btnMusteriListele_Click);
            // 
            // btnSatisYap
            // 
            this.btnSatisYap.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnSatisYap.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSatisYap.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSatisYap.ImageKey = "sepet.png";
            this.btnSatisYap.ImageList = this.ımageList1;
            this.btnSatisYap.Location = new System.Drawing.Point(687, 36);
            this.btnSatisYap.Name = "btnSatisYap";
            this.btnSatisYap.Size = new System.Drawing.Size(107, 97);
            this.btnSatisYap.TabIndex = 9;
            this.btnSatisYap.Text = "Satış Yap";
            this.btnSatisYap.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSatisYap.UseVisualStyleBackColor = false;
            this.btnSatisYap.Click += new System.EventHandler(this.btnSatisYap_Click);
            // 
            // btnYapilanSatislar
            // 
            this.btnYapilanSatislar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnYapilanSatislar.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYapilanSatislar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnYapilanSatislar.ImageKey = "yapılansatıslar.png";
            this.btnYapilanSatislar.ImageList = this.ımageList1;
            this.btnYapilanSatislar.Location = new System.Drawing.Point(800, 36);
            this.btnYapilanSatislar.Name = "btnYapilanSatislar";
            this.btnYapilanSatislar.Size = new System.Drawing.Size(107, 97);
            this.btnYapilanSatislar.TabIndex = 10;
            this.btnYapilanSatislar.Text = "Yapılan Satışlar";
            this.btnYapilanSatislar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnYapilanSatislar.UseVisualStyleBackColor = false;
            this.btnYapilanSatislar.Click += new System.EventHandler(this.btnYapilanSatislar_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ürünlerToolStripMenuItem,
            this.kullanıcılarToolStripMenuItem,
            this.müşteriToolStripMenuItem,
            this.satışlarToolStripMenuItem,
            this.hakkındaToolStripMenuItem,
            this.yardımToolStripMenuItem,
            this.çıkışToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1051, 28);
            this.menuStrip1.TabIndex = 11;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ürünlerToolStripMenuItem
            // 
            this.ürünlerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ürünEkleToolStripMenuItem,
            this.ürünListeleToolStripMenuItem});
            this.ürünlerToolStripMenuItem.Name = "ürünlerToolStripMenuItem";
            this.ürünlerToolStripMenuItem.Size = new System.Drawing.Size(71, 24);
            this.ürünlerToolStripMenuItem.Text = "Ürünler";
            this.ürünlerToolStripMenuItem.Click += new System.EventHandler(this.ürünlerToolStripMenuItem_Click);
            // 
            // ürünEkleToolStripMenuItem
            // 
            this.ürünEkleToolStripMenuItem.Name = "ürünEkleToolStripMenuItem";
            this.ürünEkleToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.ürünEkleToolStripMenuItem.Text = "Ürün Ekle";
            this.ürünEkleToolStripMenuItem.Click += new System.EventHandler(this.ürünEkleToolStripMenuItem_Click);
            // 
            // ürünListeleToolStripMenuItem
            // 
            this.ürünListeleToolStripMenuItem.Name = "ürünListeleToolStripMenuItem";
            this.ürünListeleToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.ürünListeleToolStripMenuItem.Text = "Ürün Listele";
            this.ürünListeleToolStripMenuItem.Click += new System.EventHandler(this.ürünListeleToolStripMenuItem_Click);
            // 
            // kullanıcılarToolStripMenuItem
            // 
            this.kullanıcılarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kullanıcıEkleToolStripMenuItem,
            this.kullanıcıListeleToolStripMenuItem});
            this.kullanıcılarToolStripMenuItem.Name = "kullanıcılarToolStripMenuItem";
            this.kullanıcılarToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            this.kullanıcılarToolStripMenuItem.Text = "Kullanıcılar";
            // 
            // kullanıcıEkleToolStripMenuItem
            // 
            this.kullanıcıEkleToolStripMenuItem.Name = "kullanıcıEkleToolStripMenuItem";
            this.kullanıcıEkleToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            this.kullanıcıEkleToolStripMenuItem.Text = "Kullanıcı Ekle";
            this.kullanıcıEkleToolStripMenuItem.Click += new System.EventHandler(this.kullanıcıEkleToolStripMenuItem_Click);
            // 
            // kullanıcıListeleToolStripMenuItem
            // 
            this.kullanıcıListeleToolStripMenuItem.Name = "kullanıcıListeleToolStripMenuItem";
            this.kullanıcıListeleToolStripMenuItem.Size = new System.Drawing.Size(194, 26);
            this.kullanıcıListeleToolStripMenuItem.Text = "Kullanıcı Listele";
            this.kullanıcıListeleToolStripMenuItem.Click += new System.EventHandler(this.kullanıcıListeleToolStripMenuItem_Click);
            // 
            // müşteriToolStripMenuItem
            // 
            this.müşteriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.müşteriEkleToolStripMenuItem,
            this.müşteriListesiToolStripMenuItem});
            this.müşteriToolStripMenuItem.Name = "müşteriToolStripMenuItem";
            this.müşteriToolStripMenuItem.Size = new System.Drawing.Size(72, 24);
            this.müşteriToolStripMenuItem.Text = "Müşteri";
            // 
            // müşteriEkleToolStripMenuItem
            // 
            this.müşteriEkleToolStripMenuItem.Name = "müşteriEkleToolStripMenuItem";
            this.müşteriEkleToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.müşteriEkleToolStripMenuItem.Text = "Müşteri Ekle";
            this.müşteriEkleToolStripMenuItem.Click += new System.EventHandler(this.müşteriEkleToolStripMenuItem_Click);
            // 
            // müşteriListesiToolStripMenuItem
            // 
            this.müşteriListesiToolStripMenuItem.Name = "müşteriListesiToolStripMenuItem";
            this.müşteriListesiToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.müşteriListesiToolStripMenuItem.Text = "Müşteri Listesi";
            this.müşteriListesiToolStripMenuItem.Click += new System.EventHandler(this.müşteriListesiToolStripMenuItem_Click);
            // 
            // satışlarToolStripMenuItem
            // 
            this.satışlarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.satışYapToolStripMenuItem,
            this.yapılanSatışlarToolStripMenuItem});
            this.satışlarToolStripMenuItem.Name = "satışlarToolStripMenuItem";
            this.satışlarToolStripMenuItem.Size = new System.Drawing.Size(71, 24);
            this.satışlarToolStripMenuItem.Text = "Satışlar";
            // 
            // satışYapToolStripMenuItem
            // 
            this.satışYapToolStripMenuItem.Name = "satışYapToolStripMenuItem";
            this.satışYapToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.satışYapToolStripMenuItem.Text = "Satış Yap";
            this.satışYapToolStripMenuItem.Click += new System.EventHandler(this.satışYapToolStripMenuItem_Click);
            // 
            // yapılanSatışlarToolStripMenuItem
            // 
            this.yapılanSatışlarToolStripMenuItem.Name = "yapılanSatışlarToolStripMenuItem";
            this.yapılanSatışlarToolStripMenuItem.Size = new System.Drawing.Size(192, 26);
            this.yapılanSatışlarToolStripMenuItem.Text = "Yapılan Satışlar";
            this.yapılanSatışlarToolStripMenuItem.Click += new System.EventHandler(this.yapılanSatışlarToolStripMenuItem_Click);
            // 
            // hakkındaToolStripMenuItem
            // 
            this.hakkındaToolStripMenuItem.Name = "hakkındaToolStripMenuItem";
            this.hakkındaToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.hakkındaToolStripMenuItem.Text = "Hakkında ";
            // 
            // yardımToolStripMenuItem
            // 
            this.yardımToolStripMenuItem.Name = "yardımToolStripMenuItem";
            this.yardımToolStripMenuItem.Size = new System.Drawing.Size(69, 24);
            this.yardımToolStripMenuItem.Text = "Yardım";
            // 
            // çıkışToolStripMenuItem
            // 
            this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(53, 24);
            this.çıkışToolStripMenuItem.Text = "Çıkış";
            this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);
            // 
            // panelSayfalar
            // 
            this.panelSayfalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSayfalar.Location = new System.Drawing.Point(0, 138);
            this.panelSayfalar.Name = "panelSayfalar";
            this.panelSayfalar.Size = new System.Drawing.Size(1053, 337);
            this.panelSayfalar.TabIndex = 2;
            // 
            // frmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(1053, 475);
            this.Controls.Add(this.panelSayfalar);
            this.Controls.Add(this.panel1);
            this.IsMdiContainer = true;
            this.Name = "frmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bilgisayar Satış Ana Sayfası";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmAnaSayfa_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnBilgisayarEkle;
        private System.Windows.Forms.Button btnBilgisayarListele;
        private System.Windows.Forms.Button btnKullanıcıEkle;
        private System.Windows.Forms.Button btnKullanıcıListele;
        private System.Windows.Forms.Button btnMusteriEkle;
        private System.Windows.Forms.Button btnMusteriListele;
        private System.Windows.Forms.Button btnSatisYap;
        private System.Windows.Forms.Button btnYapilanSatislar;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ürünlerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ürünEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ürünListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kullanıcılarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kullanıcıEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kullanıcıListeleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriListesiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem satışlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem satışYapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yapılanSatışlarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hakkındaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yardımToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
        private System.Windows.Forms.Panel panelSayfalar;
        private System.Windows.Forms.ImageList ımageList1;
    }
}

