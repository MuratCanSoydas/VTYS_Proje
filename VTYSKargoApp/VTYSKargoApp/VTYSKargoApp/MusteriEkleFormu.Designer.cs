namespace VTYSKargoApp
{
    partial class MusteriEkleFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpKisi = new System.Windows.Forms.GroupBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.rdoBireysel = new System.Windows.Forms.RadioButton();
            this.rdoKurumsal = new System.Windows.Forms.RadioButton();
            this.grpAltTur = new System.Windows.Forms.GroupBox();
            this.lblTcKimlik = new System.Windows.Forms.Label();
            this.txtTcKimlik = new System.Windows.Forms.TextBox();
            this.lblVergiNo = new System.Windows.Forms.Label();
            this.txtVergiNo = new System.Windows.Forms.TextBox();
            this.lblSirketAdi = new System.Windows.Forms.Label();
            this.txtSirketAdi = new System.Windows.Forms.TextBox();
            this.grpAdres = new System.Windows.Forms.GroupBox();
            this.lblAdresBasligi = new System.Windows.Forms.Label();
            this.txtAdresBasligi = new System.Windows.Forms.TextBox();
            this.lblIl = new System.Windows.Forms.Label();
            this.txtIl = new System.Windows.Forms.TextBox();
            this.lblIlce = new System.Windows.Forms.Label();
            this.txtIlce = new System.Windows.Forms.TextBox();
            this.lblAcikAdres = new System.Windows.Forms.Label();
            this.txtAcikAdres = new System.Windows.Forms.TextBox();
            this.lblPostaKodu = new System.Windows.Forms.Label();
            this.txtPostaKodu = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // grpKisi
            // 
            this.grpKisi.Controls.Add(this.lblAd);
            this.grpKisi.Controls.Add(this.txtAd);
            this.grpKisi.Controls.Add(this.lblSoyad);
            this.grpKisi.Controls.Add(this.txtSoyad);
            this.grpKisi.Controls.Add(this.lblTelefon);
            this.grpKisi.Controls.Add(this.txtTelefon);
            this.grpKisi.Controls.Add(this.lblEposta);
            this.grpKisi.Controls.Add(this.txtEposta);
            this.grpKisi.Controls.Add(this.rdoBireysel);
            this.grpKisi.Controls.Add(this.rdoKurumsal);
            this.grpKisi.Location = new System.Drawing.Point(12, 12);
            this.grpKisi.Name = "grpKisi";
            this.grpKisi.Size = new System.Drawing.Size(490, 195);
            this.grpKisi.TabIndex = 0;
            this.grpKisi.TabStop = false;
            this.grpKisi.Text = "Kişi bilgileri";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(14, 31);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(30, 15);
            this.lblAd.TabIndex = 0;
            this.lblAd.Text = "Ad";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(130, 27);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(330, 23);
            this.txtAd.TabIndex = 1;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.Location = new System.Drawing.Point(14, 63);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(45, 15);
            this.lblSoyad.TabIndex = 2;
            this.lblSoyad.Text = "Soyad";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(130, 59);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(330, 23);
            this.txtSoyad.TabIndex = 3;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(14, 95);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(55, 15);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(130, 91);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(330, 23);
            this.txtTelefon.TabIndex = 5;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(14, 127);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(55, 15);
            this.lblEposta.TabIndex = 6;
            this.lblEposta.Text = "E-posta";
            // 
            // txtEposta
            // 
            this.txtEposta.Location = new System.Drawing.Point(130, 123);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(330, 23);
            this.txtEposta.TabIndex = 7;
            // 
            // rdoBireysel
            // 
            this.rdoBireysel.AutoSize = true;
            this.rdoBireysel.Location = new System.Drawing.Point(130, 158);
            this.rdoBireysel.Name = "rdoBireysel";
            this.rdoBireysel.Size = new System.Drawing.Size(120, 19);
            this.rdoBireysel.TabIndex = 8;
            this.rdoBireysel.TabStop = true;
            this.rdoBireysel.Text = "Bireysel müşteri";
            this.rdoBireysel.UseVisualStyleBackColor = true;
            this.rdoBireysel.CheckedChanged += new System.EventHandler(this.TurDegisti);
            // 
            // rdoKurumsal
            // 
            this.rdoKurumsal.AutoSize = true;
            this.rdoKurumsal.Location = new System.Drawing.Point(270, 158);
            this.rdoKurumsal.Name = "rdoKurumsal";
            this.rdoKurumsal.Size = new System.Drawing.Size(130, 19);
            this.rdoKurumsal.TabIndex = 9;
            this.rdoKurumsal.Text = "Kurumsal müşteri";
            this.rdoKurumsal.UseVisualStyleBackColor = true;
            this.rdoKurumsal.CheckedChanged += new System.EventHandler(this.TurDegisti);
            // 
            // grpAltTur
            // 
            this.grpAltTur.Controls.Add(this.lblTcKimlik);
            this.grpAltTur.Controls.Add(this.txtTcKimlik);
            this.grpAltTur.Controls.Add(this.lblVergiNo);
            this.grpAltTur.Controls.Add(this.txtVergiNo);
            this.grpAltTur.Controls.Add(this.lblSirketAdi);
            this.grpAltTur.Controls.Add(this.txtSirketAdi);
            this.grpAltTur.Location = new System.Drawing.Point(12, 213);
            this.grpAltTur.Name = "grpAltTur";
            this.grpAltTur.Size = new System.Drawing.Size(490, 135);
            this.grpAltTur.TabIndex = 1;
            this.grpAltTur.TabStop = false;
            this.grpAltTur.Text = "Alt tür bilgileri";
            // 
            // lblTcKimlik
            // 
            this.lblTcKimlik.AutoSize = true;
            this.lblTcKimlik.Location = new System.Drawing.Point(14, 31);
            this.lblTcKimlik.Name = "lblTcKimlik";
            this.lblTcKimlik.Size = new System.Drawing.Size(90, 15);
            this.lblTcKimlik.TabIndex = 0;
            this.lblTcKimlik.Text = "T.C. kimlik no";
            // 
            // txtTcKimlik
            // 
            this.txtTcKimlik.Location = new System.Drawing.Point(130, 27);
            this.txtTcKimlik.MaxLength = 11;
            this.txtTcKimlik.Name = "txtTcKimlik";
            this.txtTcKimlik.Size = new System.Drawing.Size(330, 23);
            this.txtTcKimlik.TabIndex = 1;
            // 
            // lblVergiNo
            // 
            this.lblVergiNo.AutoSize = true;
            this.lblVergiNo.Location = new System.Drawing.Point(14, 63);
            this.lblVergiNo.Name = "lblVergiNo";
            this.lblVergiNo.Size = new System.Drawing.Size(60, 15);
            this.lblVergiNo.TabIndex = 2;
            this.lblVergiNo.Text = "Vergi no";
            // 
            // txtVergiNo
            // 
            this.txtVergiNo.Location = new System.Drawing.Point(130, 59);
            this.txtVergiNo.MaxLength = 20;
            this.txtVergiNo.Name = "txtVergiNo";
            this.txtVergiNo.Size = new System.Drawing.Size(330, 23);
            this.txtVergiNo.TabIndex = 3;
            // 
            // lblSirketAdi
            // 
            this.lblSirketAdi.AutoSize = true;
            this.lblSirketAdi.Location = new System.Drawing.Point(14, 95);
            this.lblSirketAdi.Name = "lblSirketAdi";
            this.lblSirketAdi.Size = new System.Drawing.Size(65, 15);
            this.lblSirketAdi.TabIndex = 4;
            this.lblSirketAdi.Text = "Şirket adı";
            // 
            // txtSirketAdi
            // 
            this.txtSirketAdi.Location = new System.Drawing.Point(130, 91);
            this.txtSirketAdi.Name = "txtSirketAdi";
            this.txtSirketAdi.Size = new System.Drawing.Size(330, 23);
            this.txtSirketAdi.TabIndex = 5;
            // 
            // grpAdres
            // 
            this.grpAdres.Controls.Add(this.lblAdresBasligi);
            this.grpAdres.Controls.Add(this.txtAdresBasligi);
            this.grpAdres.Controls.Add(this.lblIl);
            this.grpAdres.Controls.Add(this.txtIl);
            this.grpAdres.Controls.Add(this.lblIlce);
            this.grpAdres.Controls.Add(this.txtIlce);
            this.grpAdres.Controls.Add(this.lblAcikAdres);
            this.grpAdres.Controls.Add(this.txtAcikAdres);
            this.grpAdres.Controls.Add(this.lblPostaKodu);
            this.grpAdres.Controls.Add(this.txtPostaKodu);
            this.grpAdres.Location = new System.Drawing.Point(12, 354);
            this.grpAdres.Name = "grpAdres";
            this.grpAdres.Size = new System.Drawing.Size(490, 200);
            this.grpAdres.TabIndex = 2;
            this.grpAdres.TabStop = false;
            this.grpAdres.Text = "Adres bilgileri (en az bir adres zorunlu)";
            // 
            // lblAdresBasligi
            // 
            this.lblAdresBasligi.AutoSize = true;
            this.lblAdresBasligi.Location = new System.Drawing.Point(14, 31);
            this.lblAdresBasligi.Name = "lblAdresBasligi";
            this.lblAdresBasligi.Size = new System.Drawing.Size(85, 15);
            this.lblAdresBasligi.TabIndex = 0;
            this.lblAdresBasligi.Text = "Adres başlığı";
            // 
            // txtAdresBasligi
            // 
            this.txtAdresBasligi.Location = new System.Drawing.Point(130, 27);
            this.txtAdresBasligi.Name = "txtAdresBasligi";
            this.txtAdresBasligi.Size = new System.Drawing.Size(330, 23);
            this.txtAdresBasligi.TabIndex = 1;
            this.txtAdresBasligi.Text = "Ev";
            // 
            // lblIl
            // 
            this.lblIl.AutoSize = true;
            this.lblIl.Location = new System.Drawing.Point(14, 63);
            this.lblIl.Name = "lblIl";
            this.lblIl.Size = new System.Drawing.Size(20, 15);
            this.lblIl.TabIndex = 2;
            this.lblIl.Text = "İl";
            // 
            // txtIl
            // 
            this.txtIl.Location = new System.Drawing.Point(130, 59);
            this.txtIl.Name = "txtIl";
            this.txtIl.Size = new System.Drawing.Size(330, 23);
            this.txtIl.TabIndex = 3;
            // 
            // lblIlce
            // 
            this.lblIlce.AutoSize = true;
            this.lblIlce.Location = new System.Drawing.Point(14, 95);
            this.lblIlce.Name = "lblIlce";
            this.lblIlce.Size = new System.Drawing.Size(30, 15);
            this.lblIlce.TabIndex = 4;
            this.lblIlce.Text = "İlçe";
            // 
            // txtIlce
            // 
            this.txtIlce.Location = new System.Drawing.Point(130, 91);
            this.txtIlce.Name = "txtIlce";
            this.txtIlce.Size = new System.Drawing.Size(330, 23);
            this.txtIlce.TabIndex = 5;
            // 
            // lblAcikAdres
            // 
            this.lblAcikAdres.AutoSize = true;
            this.lblAcikAdres.Location = new System.Drawing.Point(14, 127);
            this.lblAcikAdres.Name = "lblAcikAdres";
            this.lblAcikAdres.Size = new System.Drawing.Size(70, 15);
            this.lblAcikAdres.TabIndex = 6;
            this.lblAcikAdres.Text = "Açık adres";
            // 
            // txtAcikAdres
            // 
            this.txtAcikAdres.Location = new System.Drawing.Point(130, 123);
            this.txtAcikAdres.Name = "txtAcikAdres";
            this.txtAcikAdres.Size = new System.Drawing.Size(330, 23);
            this.txtAcikAdres.TabIndex = 7;
            // 
            // lblPostaKodu
            // 
            this.lblPostaKodu.AutoSize = true;
            this.lblPostaKodu.Location = new System.Drawing.Point(14, 159);
            this.lblPostaKodu.Name = "lblPostaKodu";
            this.lblPostaKodu.Size = new System.Drawing.Size(75, 15);
            this.lblPostaKodu.TabIndex = 8;
            this.lblPostaKodu.Text = "Posta kodu";
            // 
            // txtPostaKodu
            // 
            this.txtPostaKodu.Location = new System.Drawing.Point(130, 155);
            this.txtPostaKodu.MaxLength = 12;
            this.txtPostaKodu.Name = "txtPostaKodu";
            this.txtPostaKodu.Size = new System.Drawing.Size(330, 23);
            this.txtPostaKodu.TabIndex = 9;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(262, 566);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(115, 30);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Location = new System.Drawing.Point(387, 566);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(115, 30);
            this.btnIptal.TabIndex = 4;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // MusteriEkleFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(514, 610);
            this.Controls.Add(this.grpKisi);
            this.Controls.Add(this.grpAltTur);
            this.Controls.Add(this.grpAdres);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MusteriEkleFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Müşteri";
            this.Load += new System.EventHandler(this.MusteriEkleFormu_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpKisi;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.RadioButton rdoBireysel;
        private System.Windows.Forms.RadioButton rdoKurumsal;
        private System.Windows.Forms.GroupBox grpAltTur;
        private System.Windows.Forms.Label lblTcKimlik;
        private System.Windows.Forms.TextBox txtTcKimlik;
        private System.Windows.Forms.Label lblVergiNo;
        private System.Windows.Forms.TextBox txtVergiNo;
        private System.Windows.Forms.Label lblSirketAdi;
        private System.Windows.Forms.TextBox txtSirketAdi;
        private System.Windows.Forms.GroupBox grpAdres;
        private System.Windows.Forms.Label lblAdresBasligi;
        private System.Windows.Forms.TextBox txtAdresBasligi;
        private System.Windows.Forms.Label lblIl;
        private System.Windows.Forms.TextBox txtIl;
        private System.Windows.Forms.Label lblIlce;
        private System.Windows.Forms.TextBox txtIlce;
        private System.Windows.Forms.Label lblAcikAdres;
        private System.Windows.Forms.TextBox txtAcikAdres;
        private System.Windows.Forms.Label lblPostaKodu;
        private System.Windows.Forms.TextBox txtPostaKodu;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
