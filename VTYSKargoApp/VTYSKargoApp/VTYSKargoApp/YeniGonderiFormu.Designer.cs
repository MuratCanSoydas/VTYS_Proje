namespace VTYSKargoApp
{
    partial class YeniGonderiFormu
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
            this.grpGonderi = new System.Windows.Forms.GroupBox();
            this.lblGonderici = new System.Windows.Forms.Label();
            this.cmbGonderici = new System.Windows.Forms.ComboBox();
            this.lblAlici = new System.Windows.Forms.Label();
            this.cmbAlici = new System.Windows.Forms.ComboBox();
            this.lblTeslimatAdresi = new System.Windows.Forms.Label();
            this.cmbTeslimatAdresi = new System.Windows.Forms.ComboBox();
            this.lblCikisSube = new System.Windows.Forms.Label();
            this.cmbCikisSube = new System.Windows.Forms.ComboBox();
            this.lblVarisSube = new System.Windows.Forms.Label();
            this.cmbVarisSube = new System.Windows.Forms.ComboBox();
            this.lblHizmetTuru = new System.Windows.Forms.Label();
            this.cmbHizmetTuru = new System.Windows.Forms.ComboBox();
            this.lblTakipNo = new System.Windows.Forms.Label();
            this.txtTakipNo = new System.Windows.Forms.TextBox();
            this.lblTeslimTarihi = new System.Windows.Forms.Label();
            this.dtpTeslimTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOdemeSorumlulugu = new System.Windows.Forms.Label();
            this.cmbOdemeSorumlulugu = new System.Windows.Forms.ComboBox();
            this.grpPaket = new System.Windows.Forms.GroupBox();
            this.lblEn = new System.Windows.Forms.Label();
            this.numEn = new System.Windows.Forms.NumericUpDown();
            this.lblBoy = new System.Windows.Forms.Label();
            this.numBoy = new System.Windows.Forms.NumericUpDown();
            this.lblYukseklik = new System.Windows.Forms.Label();
            this.numYukseklik = new System.Windows.Forms.NumericUpDown();
            this.lblAgirlik = new System.Windows.Forms.Label();
            this.numAgirlik = new System.Windows.Forms.NumericUpDown();
            this.lblIcerik = new System.Windows.Forms.Label();
            this.txtIcerik = new System.Windows.Forms.TextBox();
            this.grpKabul = new System.Windows.Forms.GroupBox();
            this.lblKabulPersonel = new System.Windows.Forms.Label();
            this.cmbKabulPersonel = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // grpGonderi
            // 
            this.grpGonderi.Controls.Add(this.lblGonderici);
            this.grpGonderi.Controls.Add(this.cmbGonderici);
            this.grpGonderi.Controls.Add(this.lblAlici);
            this.grpGonderi.Controls.Add(this.cmbAlici);
            this.grpGonderi.Controls.Add(this.lblTeslimatAdresi);
            this.grpGonderi.Controls.Add(this.cmbTeslimatAdresi);
            this.grpGonderi.Controls.Add(this.lblCikisSube);
            this.grpGonderi.Controls.Add(this.cmbCikisSube);
            this.grpGonderi.Controls.Add(this.lblVarisSube);
            this.grpGonderi.Controls.Add(this.cmbVarisSube);
            this.grpGonderi.Controls.Add(this.lblHizmetTuru);
            this.grpGonderi.Controls.Add(this.cmbHizmetTuru);
            this.grpGonderi.Controls.Add(this.lblTakipNo);
            this.grpGonderi.Controls.Add(this.txtTakipNo);
            this.grpGonderi.Controls.Add(this.lblTeslimTarihi);
            this.grpGonderi.Controls.Add(this.dtpTeslimTarihi);
            this.grpGonderi.Controls.Add(this.lblOdemeSorumlulugu);
            this.grpGonderi.Controls.Add(this.cmbOdemeSorumlulugu);
            this.grpGonderi.Location = new System.Drawing.Point(12, 12);
            this.grpGonderi.Name = "grpGonderi";
            this.grpGonderi.Size = new System.Drawing.Size(560, 320);
            this.grpGonderi.TabIndex = 0;
            this.grpGonderi.TabStop = false;
            this.grpGonderi.Text = "Gönderi bilgileri";
            // 
            // lblGonderici
            // 
            this.lblGonderici.AutoSize = true;
            this.lblGonderici.Location = new System.Drawing.Point(14, 31);
            this.lblGonderici.Name = "lblGonderici";
            this.lblGonderici.Size = new System.Drawing.Size(70, 15);
            this.lblGonderici.TabIndex = 0;
            this.lblGonderici.Text = "Gönderici";
            // 
            // cmbGonderici
            // 
            this.cmbGonderici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGonderici.Location = new System.Drawing.Point(160, 27);
            this.cmbGonderici.Name = "cmbGonderici";
            this.cmbGonderici.Size = new System.Drawing.Size(380, 23);
            this.cmbGonderici.TabIndex = 1;
            // 
            // lblAlici
            // 
            this.lblAlici.AutoSize = true;
            this.lblAlici.Location = new System.Drawing.Point(14, 63);
            this.lblAlici.Name = "lblAlici";
            this.lblAlici.Size = new System.Drawing.Size(40, 15);
            this.lblAlici.TabIndex = 2;
            this.lblAlici.Text = "Alıcı";
            // 
            // cmbAlici
            // 
            this.cmbAlici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlici.Location = new System.Drawing.Point(160, 59);
            this.cmbAlici.Name = "cmbAlici";
            this.cmbAlici.Size = new System.Drawing.Size(380, 23);
            this.cmbAlici.TabIndex = 3;
            this.cmbAlici.SelectedIndexChanged += new System.EventHandler(this.cmbAlici_SelectedIndexChanged);
            // 
            // lblTeslimatAdresi
            // 
            this.lblTeslimatAdresi.AutoSize = true;
            this.lblTeslimatAdresi.Location = new System.Drawing.Point(14, 95);
            this.lblTeslimatAdresi.Name = "lblTeslimatAdresi";
            this.lblTeslimatAdresi.Size = new System.Drawing.Size(140, 15);
            this.lblTeslimatAdresi.TabIndex = 4;
            this.lblTeslimatAdresi.Text = "Teslimat adresi (alıcının)";
            // 
            // cmbTeslimatAdresi
            // 
            this.cmbTeslimatAdresi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTeslimatAdresi.Location = new System.Drawing.Point(160, 91);
            this.cmbTeslimatAdresi.Name = "cmbTeslimatAdresi";
            this.cmbTeslimatAdresi.Size = new System.Drawing.Size(380, 23);
            this.cmbTeslimatAdresi.TabIndex = 5;
            // 
            // lblCikisSube
            // 
            this.lblCikisSube.AutoSize = true;
            this.lblCikisSube.Location = new System.Drawing.Point(14, 127);
            this.lblCikisSube.Name = "lblCikisSube";
            this.lblCikisSube.Size = new System.Drawing.Size(80, 15);
            this.lblCikisSube.TabIndex = 6;
            this.lblCikisSube.Text = "Çıkış şubesi";
            // 
            // cmbCikisSube
            // 
            this.cmbCikisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCikisSube.Location = new System.Drawing.Point(160, 123);
            this.cmbCikisSube.Name = "cmbCikisSube";
            this.cmbCikisSube.Size = new System.Drawing.Size(380, 23);
            this.cmbCikisSube.TabIndex = 7;
            // 
            // lblVarisSube
            // 
            this.lblVarisSube.AutoSize = true;
            this.lblVarisSube.Location = new System.Drawing.Point(14, 159);
            this.lblVarisSube.Name = "lblVarisSube";
            this.lblVarisSube.Size = new System.Drawing.Size(80, 15);
            this.lblVarisSube.TabIndex = 8;
            this.lblVarisSube.Text = "Varış şubesi";
            // 
            // cmbVarisSube
            // 
            this.cmbVarisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVarisSube.Location = new System.Drawing.Point(160, 155);
            this.cmbVarisSube.Name = "cmbVarisSube";
            this.cmbVarisSube.Size = new System.Drawing.Size(380, 23);
            this.cmbVarisSube.TabIndex = 9;
            // 
            // lblHizmetTuru
            // 
            this.lblHizmetTuru.AutoSize = true;
            this.lblHizmetTuru.Location = new System.Drawing.Point(14, 191);
            this.lblHizmetTuru.Name = "lblHizmetTuru";
            this.lblHizmetTuru.Size = new System.Drawing.Size(80, 15);
            this.lblHizmetTuru.TabIndex = 10;
            this.lblHizmetTuru.Text = "Hizmet türü";
            // 
            // cmbHizmetTuru
            // 
            this.cmbHizmetTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHizmetTuru.Location = new System.Drawing.Point(160, 187);
            this.cmbHizmetTuru.Name = "cmbHizmetTuru";
            this.cmbHizmetTuru.Size = new System.Drawing.Size(380, 23);
            this.cmbHizmetTuru.TabIndex = 11;
            // 
            // lblTakipNo
            // 
            this.lblTakipNo.AutoSize = true;
            this.lblTakipNo.Location = new System.Drawing.Point(14, 223);
            this.lblTakipNo.Name = "lblTakipNo";
            this.lblTakipNo.Size = new System.Drawing.Size(100, 15);
            this.lblTakipNo.TabIndex = 12;
            this.lblTakipNo.Text = "Takip numarası";
            // 
            // txtTakipNo
            // 
            this.txtTakipNo.Location = new System.Drawing.Point(160, 219);
            this.txtTakipNo.MaxLength = 40;
            this.txtTakipNo.Name = "txtTakipNo";
            this.txtTakipNo.Size = new System.Drawing.Size(380, 23);
            this.txtTakipNo.TabIndex = 13;
            // 
            // lblTeslimTarihi
            // 
            this.lblTeslimTarihi.AutoSize = true;
            this.lblTeslimTarihi.Location = new System.Drawing.Point(14, 255);
            this.lblTeslimTarihi.Name = "lblTeslimTarihi";
            this.lblTeslimTarihi.Size = new System.Drawing.Size(130, 15);
            this.lblTeslimTarihi.TabIndex = 14;
            this.lblTeslimTarihi.Text = "Tahmini teslim tarihi";
            // 
            // dtpTeslimTarihi
            // 
            this.dtpTeslimTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTeslimTarihi.Location = new System.Drawing.Point(160, 251);
            this.dtpTeslimTarihi.Name = "dtpTeslimTarihi";
            this.dtpTeslimTarihi.Size = new System.Drawing.Size(180, 23);
            this.dtpTeslimTarihi.TabIndex = 15;
            // 
            // lblOdemeSorumlulugu
            // 
            this.lblOdemeSorumlulugu.AutoSize = true;
            this.lblOdemeSorumlulugu.Location = new System.Drawing.Point(14, 287);
            this.lblOdemeSorumlulugu.Name = "lblOdemeSorumlulugu";
            this.lblOdemeSorumlulugu.Size = new System.Drawing.Size(130, 15);
            this.lblOdemeSorumlulugu.TabIndex = 16;
            this.lblOdemeSorumlulugu.Text = "Ödeme sorumluluğu";
            // 
            // cmbOdemeSorumlulugu
            // 
            this.cmbOdemeSorumlulugu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeSorumlulugu.Location = new System.Drawing.Point(160, 283);
            this.cmbOdemeSorumlulugu.Name = "cmbOdemeSorumlulugu";
            this.cmbOdemeSorumlulugu.Size = new System.Drawing.Size(180, 23);
            this.cmbOdemeSorumlulugu.TabIndex = 17;
            // 
            // grpPaket
            // 
            this.grpPaket.Controls.Add(this.lblEn);
            this.grpPaket.Controls.Add(this.numEn);
            this.grpPaket.Controls.Add(this.lblBoy);
            this.grpPaket.Controls.Add(this.numBoy);
            this.grpPaket.Controls.Add(this.lblYukseklik);
            this.grpPaket.Controls.Add(this.numYukseklik);
            this.grpPaket.Controls.Add(this.lblAgirlik);
            this.grpPaket.Controls.Add(this.numAgirlik);
            this.grpPaket.Controls.Add(this.lblIcerik);
            this.grpPaket.Controls.Add(this.txtIcerik);
            this.grpPaket.Location = new System.Drawing.Point(12, 340);
            this.grpPaket.Name = "grpPaket";
            this.grpPaket.Size = new System.Drawing.Size(560, 195);
            this.grpPaket.TabIndex = 1;
            this.grpPaket.TabStop = false;
            this.grpPaket.Text = "İlk paket (her gönderide en az bir paket olmalı)";
            // 
            // lblEn
            // 
            this.lblEn.AutoSize = true;
            this.lblEn.Location = new System.Drawing.Point(14, 31);
            this.lblEn.Name = "lblEn";
            this.lblEn.Size = new System.Drawing.Size(55, 15);
            this.lblEn.TabIndex = 0;
            this.lblEn.Text = "En (cm)";
            // 
            // numEn
            // 
            this.numEn.DecimalPlaces = 2;
            this.numEn.Location = new System.Drawing.Point(160, 27);
            this.numEn.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numEn.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numEn.Name = "numEn";
            this.numEn.Size = new System.Drawing.Size(120, 23);
            this.numEn.TabIndex = 1;
            this.numEn.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // lblBoy
            // 
            this.lblBoy.AutoSize = true;
            this.lblBoy.Location = new System.Drawing.Point(14, 63);
            this.lblBoy.Name = "lblBoy";
            this.lblBoy.Size = new System.Drawing.Size(55, 15);
            this.lblBoy.TabIndex = 2;
            this.lblBoy.Text = "Boy (cm)";
            // 
            // numBoy
            // 
            this.numBoy.DecimalPlaces = 2;
            this.numBoy.Location = new System.Drawing.Point(160, 59);
            this.numBoy.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numBoy.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numBoy.Name = "numBoy";
            this.numBoy.Size = new System.Drawing.Size(120, 23);
            this.numBoy.TabIndex = 3;
            this.numBoy.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // lblYukseklik
            // 
            this.lblYukseklik.AutoSize = true;
            this.lblYukseklik.Location = new System.Drawing.Point(14, 95);
            this.lblYukseklik.Name = "lblYukseklik";
            this.lblYukseklik.Size = new System.Drawing.Size(90, 15);
            this.lblYukseklik.TabIndex = 4;
            this.lblYukseklik.Text = "Yükseklik (cm)";
            // 
            // numYukseklik
            // 
            this.numYukseklik.DecimalPlaces = 2;
            this.numYukseklik.Location = new System.Drawing.Point(160, 91);
            this.numYukseklik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numYukseklik.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numYukseklik.Name = "numYukseklik";
            this.numYukseklik.Size = new System.Drawing.Size(120, 23);
            this.numYukseklik.TabIndex = 5;
            this.numYukseklik.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblAgirlik
            // 
            this.lblAgirlik.AutoSize = true;
            this.lblAgirlik.Location = new System.Drawing.Point(14, 127);
            this.lblAgirlik.Name = "lblAgirlik";
            this.lblAgirlik.Size = new System.Drawing.Size(120, 15);
            this.lblAgirlik.TabIndex = 6;
            this.lblAgirlik.Text = "Gerçek ağırlık (kg)";
            // 
            // numAgirlik
            // 
            this.numAgirlik.DecimalPlaces = 3;
            this.numAgirlik.Location = new System.Drawing.Point(160, 123);
            this.numAgirlik.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numAgirlik.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numAgirlik.Name = "numAgirlik";
            this.numAgirlik.Size = new System.Drawing.Size(120, 23);
            this.numAgirlik.TabIndex = 7;
            this.numAgirlik.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblIcerik
            // 
            this.lblIcerik.AutoSize = true;
            this.lblIcerik.Location = new System.Drawing.Point(14, 159);
            this.lblIcerik.Name = "lblIcerik";
            this.lblIcerik.Size = new System.Drawing.Size(110, 15);
            this.lblIcerik.TabIndex = 8;
            this.lblIcerik.Text = "İçerik açıklaması";
            // 
            // txtIcerik
            // 
            this.txtIcerik.Location = new System.Drawing.Point(160, 155);
            this.txtIcerik.Name = "txtIcerik";
            this.txtIcerik.Size = new System.Drawing.Size(380, 23);
            this.txtIcerik.TabIndex = 9;
            // 
            // grpKabul
            // 
            this.grpKabul.Controls.Add(this.lblKabulPersonel);
            this.grpKabul.Controls.Add(this.cmbKabulPersonel);
            this.grpKabul.Location = new System.Drawing.Point(12, 543);
            this.grpKabul.Name = "grpKabul";
            this.grpKabul.Size = new System.Drawing.Size(560, 80);
            this.grpKabul.TabIndex = 2;
            this.grpKabul.TabStop = false;
            this.grpKabul.Text = "İlk hareket: Kabul Edildi";
            // 
            // lblKabulPersonel
            // 
            this.lblKabulPersonel.AutoSize = true;
            this.lblKabulPersonel.Location = new System.Drawing.Point(14, 36);
            this.lblKabulPersonel.Name = "lblKabulPersonel";
            this.lblKabulPersonel.Size = new System.Drawing.Size(130, 15);
            this.lblKabulPersonel.TabIndex = 0;
            this.lblKabulPersonel.Text = "İşlemi yapan personel";
            // 
            // cmbKabulPersonel
            // 
            this.cmbKabulPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKabulPersonel.Location = new System.Drawing.Point(160, 32);
            this.cmbKabulPersonel.Name = "cmbKabulPersonel";
            this.cmbKabulPersonel.Size = new System.Drawing.Size(380, 23);
            this.cmbKabulPersonel.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(332, 634);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(115, 30);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Location = new System.Drawing.Point(457, 634);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(115, 30);
            this.btnIptal.TabIndex = 4;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // YeniGonderiFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(584, 678);
            this.Controls.Add(this.grpGonderi);
            this.Controls.Add(this.grpPaket);
            this.Controls.Add(this.grpKabul);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "YeniGonderiFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Gönderi";
            this.Load += new System.EventHandler(this.YeniGonderiFormu_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpGonderi;
        private System.Windows.Forms.Label lblGonderici;
        private System.Windows.Forms.ComboBox cmbGonderici;
        private System.Windows.Forms.Label lblAlici;
        private System.Windows.Forms.ComboBox cmbAlici;
        private System.Windows.Forms.Label lblTeslimatAdresi;
        private System.Windows.Forms.ComboBox cmbTeslimatAdresi;
        private System.Windows.Forms.Label lblCikisSube;
        private System.Windows.Forms.ComboBox cmbCikisSube;
        private System.Windows.Forms.Label lblVarisSube;
        private System.Windows.Forms.ComboBox cmbVarisSube;
        private System.Windows.Forms.Label lblHizmetTuru;
        private System.Windows.Forms.ComboBox cmbHizmetTuru;
        private System.Windows.Forms.Label lblTakipNo;
        private System.Windows.Forms.TextBox txtTakipNo;
        private System.Windows.Forms.Label lblTeslimTarihi;
        private System.Windows.Forms.DateTimePicker dtpTeslimTarihi;
        private System.Windows.Forms.Label lblOdemeSorumlulugu;
        private System.Windows.Forms.ComboBox cmbOdemeSorumlulugu;
        private System.Windows.Forms.GroupBox grpPaket;
        private System.Windows.Forms.Label lblEn;
        private System.Windows.Forms.NumericUpDown numEn;
        private System.Windows.Forms.Label lblBoy;
        private System.Windows.Forms.NumericUpDown numBoy;
        private System.Windows.Forms.Label lblYukseklik;
        private System.Windows.Forms.NumericUpDown numYukseklik;
        private System.Windows.Forms.Label lblAgirlik;
        private System.Windows.Forms.NumericUpDown numAgirlik;
        private System.Windows.Forms.Label lblIcerik;
        private System.Windows.Forms.TextBox txtIcerik;
        private System.Windows.Forms.GroupBox grpKabul;
        private System.Windows.Forms.Label lblKabulPersonel;
        private System.Windows.Forms.ComboBox cmbKabulPersonel;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
