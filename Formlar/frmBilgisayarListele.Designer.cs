namespace Bilgisayar_Satis_Otomasyonu.Formlar
{
    partial class frmBilgisayarListele
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.BilgisarlistDgv = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.lblYeniModel = new System.Windows.Forms.Label();
            this.lblYeniMarka = new System.Windows.Forms.Label();
            this.btnMarkaModelGuncelle = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtrRenk = new System.Windows.Forms.TextBox();
            this.txtEkranKarti = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtHafiza = new System.Windows.Forms.TextBox();
            this.txtİsletimSistemi = new System.Windows.Forms.TextBox();
            this.txtİslemci = new System.Windows.Forms.TextBox();
            this.txtKDV = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dateGelis = new System.Windows.Forms.DateTimePicker();
            this.dateUretim = new System.Windows.Forms.DateTimePicker();
            this.txtSatisFiyati = new System.Windows.Forms.TextBox();
            this.txtAlısFiyati = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSeriNo = new System.Windows.Forms.TextBox();
            this.comboModel = new System.Windows.Forms.ComboBox();
            this.comboMarka = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnResimSec = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.btnSıl = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.lblToplamBilSayisi = new System.Windows.Forms.Label();
            this.txtSeriNoImei = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.lblToplamMaliyet = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.BilgisarlistDgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // BilgisarlistDgv
            // 
            this.BilgisarlistDgv.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.BilgisarlistDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.BilgisarlistDgv.Dock = System.Windows.Forms.DockStyle.Top;
            this.BilgisarlistDgv.Location = new System.Drawing.Point(0, 0);
            this.BilgisarlistDgv.Name = "BilgisarlistDgv";
            this.BilgisarlistDgv.RowHeadersWidth = 51;
            this.BilgisarlistDgv.RowTemplate.Height = 24;
            this.BilgisarlistDgv.Size = new System.Drawing.Size(1101, 259);
            this.BilgisarlistDgv.TabIndex = 0;
            this.BilgisarlistDgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.BilgisarlistDgv_CellClick);
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtID.Location = new System.Drawing.Point(122, 292);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(150, 22);
            this.txtID.TabIndex = 78;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(13, 298);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(32, 16);
            this.label14.TabIndex = 77;
            this.label14.Text = "IDE:";
            // 
            // lblYeniModel
            // 
            this.lblYeniModel.AutoSize = true;
            this.lblYeniModel.Location = new System.Drawing.Point(283, 356);
            this.lblYeniModel.Name = "lblYeniModel";
            this.lblYeniModel.Size = new System.Drawing.Size(78, 16);
            this.lblYeniModel.TabIndex = 76;
            this.lblYeniModel.Text = "Yeni Model:";
            // 
            // lblYeniMarka
            // 
            this.lblYeniMarka.AutoSize = true;
            this.lblYeniMarka.Location = new System.Drawing.Point(283, 331);
            this.lblYeniMarka.Name = "lblYeniMarka";
            this.lblYeniMarka.Size = new System.Drawing.Size(78, 16);
            this.lblYeniMarka.TabIndex = 75;
            this.lblYeniMarka.Text = "Yeni Marka:";
            // 
            // btnMarkaModelGuncelle
            // 
            this.btnMarkaModelGuncelle.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnMarkaModelGuncelle.Location = new System.Drawing.Point(389, 325);
            this.btnMarkaModelGuncelle.Name = "btnMarkaModelGuncelle";
            this.btnMarkaModelGuncelle.Size = new System.Drawing.Size(141, 55);
            this.btnMarkaModelGuncelle.TabIndex = 74;
            this.btnMarkaModelGuncelle.Text = "MARKA_MODEL GÜNCELLE";
            this.btnMarkaModelGuncelle.UseVisualStyleBackColor = false;
            this.btnMarkaModelGuncelle.Click += new System.EventHandler(this.btnMarkaModelGuncelle_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(280, 529);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(42, 16);
            this.label13.TabIndex = 72;
            this.label13.Text = "Renk:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(280, 500);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 16);
            this.label12.TabIndex = 73;
            this.label12.Text = "Ekran Kartı:";
            // 
            // txtrRenk
            // 
            this.txtrRenk.Location = new System.Drawing.Point(389, 530);
            this.txtrRenk.Name = "txtrRenk";
            this.txtrRenk.Size = new System.Drawing.Size(150, 22);
            this.txtrRenk.TabIndex = 70;
            // 
            // txtEkranKarti
            // 
            this.txtEkranKarti.Location = new System.Drawing.Point(389, 502);
            this.txtEkranKarti.Name = "txtEkranKarti";
            this.txtEkranKarti.Size = new System.Drawing.Size(150, 22);
            this.txtEkranKarti.TabIndex = 71;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(280, 385);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(37, 16);
            this.label15.TabIndex = 66;
            this.label15.Text = "KDV:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(280, 443);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 16);
            this.label10.TabIndex = 67;
            this.label10.Text = "İşletim Sistemi:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(280, 414);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 16);
            this.label9.TabIndex = 68;
            this.label9.Text = "İşlemci:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(280, 472);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 16);
            this.label11.TabIndex = 69;
            this.label11.Text = "Hafıza:";
            // 
            // txtHafiza
            // 
            this.txtHafiza.Location = new System.Drawing.Point(389, 474);
            this.txtHafiza.Name = "txtHafiza";
            this.txtHafiza.Size = new System.Drawing.Size(150, 22);
            this.txtHafiza.TabIndex = 62;
            // 
            // txtİsletimSistemi
            // 
            this.txtİsletimSistemi.Location = new System.Drawing.Point(389, 445);
            this.txtİsletimSistemi.Name = "txtİsletimSistemi";
            this.txtİsletimSistemi.Size = new System.Drawing.Size(150, 22);
            this.txtİsletimSistemi.TabIndex = 63;
            // 
            // txtİslemci
            // 
            this.txtİslemci.Location = new System.Drawing.Point(389, 416);
            this.txtİslemci.Name = "txtİslemci";
            this.txtİslemci.Size = new System.Drawing.Size(150, 22);
            this.txtİslemci.TabIndex = 64;
            // 
            // txtKDV
            // 
            this.txtKDV.Location = new System.Drawing.Point(389, 387);
            this.txtKDV.Name = "txtKDV";
            this.txtKDV.Size = new System.Drawing.Size(150, 22);
            this.txtKDV.TabIndex = 65;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 420);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 16);
            this.label5.TabIndex = 58;
            this.label5.Text = "Üretim Tarihi:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 508);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 16);
            this.label8.TabIndex = 59;
            this.label8.Text = "Satış Fiyatı:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 478);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 16);
            this.label7.TabIndex = 60;
            this.label7.Text = "Alış Fiyatı:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 451);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 16);
            this.label6.TabIndex = 61;
            this.label6.Text = "Alış Tarihi";
            // 
            // dateGelis
            // 
            this.dateGelis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateGelis.Location = new System.Drawing.Point(122, 445);
            this.dateGelis.Name = "dateGelis";
            this.dateGelis.Size = new System.Drawing.Size(150, 22);
            this.dateGelis.TabIndex = 56;
            // 
            // dateUretim
            // 
            this.dateUretim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateUretim.Location = new System.Drawing.Point(122, 414);
            this.dateUretim.Name = "dateUretim";
            this.dateUretim.Size = new System.Drawing.Size(150, 22);
            this.dateUretim.TabIndex = 57;
            // 
            // txtSatisFiyati
            // 
            this.txtSatisFiyati.Location = new System.Drawing.Point(122, 500);
            this.txtSatisFiyati.Name = "txtSatisFiyati";
            this.txtSatisFiyati.Size = new System.Drawing.Size(150, 22);
            this.txtSatisFiyati.TabIndex = 54;
            // 
            // txtAlısFiyati
            // 
            this.txtAlısFiyati.Location = new System.Drawing.Point(122, 472);
            this.txtAlısFiyati.Name = "txtAlısFiyati";
            this.txtAlısFiyati.Size = new System.Drawing.Size(150, 22);
            this.txtAlısFiyati.TabIndex = 55;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 383);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 16);
            this.label3.TabIndex = 51;
            this.label3.Text = "Seri No:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 354);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 52;
            this.label2.Text = "Model:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 325);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 16);
            this.label1.TabIndex = 53;
            this.label1.Text = "Marka:";
            // 
            // txtSeriNo
            // 
            this.txtSeriNo.Location = new System.Drawing.Point(122, 385);
            this.txtSeriNo.Name = "txtSeriNo";
            this.txtSeriNo.Size = new System.Drawing.Size(150, 22);
            this.txtSeriNo.TabIndex = 49;
            // 
            // comboModel
            // 
            this.comboModel.DisplayMember = "Model";
            this.comboModel.FormattingEnabled = true;
            this.comboModel.Location = new System.Drawing.Point(122, 354);
            this.comboModel.Name = "comboModel";
            this.comboModel.Size = new System.Drawing.Size(150, 24);
            this.comboModel.TabIndex = 46;
            // 
            // comboMarka
            // 
            this.comboMarka.DisplayMember = "Marka";
            this.comboMarka.FormattingEnabled = true;
            this.comboMarka.Location = new System.Drawing.Point(122, 323);
            this.comboMarka.Name = "comboMarka";
            this.comboMarka.Size = new System.Drawing.Size(150, 24);
            this.comboMarka.TabIndex = 47;
            this.comboMarka.SelectedIndexChanged += new System.EventHandler(this.comboMarka_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(552, 326);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(129, 117);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 83;
            this.pictureBox1.TabStop = false;
            // 
            // btnResimSec
            // 
            this.btnResimSec.Location = new System.Drawing.Point(552, 454);
            this.btnResimSec.Name = "btnResimSec";
            this.btnResimSec.Size = new System.Drawing.Size(129, 44);
            this.btnResimSec.TabIndex = 82;
            this.btnResimSec.Text = "Resim Seç";
            this.btnResimSec.UseVisualStyleBackColor = true;
            this.btnResimSec.Click += new System.EventHandler(this.btnResimSec_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.BackColor = System.Drawing.Color.IndianRed;
            this.btnIptal.Location = new System.Drawing.Point(704, 442);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(141, 43);
            this.btnIptal.TabIndex = 79;
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // btnSıl
            // 
            this.btnSıl.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnSıl.Location = new System.Drawing.Point(704, 384);
            this.btnSıl.Name = "btnSıl";
            this.btnSıl.Size = new System.Drawing.Size(141, 43);
            this.btnSıl.TabIndex = 80;
            this.btnSıl.Text = "SİL";
            this.btnSıl.UseVisualStyleBackColor = false;
            this.btnSıl.Click += new System.EventHandler(this.btnSıl_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.DarkKhaki;
            this.btnGuncelle.Location = new System.Drawing.Point(704, 325);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(141, 49);
            this.btnGuncelle.TabIndex = 81;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // lblToplamBilSayisi
            // 
            this.lblToplamBilSayisi.AutoSize = true;
            this.lblToplamBilSayisi.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamBilSayisi.Location = new System.Drawing.Point(768, 553);
            this.lblToplamBilSayisi.Name = "lblToplamBilSayisi";
            this.lblToplamBilSayisi.Size = new System.Drawing.Size(321, 24);
            this.lblToplamBilSayisi.TabIndex = 84;
            this.lblToplamBilSayisi.Text = "Toplam Bilgisayar Sayısı:                    ";
            // 
            // txtSeriNoImei
            // 
            this.txtSeriNoImei.Location = new System.Drawing.Point(899, 269);
            this.txtSeriNoImei.Name = "txtSeriNoImei";
            this.txtSeriNoImei.Size = new System.Drawing.Size(190, 22);
            this.txtSeriNoImei.TabIndex = 86;
            this.txtSeriNoImei.Text = "SeriNo ";
            this.txtSeriNoImei.Click += new System.EventHandler(this.txtSeriNoImei_Click);
            this.txtSeriNoImei.TextChanged += new System.EventHandler(this.txtSeriNoImei_TextChanged);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(799, 275);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(94, 16);
            this.label17.TabIndex = 85;
            this.label17.Text = "Bilgisayar Ara:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 532);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 87;
            this.label4.Text = "Miktar:";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(122, 532);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(150, 22);
            this.txtMiktar.TabIndex = 88;
            // 
            // lblToplamMaliyet
            // 
            this.lblToplamMaliyet.AutoSize = true;
            this.lblToplamMaliyet.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamMaliyet.Location = new System.Drawing.Point(768, 508);
            this.lblToplamMaliyet.Name = "lblToplamMaliyet";
            this.lblToplamMaliyet.Size = new System.Drawing.Size(70, 23);
            this.lblToplamMaliyet.TabIndex = 89;
            this.lblToplamMaliyet.Text = "label16";
            this.lblToplamMaliyet.Click += new System.EventHandler(this.lblToplamMaliyet_Click);
            // 
            // frmBilgisayarListele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.RosyBrown;
            this.ClientSize = new System.Drawing.Size(1101, 586);
            this.Controls.Add(this.lblToplamMaliyet);
            this.Controls.Add(this.txtMiktar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSeriNoImei);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.lblToplamBilSayisi);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnResimSec);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnSıl);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.lblYeniModel);
            this.Controls.Add(this.lblYeniMarka);
            this.Controls.Add(this.btnMarkaModelGuncelle);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtrRenk);
            this.Controls.Add(this.txtEkranKarti);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtHafiza);
            this.Controls.Add(this.txtİsletimSistemi);
            this.Controls.Add(this.txtİslemci);
            this.Controls.Add(this.txtKDV);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dateGelis);
            this.Controls.Add(this.dateUretim);
            this.Controls.Add(this.txtSatisFiyati);
            this.Controls.Add(this.txtAlısFiyati);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSeriNo);
            this.Controls.Add(this.comboModel);
            this.Controls.Add(this.comboMarka);
            this.Controls.Add(this.BilgisarlistDgv);
            this.Name = "frmBilgisayarListele";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmBilgisayarListele";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmBilgisayarListele_Load);
            ((System.ComponentModel.ISupportInitialize)(this.BilgisarlistDgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView BilgisarlistDgv;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lblYeniModel;
        private System.Windows.Forms.Label lblYeniMarka;
        private System.Windows.Forms.Button btnMarkaModelGuncelle;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtrRenk;
        private System.Windows.Forms.TextBox txtEkranKarti;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtHafiza;
        private System.Windows.Forms.TextBox txtİsletimSistemi;
        private System.Windows.Forms.TextBox txtİslemci;
        private System.Windows.Forms.TextBox txtKDV;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateGelis;
        private System.Windows.Forms.DateTimePicker dateUretim;
        private System.Windows.Forms.TextBox txtSatisFiyati;
        private System.Windows.Forms.TextBox txtAlısFiyati;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSeriNo;
        private System.Windows.Forms.ComboBox comboModel;
        private System.Windows.Forms.ComboBox comboMarka;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnResimSec;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Button btnSıl;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Label lblToplamBilSayisi;
        private System.Windows.Forms.TextBox txtSeriNoImei;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Label lblToplamMaliyet;
    }
}