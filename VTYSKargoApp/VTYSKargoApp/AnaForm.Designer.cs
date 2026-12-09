namespace VTYSKargoApp
{
    partial class AnaForm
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
            this.tabKontrol = new System.Windows.Forms.TabControl();
            this.tabGonderi = new System.Windows.Forms.TabPage();
            this.dgvGonderiler = new System.Windows.Forms.DataGridView();
            this.lblPaketler = new System.Windows.Forms.Label();
            this.dgvPaketler = new System.Windows.Forms.DataGridView();
            this.lblHareketler = new System.Windows.Forms.Label();
            this.dgvHareketler = new System.Windows.Forms.DataGridView();
            this.grpIslem = new System.Windows.Forms.GroupBox();
            this.btnGonderiYenile = new System.Windows.Forms.Button();
            this.btnYeniGonderi = new System.Windows.Forms.Button();
            this.btnGonderiSil = new System.Windows.Forms.Button();
            this.lblGonderiAra = new System.Windows.Forms.Label();
            this.txtGonderiAra = new System.Windows.Forms.TextBox();
            this.btnGonderiAra = new System.Windows.Forms.Button();
            this.btnGonderiTemizle = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.lblSube = new System.Windows.Forms.Label();
            this.cmbSube = new System.Windows.Forms.ComboBox();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.btnHareketEkle = new System.Windows.Forms.Button();
            this.lblKurye = new System.Windows.Forms.Label();
            this.cmbKurye = new System.Windows.Forms.ComboBox();
            this.btnKuryeAta = new System.Windows.Forms.Button();
            this.lblFaturaNo = new System.Windows.Forms.Label();
            this.txtFaturaNo = new System.Windows.Forms.TextBox();
            this.lblKdv = new System.Windows.Forms.Label();
            this.numKdv = new System.Windows.Forms.NumericUpDown();
            this.btnFaturaOlustur = new System.Windows.Forms.Button();
            this.tabMusteri = new System.Windows.Forms.TabPage();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.lblAdresler = new System.Windows.Forms.Label();
            this.dgvAdresler = new System.Windows.Forms.DataGridView();
            this.btnMusteriYenile = new System.Windows.Forms.Button();
            this.btnYeniMusteri = new System.Windows.Forms.Button();
            this.btnMusteriSil = new System.Windows.Forms.Button();
            this.lblMusteriAra = new System.Windows.Forms.Label();
            this.txtMusteriAra = new System.Windows.Forms.TextBox();
            this.btnMusteriAra = new System.Windows.Forms.Button();
            this.btnMusteriTemizle = new System.Windows.Forms.Button();
            this.tabFatura = new System.Windows.Forms.TabPage();
            this.dgvFaturalar = new System.Windows.Forms.DataGridView();
            this.lblOdemeler = new System.Windows.Forms.Label();
            this.dgvOdemeler = new System.Windows.Forms.DataGridView();
            this.grpOdeme = new System.Windows.Forms.GroupBox();
            this.lblTutar = new System.Windows.Forms.Label();
            this.txtTutar = new System.Windows.Forms.TextBox();
            this.lblYontem = new System.Windows.Forms.Label();
            this.cmbOdemeYontemi = new System.Windows.Forms.ComboBox();
            this.chkOnay = new System.Windows.Forms.CheckBox();
            this.btnOdemeEkle = new System.Windows.Forms.Button();
            this.btnFaturaYenile = new System.Windows.Forms.Button();
            this.btnOdemeSil = new System.Windows.Forms.Button();
            this.tabFilo = new System.Windows.Forms.TabPage();
            this.lblKuryeler = new System.Windows.Forms.Label();
            this.dgvKuryeler = new System.Windows.Forms.DataGridView();
            this.lblSeferler = new System.Windows.Forms.Label();
            this.dgvSeferler = new System.Windows.Forms.DataGridView();
            this.btnKuryeAktiflik = new System.Windows.Forms.Button();
            this.btnFiloYenile = new System.Windows.Forms.Button();
            this.btnYeniKurye = new System.Windows.Forms.Button();
            this.btnKuryeSil = new System.Windows.Forms.Button();
            this.lblKuryeAra = new System.Windows.Forms.Label();
            this.txtKuryeAra = new System.Windows.Forms.TextBox();
            this.btnKuryeAra = new System.Windows.Forms.Button();
            this.btnKuryeTemizle = new System.Windows.Forms.Button();
            this.btnYeniSefer = new System.Windows.Forms.Button();
            this.btnSeferSil = new System.Windows.Forms.Button();
            this.lblSeferDurumu = new System.Windows.Forms.Label();
            this.cmbSeferDurumu = new System.Windows.Forms.ComboBox();
            this.btnSeferDurumGuncelle = new System.Windows.Forms.Button();
            this.tabTalep = new System.Windows.Forms.TabPage();
            this.dgvTalepler = new System.Windows.Forms.DataGridView();
            this.grpTalep = new System.Windows.Forms.GroupBox();
            this.lblTalepGonderi = new System.Windows.Forms.Label();
            this.cmbTalepGonderi = new System.Windows.Forms.ComboBox();
            this.lblTalepMusteri = new System.Windows.Forms.Label();
            this.cmbTalepMusteri = new System.Windows.Forms.ComboBox();
            this.lblTalepTuru = new System.Windows.Forms.Label();
            this.cmbTalepTuru = new System.Windows.Forms.ComboBox();
            this.lblTalepAciklama = new System.Windows.Forms.Label();
            this.txtTalepAciklama = new System.Windows.Forms.TextBox();
            this.btnTalepEkle = new System.Windows.Forms.Button();
            this.lblTalepDurumu = new System.Windows.Forms.Label();
            this.cmbTalepDurumu = new System.Windows.Forms.ComboBox();
            this.btnTalepDurumGuncelle = new System.Windows.Forms.Button();
            this.btnTalepYenile = new System.Windows.Forms.Button();
            this.btnTalepSil = new System.Windows.Forms.Button();
            this.durumCubugu = new System.Windows.Forms.StatusStrip();
            this.durumYazisi = new System.Windows.Forms.ToolStripStatusLabel();
            this.SuspendLayout();
            // 
            // tabKontrol
            // 
            this.tabKontrol.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabKontrol.Controls.Add(this.tabGonderi);
            this.tabKontrol.Controls.Add(this.tabMusteri);
            this.tabKontrol.Controls.Add(this.tabFatura);
            this.tabKontrol.Controls.Add(this.tabFilo);
            this.tabKontrol.Controls.Add(this.tabTalep);
            this.tabKontrol.Location = new System.Drawing.Point(8, 8);
            this.tabKontrol.Name = "tabKontrol";
            this.tabKontrol.SelectedIndex = 0;
            this.tabKontrol.Size = new System.Drawing.Size(1176, 676);
            this.tabKontrol.TabIndex = 0;
            // 
            // tabGonderi
            // 
            this.tabGonderi.Controls.Add(this.dgvGonderiler);
            this.tabGonderi.Controls.Add(this.lblPaketler);
            this.tabGonderi.Controls.Add(this.dgvPaketler);
            this.tabGonderi.Controls.Add(this.lblHareketler);
            this.tabGonderi.Controls.Add(this.dgvHareketler);
            this.tabGonderi.Controls.Add(this.grpIslem);
            this.tabGonderi.Location = new System.Drawing.Point(4, 24);
            this.tabGonderi.Name = "tabGonderi";
            this.tabGonderi.Padding = new System.Windows.Forms.Padding(3);
            this.tabGonderi.Size = new System.Drawing.Size(1168, 648);
            this.tabGonderi.TabIndex = 0;
            this.tabGonderi.Text = "Gönderiler";
            this.tabGonderi.UseVisualStyleBackColor = true;
            // 
            // dgvGonderiler
            // 
            this.dgvGonderiler.AllowUserToAddRows = false;
            this.dgvGonderiler.AllowUserToDeleteRows = false;
            this.dgvGonderiler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGonderiler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGonderiler.Location = new System.Drawing.Point(8, 8);
            this.dgvGonderiler.MultiSelect = false;
            this.dgvGonderiler.Name = "dgvGonderiler";
            this.dgvGonderiler.ReadOnly = true;
            this.dgvGonderiler.RowHeadersVisible = false;
            this.dgvGonderiler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGonderiler.Size = new System.Drawing.Size(1152, 232);
            this.dgvGonderiler.TabIndex = 0;
            this.dgvGonderiler.SelectionChanged += new System.EventHandler(this.dgvGonderiler_SelectionChanged);
            // 
            // lblPaketler
            // 
            this.lblPaketler.AutoSize = true;
            this.lblPaketler.Location = new System.Drawing.Point(8, 248);
            this.lblPaketler.Name = "lblPaketler";
            this.lblPaketler.Size = new System.Drawing.Size(120, 15);
            this.lblPaketler.TabIndex = 1;
            this.lblPaketler.Text = "Seçili gönderinin paketleri";
            // 
            // dgvPaketler
            // 
            this.dgvPaketler.AllowUserToAddRows = false;
            this.dgvPaketler.AllowUserToDeleteRows = false;
            this.dgvPaketler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPaketler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPaketler.Location = new System.Drawing.Point(8, 266);
            this.dgvPaketler.MultiSelect = false;
            this.dgvPaketler.Name = "dgvPaketler";
            this.dgvPaketler.ReadOnly = true;
            this.dgvPaketler.RowHeadersVisible = false;
            this.dgvPaketler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaketler.Size = new System.Drawing.Size(568, 150);
            this.dgvPaketler.TabIndex = 2;
            // 
            // lblHareketler
            // 
            this.lblHareketler.AutoSize = true;
            this.lblHareketler.Location = new System.Drawing.Point(592, 248);
            this.lblHareketler.Name = "lblHareketler";
            this.lblHareketler.Size = new System.Drawing.Size(130, 15);
            this.lblHareketler.TabIndex = 3;
            this.lblHareketler.Text = "Seçili gönderinin hareket geçmişi";
            // 
            // dgvHareketler
            // 
            this.dgvHareketler.AllowUserToAddRows = false;
            this.dgvHareketler.AllowUserToDeleteRows = false;
            this.dgvHareketler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHareketler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHareketler.Location = new System.Drawing.Point(592, 266);
            this.dgvHareketler.MultiSelect = false;
            this.dgvHareketler.Name = "dgvHareketler";
            this.dgvHareketler.ReadOnly = true;
            this.dgvHareketler.RowHeadersVisible = false;
            this.dgvHareketler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHareketler.Size = new System.Drawing.Size(568, 150);
            this.dgvHareketler.TabIndex = 4;
            // 
            // grpIslem
            // 
            this.grpIslem.Controls.Add(this.btnGonderiYenile);
            this.grpIslem.Controls.Add(this.btnYeniGonderi);
            this.grpIslem.Controls.Add(this.btnGonderiSil);
            this.grpIslem.Controls.Add(this.lblGonderiAra);
            this.grpIslem.Controls.Add(this.txtGonderiAra);
            this.grpIslem.Controls.Add(this.btnGonderiAra);
            this.grpIslem.Controls.Add(this.btnGonderiTemizle);
            this.grpIslem.Controls.Add(this.lblDurum);
            this.grpIslem.Controls.Add(this.cmbDurum);
            this.grpIslem.Controls.Add(this.lblSube);
            this.grpIslem.Controls.Add(this.cmbSube);
            this.grpIslem.Controls.Add(this.lblPersonel);
            this.grpIslem.Controls.Add(this.cmbPersonel);
            this.grpIslem.Controls.Add(this.lblAciklama);
            this.grpIslem.Controls.Add(this.txtAciklama);
            this.grpIslem.Controls.Add(this.btnHareketEkle);
            this.grpIslem.Controls.Add(this.lblKurye);
            this.grpIslem.Controls.Add(this.cmbKurye);
            this.grpIslem.Controls.Add(this.btnKuryeAta);
            this.grpIslem.Controls.Add(this.lblFaturaNo);
            this.grpIslem.Controls.Add(this.txtFaturaNo);
            this.grpIslem.Controls.Add(this.lblKdv);
            this.grpIslem.Controls.Add(this.numKdv);
            this.grpIslem.Controls.Add(this.btnFaturaOlustur);
            this.grpIslem.Location = new System.Drawing.Point(8, 424);
            this.grpIslem.Name = "grpIslem";
            this.grpIslem.Size = new System.Drawing.Size(1152, 200);
            this.grpIslem.TabIndex = 5;
            this.grpIslem.TabStop = false;
            this.grpIslem.Text = "Gönderi işlemleri";
            // 
            // btnGonderiYenile
            // 
            this.btnGonderiYenile.Location = new System.Drawing.Point(12, 24);
            this.btnGonderiYenile.Name = "btnGonderiYenile";
            this.btnGonderiYenile.Size = new System.Drawing.Size(110, 28);
            this.btnGonderiYenile.TabIndex = 0;
            this.btnGonderiYenile.Text = "Listeyi Yenile";
            this.btnGonderiYenile.UseVisualStyleBackColor = true;
            this.btnGonderiYenile.Click += new System.EventHandler(this.btnGonderiYenile_Click);
            // 
            // btnYeniGonderi
            // 
            this.btnYeniGonderi.Location = new System.Drawing.Point(130, 24);
            this.btnYeniGonderi.Name = "btnYeniGonderi";
            this.btnYeniGonderi.Size = new System.Drawing.Size(140, 28);
            this.btnYeniGonderi.TabIndex = 1;
            this.btnYeniGonderi.Text = "Yeni Gönderi Ekle";
            this.btnYeniGonderi.UseVisualStyleBackColor = true;
            this.btnYeniGonderi.Click += new System.EventHandler(this.btnYeniGonderi_Click);
            // 
            // btnGonderiSil
            // 
            this.btnGonderiSil.Location = new System.Drawing.Point(278, 24);
            this.btnGonderiSil.Name = "btnGonderiSil";
            this.btnGonderiSil.Size = new System.Drawing.Size(145, 28);
            this.btnGonderiSil.TabIndex = 19;
            this.btnGonderiSil.Text = "Seçili Gönderiyi Sil";
            this.btnGonderiSil.UseVisualStyleBackColor = true;
            this.btnGonderiSil.Click += new System.EventHandler(this.btnGonderiSil_Click);
            // 
            // lblGonderiAra
            // 
            this.lblGonderiAra.AutoSize = true;
            this.lblGonderiAra.Location = new System.Drawing.Point(445, 30);
            this.lblGonderiAra.Name = "lblGonderiAra";
            this.lblGonderiAra.Size = new System.Drawing.Size(125, 15);
            this.lblGonderiAra.TabIndex = 20;
            this.lblGonderiAra.Text = "Ara (Takip No / Kişi)";
            // 
            // txtGonderiAra
            // 
            this.txtGonderiAra.Location = new System.Drawing.Point(578, 26);
            this.txtGonderiAra.Name = "txtGonderiAra";
            this.txtGonderiAra.Size = new System.Drawing.Size(220, 23);
            this.txtGonderiAra.TabIndex = 21;
            this.txtGonderiAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGonderiAra_KeyDown);
            // 
            // btnGonderiAra
            // 
            this.btnGonderiAra.Location = new System.Drawing.Point(806, 25);
            this.btnGonderiAra.Name = "btnGonderiAra";
            this.btnGonderiAra.Size = new System.Drawing.Size(75, 26);
            this.btnGonderiAra.TabIndex = 22;
            this.btnGonderiAra.Text = "Ara";
            this.btnGonderiAra.UseVisualStyleBackColor = true;
            this.btnGonderiAra.Click += new System.EventHandler(this.btnGonderiAra_Click);
            // 
            // btnGonderiTemizle
            // 
            this.btnGonderiTemizle.Location = new System.Drawing.Point(889, 25);
            this.btnGonderiTemizle.Name = "btnGonderiTemizle";
            this.btnGonderiTemizle.Size = new System.Drawing.Size(80, 26);
            this.btnGonderiTemizle.TabIndex = 23;
            this.btnGonderiTemizle.Text = "Temizle";
            this.btnGonderiTemizle.UseVisualStyleBackColor = true;
            this.btnGonderiTemizle.Click += new System.EventHandler(this.btnGonderiTemizle_Click);
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(12, 70);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(90, 15);
            this.lblDurum.TabIndex = 2;
            this.lblDurum.Text = "Yeni durum";
            // 
            // cmbDurum
            // 
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Location = new System.Drawing.Point(12, 88);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(150, 23);
            this.cmbDurum.TabIndex = 3;
            // 
            // lblSube
            // 
            this.lblSube.AutoSize = true;
            this.lblSube.Location = new System.Drawing.Point(175, 70);
            this.lblSube.Name = "lblSube";
            this.lblSube.Size = new System.Drawing.Size(40, 15);
            this.lblSube.TabIndex = 4;
            this.lblSube.Text = "Şube";
            // 
            // cmbSube
            // 
            this.cmbSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSube.Location = new System.Drawing.Point(175, 88);
            this.cmbSube.Name = "cmbSube";
            this.cmbSube.Size = new System.Drawing.Size(170, 23);
            this.cmbSube.TabIndex = 5;
            // 
            // lblPersonel
            // 
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.Location = new System.Drawing.Point(358, 70);
            this.lblPersonel.Name = "lblPersonel";
            this.lblPersonel.Size = new System.Drawing.Size(120, 15);
            this.lblPersonel.TabIndex = 6;
            this.lblPersonel.Text = "İşlemi yapan personel";
            // 
            // cmbPersonel
            // 
            this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonel.Location = new System.Drawing.Point(358, 88);
            this.cmbPersonel.Name = "cmbPersonel";
            this.cmbPersonel.Size = new System.Drawing.Size(190, 23);
            this.cmbPersonel.TabIndex = 7;
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Location = new System.Drawing.Point(560, 70);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(60, 15);
            this.lblAciklama.TabIndex = 8;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(560, 88);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(300, 23);
            this.txtAciklama.TabIndex = 9;
            // 
            // btnHareketEkle
            // 
            this.btnHareketEkle.Location = new System.Drawing.Point(870, 87);
            this.btnHareketEkle.Name = "btnHareketEkle";
            this.btnHareketEkle.Size = new System.Drawing.Size(130, 26);
            this.btnHareketEkle.TabIndex = 10;
            this.btnHareketEkle.Text = "Hareket Ekle";
            this.btnHareketEkle.UseVisualStyleBackColor = true;
            this.btnHareketEkle.Click += new System.EventHandler(this.btnHareketEkle_Click);
            // 
            // lblKurye
            // 
            this.lblKurye.AutoSize = true;
            this.lblKurye.Location = new System.Drawing.Point(12, 132);
            this.lblKurye.Name = "lblKurye";
            this.lblKurye.Size = new System.Drawing.Size(40, 15);
            this.lblKurye.TabIndex = 11;
            this.lblKurye.Text = "Kurye";
            // 
            // cmbKurye
            // 
            this.cmbKurye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKurye.Location = new System.Drawing.Point(12, 150);
            this.cmbKurye.Name = "cmbKurye";
            this.cmbKurye.Size = new System.Drawing.Size(200, 23);
            this.cmbKurye.TabIndex = 12;
            // 
            // btnKuryeAta
            // 
            this.btnKuryeAta.Location = new System.Drawing.Point(220, 149);
            this.btnKuryeAta.Name = "btnKuryeAta";
            this.btnKuryeAta.Size = new System.Drawing.Size(130, 26);
            this.btnKuryeAta.TabIndex = 13;
            this.btnKuryeAta.Text = "Dağıtım Görevi Ata";
            this.btnKuryeAta.UseVisualStyleBackColor = true;
            this.btnKuryeAta.Click += new System.EventHandler(this.btnKuryeAta_Click);
            // 
            // lblFaturaNo
            // 
            this.lblFaturaNo.AutoSize = true;
            this.lblFaturaNo.Location = new System.Drawing.Point(370, 132);
            this.lblFaturaNo.Name = "lblFaturaNo";
            this.lblFaturaNo.Size = new System.Drawing.Size(90, 15);
            this.lblFaturaNo.TabIndex = 14;
            this.lblFaturaNo.Text = "Fatura numarası";
            // 
            // txtFaturaNo
            // 
            this.txtFaturaNo.Location = new System.Drawing.Point(370, 150);
            this.txtFaturaNo.Name = "txtFaturaNo";
            this.txtFaturaNo.Size = new System.Drawing.Size(160, 23);
            this.txtFaturaNo.TabIndex = 15;
            // 
            // lblKdv
            // 
            this.lblKdv.AutoSize = true;
            this.lblKdv.Location = new System.Drawing.Point(540, 132);
            this.lblKdv.Name = "lblKdv";
            this.lblKdv.Size = new System.Drawing.Size(70, 15);
            this.lblKdv.TabIndex = 16;
            this.lblKdv.Text = "KDV oranı";
            // 
            // numKdv
            // 
            this.numKdv.DecimalPlaces = 2;
            this.numKdv.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numKdv.Location = new System.Drawing.Point(540, 150);
            this.numKdv.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numKdv.Name = "numKdv";
            this.numKdv.Size = new System.Drawing.Size(80, 23);
            this.numKdv.TabIndex = 17;
            this.numKdv.Value = new decimal(new int[] { 20, 0, 0, 131072 });
            // 
            // btnFaturaOlustur
            // 
            this.btnFaturaOlustur.Location = new System.Drawing.Point(630, 149);
            this.btnFaturaOlustur.Name = "btnFaturaOlustur";
            this.btnFaturaOlustur.Size = new System.Drawing.Size(140, 26);
            this.btnFaturaOlustur.TabIndex = 18;
            this.btnFaturaOlustur.Text = "Fatura Oluştur";
            this.btnFaturaOlustur.UseVisualStyleBackColor = true;
            this.btnFaturaOlustur.Click += new System.EventHandler(this.btnFaturaOlustur_Click);
            // 
            // tabMusteri
            // 
            this.tabMusteri.Controls.Add(this.dgvMusteriler);
            this.tabMusteri.Controls.Add(this.lblAdresler);
            this.tabMusteri.Controls.Add(this.dgvAdresler);
            this.tabMusteri.Controls.Add(this.btnMusteriYenile);
            this.tabMusteri.Controls.Add(this.btnYeniMusteri);
            this.tabMusteri.Controls.Add(this.btnMusteriSil);
            this.tabMusteri.Controls.Add(this.lblMusteriAra);
            this.tabMusteri.Controls.Add(this.txtMusteriAra);
            this.tabMusteri.Controls.Add(this.btnMusteriAra);
            this.tabMusteri.Controls.Add(this.btnMusteriTemizle);
            this.tabMusteri.Location = new System.Drawing.Point(4, 24);
            this.tabMusteri.Name = "tabMusteri";
            this.tabMusteri.Padding = new System.Windows.Forms.Padding(3);
            this.tabMusteri.Size = new System.Drawing.Size(1168, 648);
            this.tabMusteri.TabIndex = 1;
            this.tabMusteri.Text = "Müşteriler";
            this.tabMusteri.UseVisualStyleBackColor = true;
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMusteriler.Location = new System.Drawing.Point(8, 8);
            this.dgvMusteriler.MultiSelect = false;
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.Size = new System.Drawing.Size(1152, 300);
            this.dgvMusteriler.TabIndex = 0;
            this.dgvMusteriler.SelectionChanged += new System.EventHandler(this.dgvMusteriler_SelectionChanged);
            // 
            // lblAdresler
            // 
            this.lblAdresler.AutoSize = true;
            this.lblAdresler.Location = new System.Drawing.Point(8, 318);
            this.lblAdresler.Name = "lblAdresler";
            this.lblAdresler.Size = new System.Drawing.Size(130, 15);
            this.lblAdresler.TabIndex = 1;
            this.lblAdresler.Text = "Seçili müşterinin adresleri";
            // 
            // dgvAdresler
            // 
            this.dgvAdresler.AllowUserToAddRows = false;
            this.dgvAdresler.AllowUserToDeleteRows = false;
            this.dgvAdresler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAdresler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdresler.Location = new System.Drawing.Point(8, 336);
            this.dgvAdresler.MultiSelect = false;
            this.dgvAdresler.Name = "dgvAdresler";
            this.dgvAdresler.ReadOnly = true;
            this.dgvAdresler.RowHeadersVisible = false;
            this.dgvAdresler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAdresler.Size = new System.Drawing.Size(1152, 200);
            this.dgvAdresler.TabIndex = 2;
            // 
            // btnMusteriYenile
            // 
            this.btnMusteriYenile.Location = new System.Drawing.Point(8, 550);
            this.btnMusteriYenile.Name = "btnMusteriYenile";
            this.btnMusteriYenile.Size = new System.Drawing.Size(110, 28);
            this.btnMusteriYenile.TabIndex = 3;
            this.btnMusteriYenile.Text = "Listeyi Yenile";
            this.btnMusteriYenile.UseVisualStyleBackColor = true;
            this.btnMusteriYenile.Click += new System.EventHandler(this.btnMusteriYenile_Click);
            // 
            // btnYeniMusteri
            // 
            this.btnYeniMusteri.Location = new System.Drawing.Point(126, 550);
            this.btnYeniMusteri.Name = "btnYeniMusteri";
            this.btnYeniMusteri.Size = new System.Drawing.Size(140, 28);
            this.btnYeniMusteri.TabIndex = 4;
            this.btnYeniMusteri.Text = "Yeni Müşteri Ekle";
            this.btnYeniMusteri.UseVisualStyleBackColor = true;
            this.btnYeniMusteri.Click += new System.EventHandler(this.btnYeniMusteri_Click);
            // 
            // btnMusteriSil
            // 
            this.btnMusteriSil.Location = new System.Drawing.Point(274, 550);
            this.btnMusteriSil.Name = "btnMusteriSil";
            this.btnMusteriSil.Size = new System.Drawing.Size(145, 28);
            this.btnMusteriSil.TabIndex = 5;
            this.btnMusteriSil.Text = "Seçili Müşteriyi Sil";
            this.btnMusteriSil.UseVisualStyleBackColor = true;
            this.btnMusteriSil.Click += new System.EventHandler(this.btnMusteriSil_Click);
            // 
            // lblMusteriAra
            // 
            this.lblMusteriAra.AutoSize = true;
            this.lblMusteriAra.Location = new System.Drawing.Point(445, 556);
            this.lblMusteriAra.Name = "lblMusteriAra";
            this.lblMusteriAra.Size = new System.Drawing.Size(130, 15);
            this.lblMusteriAra.TabIndex = 6;
            this.lblMusteriAra.Text = "Ara (Ad / Tel / Şirket)";
            // 
            // txtMusteriAra
            // 
            this.txtMusteriAra.Location = new System.Drawing.Point(585, 552);
            this.txtMusteriAra.Name = "txtMusteriAra";
            this.txtMusteriAra.Size = new System.Drawing.Size(220, 23);
            this.txtMusteriAra.TabIndex = 7;
            this.txtMusteriAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMusteriAra_KeyDown);
            // 
            // btnMusteriAra
            // 
            this.btnMusteriAra.Location = new System.Drawing.Point(813, 551);
            this.btnMusteriAra.Name = "btnMusteriAra";
            this.btnMusteriAra.Size = new System.Drawing.Size(75, 26);
            this.btnMusteriAra.TabIndex = 8;
            this.btnMusteriAra.Text = "Ara";
            this.btnMusteriAra.UseVisualStyleBackColor = true;
            this.btnMusteriAra.Click += new System.EventHandler(this.btnMusteriAra_Click);
            // 
            // btnMusteriTemizle
            // 
            this.btnMusteriTemizle.Location = new System.Drawing.Point(896, 551);
            this.btnMusteriTemizle.Name = "btnMusteriTemizle";
            this.btnMusteriTemizle.Size = new System.Drawing.Size(80, 26);
            this.btnMusteriTemizle.TabIndex = 9;
            this.btnMusteriTemizle.Text = "Temizle";
            this.btnMusteriTemizle.UseVisualStyleBackColor = true;
            this.btnMusteriTemizle.Click += new System.EventHandler(this.btnMusteriTemizle_Click);
            // 
            // tabFatura
            // 
            this.tabFatura.Controls.Add(this.dgvFaturalar);
            this.tabFatura.Controls.Add(this.lblOdemeler);
            this.tabFatura.Controls.Add(this.dgvOdemeler);
            this.tabFatura.Controls.Add(this.grpOdeme);
            this.tabFatura.Location = new System.Drawing.Point(4, 24);
            this.tabFatura.Name = "tabFatura";
            this.tabFatura.Padding = new System.Windows.Forms.Padding(3);
            this.tabFatura.Size = new System.Drawing.Size(1168, 648);
            this.tabFatura.TabIndex = 2;
            this.tabFatura.Text = "Fatura ve Ödeme";
            this.tabFatura.UseVisualStyleBackColor = true;
            // 
            // dgvFaturalar
            // 
            this.dgvFaturalar.AllowUserToAddRows = false;
            this.dgvFaturalar.AllowUserToDeleteRows = false;
            this.dgvFaturalar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFaturalar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFaturalar.Location = new System.Drawing.Point(8, 8);
            this.dgvFaturalar.MultiSelect = false;
            this.dgvFaturalar.Name = "dgvFaturalar";
            this.dgvFaturalar.ReadOnly = true;
            this.dgvFaturalar.RowHeadersVisible = false;
            this.dgvFaturalar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFaturalar.Size = new System.Drawing.Size(1152, 280);
            this.dgvFaturalar.TabIndex = 0;
            this.dgvFaturalar.SelectionChanged += new System.EventHandler(this.dgvFaturalar_SelectionChanged);
            // 
            // lblOdemeler
            // 
            this.lblOdemeler.AutoSize = true;
            this.lblOdemeler.Location = new System.Drawing.Point(8, 298);
            this.lblOdemeler.Name = "lblOdemeler";
            this.lblOdemeler.Size = new System.Drawing.Size(130, 15);
            this.lblOdemeler.TabIndex = 1;
            this.lblOdemeler.Text = "Seçili faturanın ödemeleri";
            // 
            // dgvOdemeler
            // 
            this.dgvOdemeler.AllowUserToAddRows = false;
            this.dgvOdemeler.AllowUserToDeleteRows = false;
            this.dgvOdemeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOdemeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOdemeler.Location = new System.Drawing.Point(8, 316);
            this.dgvOdemeler.MultiSelect = false;
            this.dgvOdemeler.Name = "dgvOdemeler";
            this.dgvOdemeler.ReadOnly = true;
            this.dgvOdemeler.RowHeadersVisible = false;
            this.dgvOdemeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOdemeler.Size = new System.Drawing.Size(1152, 180);
            this.dgvOdemeler.TabIndex = 2;
            // 
            // grpOdeme
            // 
            this.grpOdeme.Controls.Add(this.lblTutar);
            this.grpOdeme.Controls.Add(this.txtTutar);
            this.grpOdeme.Controls.Add(this.lblYontem);
            this.grpOdeme.Controls.Add(this.cmbOdemeYontemi);
            this.grpOdeme.Controls.Add(this.chkOnay);
            this.grpOdeme.Controls.Add(this.btnOdemeEkle);
            this.grpOdeme.Controls.Add(this.btnFaturaYenile);
            this.grpOdeme.Controls.Add(this.btnOdemeSil);
            this.grpOdeme.Location = new System.Drawing.Point(8, 506);
            this.grpOdeme.Name = "grpOdeme";
            this.grpOdeme.Size = new System.Drawing.Size(1152, 110);
            this.grpOdeme.TabIndex = 3;
            this.grpOdeme.TabStop = false;
            this.grpOdeme.Text = "Seçili faturaya ödeme ekle";
            // 
            // lblTutar
            // 
            this.lblTutar.AutoSize = true;
            this.lblTutar.Location = new System.Drawing.Point(12, 30);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(40, 15);
            this.lblTutar.TabIndex = 0;
            this.lblTutar.Text = "Tutar";
            // 
            // txtTutar
            // 
            this.txtTutar.Location = new System.Drawing.Point(12, 48);
            this.txtTutar.Name = "txtTutar";
            this.txtTutar.Size = new System.Drawing.Size(120, 23);
            this.txtTutar.TabIndex = 1;
            // 
            // lblYontem
            // 
            this.lblYontem.AutoSize = true;
            this.lblYontem.Location = new System.Drawing.Point(150, 30);
            this.lblYontem.Name = "lblYontem";
            this.lblYontem.Size = new System.Drawing.Size(90, 15);
            this.lblYontem.TabIndex = 2;
            this.lblYontem.Text = "Ödeme yöntemi";
            // 
            // cmbOdemeYontemi
            // 
            this.cmbOdemeYontemi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOdemeYontemi.Location = new System.Drawing.Point(150, 48);
            this.cmbOdemeYontemi.Name = "cmbOdemeYontemi";
            this.cmbOdemeYontemi.Size = new System.Drawing.Size(150, 23);
            this.cmbOdemeYontemi.TabIndex = 3;
            // 
            // chkOnay
            // 
            this.chkOnay.AutoSize = true;
            this.chkOnay.Location = new System.Drawing.Point(320, 51);
            this.chkOnay.Name = "chkOnay";
            this.chkOnay.Size = new System.Drawing.Size(100, 19);
            this.chkOnay.TabIndex = 4;
            this.chkOnay.Text = "Onaylandı";
            this.chkOnay.UseVisualStyleBackColor = true;
            // 
            // btnOdemeEkle
            // 
            this.btnOdemeEkle.Location = new System.Drawing.Point(440, 46);
            this.btnOdemeEkle.Name = "btnOdemeEkle";
            this.btnOdemeEkle.Size = new System.Drawing.Size(130, 27);
            this.btnOdemeEkle.TabIndex = 5;
            this.btnOdemeEkle.Text = "Ödeme Ekle";
            this.btnOdemeEkle.UseVisualStyleBackColor = true;
            this.btnOdemeEkle.Click += new System.EventHandler(this.btnOdemeEkle_Click);
            // 
            // btnFaturaYenile
            // 
            this.btnFaturaYenile.Location = new System.Drawing.Point(590, 46);
            this.btnFaturaYenile.Name = "btnFaturaYenile";
            this.btnFaturaYenile.Size = new System.Drawing.Size(110, 27);
            this.btnFaturaYenile.TabIndex = 6;
            this.btnFaturaYenile.Text = "Listeyi Yenile";
            this.btnFaturaYenile.UseVisualStyleBackColor = true;
            this.btnFaturaYenile.Click += new System.EventHandler(this.btnFaturaYenile_Click);
            // 
            // btnOdemeSil
            // 
            this.btnOdemeSil.Location = new System.Drawing.Point(712, 46);
            this.btnOdemeSil.Name = "btnOdemeSil";
            this.btnOdemeSil.Size = new System.Drawing.Size(145, 27);
            this.btnOdemeSil.TabIndex = 7;
            this.btnOdemeSil.Text = "Seçili Ödemeyi Sil";
            this.btnOdemeSil.UseVisualStyleBackColor = true;
            this.btnOdemeSil.Click += new System.EventHandler(this.btnOdemeSil_Click);
            // 
            // tabFilo
            // 
            this.tabFilo.Controls.Add(this.lblKuryeler);
            this.tabFilo.Controls.Add(this.dgvKuryeler);
            this.tabFilo.Controls.Add(this.lblSeferler);
            this.tabFilo.Controls.Add(this.dgvSeferler);
            this.tabFilo.Controls.Add(this.btnYeniKurye);
            this.tabFilo.Controls.Add(this.btnKuryeSil);
            this.tabFilo.Controls.Add(this.btnKuryeAktiflik);
            this.tabFilo.Controls.Add(this.btnFiloYenile);
            this.tabFilo.Controls.Add(this.lblKuryeAra);
            this.tabFilo.Controls.Add(this.txtKuryeAra);
            this.tabFilo.Controls.Add(this.btnKuryeAra);
            this.tabFilo.Controls.Add(this.btnKuryeTemizle);
            this.tabFilo.Controls.Add(this.btnYeniSefer);
            this.tabFilo.Controls.Add(this.btnSeferSil);
            this.tabFilo.Controls.Add(this.lblSeferDurumu);
            this.tabFilo.Controls.Add(this.cmbSeferDurumu);
            this.tabFilo.Controls.Add(this.btnSeferDurumGuncelle);
            this.tabFilo.Location = new System.Drawing.Point(4, 24);
            this.tabFilo.Name = "tabFilo";
            this.tabFilo.Padding = new System.Windows.Forms.Padding(3);
            this.tabFilo.Size = new System.Drawing.Size(1168, 648);
            this.tabFilo.TabIndex = 3;
            this.tabFilo.Text = "Kurye ve Sefer";
            this.tabFilo.UseVisualStyleBackColor = true;
            // 
            // lblKuryeler
            // 
            this.lblKuryeler.AutoSize = true;
            this.lblKuryeler.Location = new System.Drawing.Point(8, 8);
            this.lblKuryeler.Name = "lblKuryeler";
            this.lblKuryeler.Size = new System.Drawing.Size(60, 15);
            this.lblKuryeler.TabIndex = 0;
            this.lblKuryeler.Text = "Kuryeler";
            // 
            // dgvKuryeler
            // 
            this.dgvKuryeler.AllowUserToAddRows = false;
            this.dgvKuryeler.AllowUserToDeleteRows = false;
            this.dgvKuryeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKuryeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKuryeler.Location = new System.Drawing.Point(8, 26);
            this.dgvKuryeler.MultiSelect = false;
            this.dgvKuryeler.Name = "dgvKuryeler";
            this.dgvKuryeler.ReadOnly = true;
            this.dgvKuryeler.RowHeadersVisible = false;
            this.dgvKuryeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKuryeler.Size = new System.Drawing.Size(1152, 230);
            this.dgvKuryeler.TabIndex = 1;
            // 
            // lblSeferler
            // 
            this.lblSeferler.AutoSize = true;
            this.lblSeferler.Location = new System.Drawing.Point(8, 268);
            this.lblSeferler.Name = "lblSeferler";
            this.lblSeferler.Size = new System.Drawing.Size(60, 15);
            this.lblSeferler.TabIndex = 2;
            this.lblSeferler.Text = "Seferler";
            // 
            // dgvSeferler
            // 
            this.dgvSeferler.AllowUserToAddRows = false;
            this.dgvSeferler.AllowUserToDeleteRows = false;
            this.dgvSeferler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSeferler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSeferler.Location = new System.Drawing.Point(8, 286);
            this.dgvSeferler.MultiSelect = false;
            this.dgvSeferler.Name = "dgvSeferler";
            this.dgvSeferler.ReadOnly = true;
            this.dgvSeferler.RowHeadersVisible = false;
            this.dgvSeferler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSeferler.Size = new System.Drawing.Size(1152, 250);
            this.dgvSeferler.TabIndex = 3;
            this.dgvSeferler.SelectionChanged += new System.EventHandler(this.dgvSeferler_SelectionChanged);
            // 
            // btnYeniKurye
            // 
            this.btnYeniKurye.Location = new System.Drawing.Point(8, 548);
            this.btnYeniKurye.Name = "btnYeniKurye";
            this.btnYeniKurye.Size = new System.Drawing.Size(130, 28);
            this.btnYeniKurye.TabIndex = 4;
            this.btnYeniKurye.Text = "Yeni Kurye Ekle";
            this.btnYeniKurye.UseVisualStyleBackColor = true;
            this.btnYeniKurye.Click += new System.EventHandler(this.btnYeniKurye_Click);
            // 
            // btnKuryeSil
            // 
            this.btnKuryeSil.Location = new System.Drawing.Point(146, 548);
            this.btnKuryeSil.Name = "btnKuryeSil";
            this.btnKuryeSil.Size = new System.Drawing.Size(130, 28);
            this.btnKuryeSil.TabIndex = 5;
            this.btnKuryeSil.Text = "Seçili Kuryeyi Sil";
            this.btnKuryeSil.UseVisualStyleBackColor = true;
            this.btnKuryeSil.Click += new System.EventHandler(this.btnKuryeSil_Click);
            // 
            // btnKuryeAktiflik
            // 
            this.btnKuryeAktiflik.Location = new System.Drawing.Point(284, 548);
            this.btnKuryeAktiflik.Name = "btnKuryeAktiflik";
            this.btnKuryeAktiflik.Size = new System.Drawing.Size(205, 28);
            this.btnKuryeAktiflik.TabIndex = 6;
            this.btnKuryeAktiflik.Text = "Seçili Kuryeyi Aktif / Pasif Yap";
            this.btnKuryeAktiflik.UseVisualStyleBackColor = true;
            this.btnKuryeAktiflik.Click += new System.EventHandler(this.btnKuryeAktiflik_Click);
            // 
            // btnFiloYenile
            // 
            this.btnFiloYenile.Location = new System.Drawing.Point(497, 548);
            this.btnFiloYenile.Name = "btnFiloYenile";
            this.btnFiloYenile.Size = new System.Drawing.Size(105, 28);
            this.btnFiloYenile.TabIndex = 7;
            this.btnFiloYenile.Text = "Listeyi Yenile";
            this.btnFiloYenile.UseVisualStyleBackColor = true;
            this.btnFiloYenile.Click += new System.EventHandler(this.btnFiloYenile_Click);
            // 
            // lblKuryeAra
            // 
            this.lblKuryeAra.AutoSize = true;
            this.lblKuryeAra.Location = new System.Drawing.Point(622, 554);
            this.lblKuryeAra.Name = "lblKuryeAra";
            this.lblKuryeAra.Size = new System.Drawing.Size(65, 15);
            this.lblKuryeAra.TabIndex = 8;
            this.lblKuryeAra.Text = "Kurye Ara";
            // 
            // txtKuryeAra
            // 
            this.txtKuryeAra.Location = new System.Drawing.Point(692, 550);
            this.txtKuryeAra.Name = "txtKuryeAra";
            this.txtKuryeAra.Size = new System.Drawing.Size(200, 23);
            this.txtKuryeAra.TabIndex = 9;
            this.txtKuryeAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKuryeAra_KeyDown);
            // 
            // btnKuryeAra
            // 
            this.btnKuryeAra.Location = new System.Drawing.Point(900, 549);
            this.btnKuryeAra.Name = "btnKuryeAra";
            this.btnKuryeAra.Size = new System.Drawing.Size(70, 26);
            this.btnKuryeAra.TabIndex = 10;
            this.btnKuryeAra.Text = "Ara";
            this.btnKuryeAra.UseVisualStyleBackColor = true;
            this.btnKuryeAra.Click += new System.EventHandler(this.btnKuryeAra_Click);
            // 
            // btnKuryeTemizle
            // 
            this.btnKuryeTemizle.Location = new System.Drawing.Point(978, 549);
            this.btnKuryeTemizle.Name = "btnKuryeTemizle";
            this.btnKuryeTemizle.Size = new System.Drawing.Size(75, 26);
            this.btnKuryeTemizle.TabIndex = 11;
            this.btnKuryeTemizle.Text = "Temizle";
            this.btnKuryeTemizle.UseVisualStyleBackColor = true;
            this.btnKuryeTemizle.Click += new System.EventHandler(this.btnKuryeTemizle_Click);
            // 
            // btnYeniSefer
            // 
            this.btnYeniSefer.Location = new System.Drawing.Point(8, 588);
            this.btnYeniSefer.Name = "btnYeniSefer";
            this.btnYeniSefer.Size = new System.Drawing.Size(130, 28);
            this.btnYeniSefer.TabIndex = 12;
            this.btnYeniSefer.Text = "Yeni Sefer Ekle";
            this.btnYeniSefer.UseVisualStyleBackColor = true;
            this.btnYeniSefer.Click += new System.EventHandler(this.btnYeniSefer_Click);
            // 
            // btnSeferSil
            // 
            this.btnSeferSil.Location = new System.Drawing.Point(146, 588);
            this.btnSeferSil.Name = "btnSeferSil";
            this.btnSeferSil.Size = new System.Drawing.Size(130, 28);
            this.btnSeferSil.TabIndex = 13;
            this.btnSeferSil.Text = "Seçili Seferi Sil";
            this.btnSeferSil.UseVisualStyleBackColor = true;
            this.btnSeferSil.Click += new System.EventHandler(this.btnSeferSil_Click);
            // 
            // lblSeferDurumu
            // 
            this.lblSeferDurumu.AutoSize = true;
            this.lblSeferDurumu.Location = new System.Drawing.Point(296, 594);
            this.lblSeferDurumu.Name = "lblSeferDurumu";
            this.lblSeferDurumu.Size = new System.Drawing.Size(85, 15);
            this.lblSeferDurumu.TabIndex = 14;
            this.lblSeferDurumu.Text = "Sefer durumu";
            // 
            // cmbSeferDurumu
            // 
            this.cmbSeferDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeferDurumu.Location = new System.Drawing.Point(388, 590);
            this.cmbSeferDurumu.Name = "cmbSeferDurumu";
            this.cmbSeferDurumu.Size = new System.Drawing.Size(135, 23);
            this.cmbSeferDurumu.TabIndex = 15;
            // 
            // btnSeferDurumGuncelle
            // 
            this.btnSeferDurumGuncelle.Location = new System.Drawing.Point(531, 589);
            this.btnSeferDurumGuncelle.Name = "btnSeferDurumGuncelle";
            this.btnSeferDurumGuncelle.Size = new System.Drawing.Size(165, 27);
            this.btnSeferDurumGuncelle.TabIndex = 16;
            this.btnSeferDurumGuncelle.Text = "Sefer Durumu Güncelle";
            this.btnSeferDurumGuncelle.UseVisualStyleBackColor = true;
            this.btnSeferDurumGuncelle.Click += new System.EventHandler(this.btnSeferDurumGuncelle_Click);
            // 
            // tabTalep
            // 
            this.tabTalep.Controls.Add(this.dgvTalepler);
            this.tabTalep.Controls.Add(this.grpTalep);
            this.tabTalep.Location = new System.Drawing.Point(4, 24);
            this.tabTalep.Name = "tabTalep";
            this.tabTalep.Padding = new System.Windows.Forms.Padding(3);
            this.tabTalep.Size = new System.Drawing.Size(1168, 648);
            this.tabTalep.TabIndex = 4;
            this.tabTalep.Text = "Şikayet ve İade Talepleri";
            this.tabTalep.UseVisualStyleBackColor = true;
            // 
            // dgvTalepler
            // 
            this.dgvTalepler.AllowUserToAddRows = false;
            this.dgvTalepler.AllowUserToDeleteRows = false;
            this.dgvTalepler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTalepler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTalepler.Location = new System.Drawing.Point(8, 8);
            this.dgvTalepler.MultiSelect = false;
            this.dgvTalepler.Name = "dgvTalepler";
            this.dgvTalepler.ReadOnly = true;
            this.dgvTalepler.RowHeadersVisible = false;
            this.dgvTalepler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTalepler.Size = new System.Drawing.Size(1152, 330);
            this.dgvTalepler.TabIndex = 0;
            this.dgvTalepler.SelectionChanged += new System.EventHandler(this.dgvTalepler_SelectionChanged);
            // 
            // grpTalep
            // 
            this.grpTalep.Controls.Add(this.lblTalepGonderi);
            this.grpTalep.Controls.Add(this.cmbTalepGonderi);
            this.grpTalep.Controls.Add(this.lblTalepMusteri);
            this.grpTalep.Controls.Add(this.cmbTalepMusteri);
            this.grpTalep.Controls.Add(this.lblTalepTuru);
            this.grpTalep.Controls.Add(this.cmbTalepTuru);
            this.grpTalep.Controls.Add(this.lblTalepAciklama);
            this.grpTalep.Controls.Add(this.txtTalepAciklama);
            this.grpTalep.Controls.Add(this.btnTalepEkle);
            this.grpTalep.Controls.Add(this.lblTalepDurumu);
            this.grpTalep.Controls.Add(this.cmbTalepDurumu);
            this.grpTalep.Controls.Add(this.btnTalepDurumGuncelle);
            this.grpTalep.Controls.Add(this.btnTalepYenile);
            this.grpTalep.Controls.Add(this.btnTalepSil);
            this.grpTalep.Location = new System.Drawing.Point(8, 350);
            this.grpTalep.Name = "grpTalep";
            this.grpTalep.Size = new System.Drawing.Size(1152, 170);
            this.grpTalep.TabIndex = 1;
            this.grpTalep.TabStop = false;
            this.grpTalep.Text = "Talep işlemleri";
            // 
            // lblTalepGonderi
            // 
            this.lblTalepGonderi.AutoSize = true;
            this.lblTalepGonderi.Location = new System.Drawing.Point(12, 30);
            this.lblTalepGonderi.Name = "lblTalepGonderi";
            this.lblTalepGonderi.Size = new System.Drawing.Size(60, 15);
            this.lblTalepGonderi.TabIndex = 0;
            this.lblTalepGonderi.Text = "Gönderi";
            // 
            // cmbTalepGonderi
            // 
            this.cmbTalepGonderi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTalepGonderi.Location = new System.Drawing.Point(12, 48);
            this.cmbTalepGonderi.Name = "cmbTalepGonderi";
            this.cmbTalepGonderi.Size = new System.Drawing.Size(200, 23);
            this.cmbTalepGonderi.TabIndex = 1;
            // 
            // lblTalepMusteri
            // 
            this.lblTalepMusteri.AutoSize = true;
            this.lblTalepMusteri.Location = new System.Drawing.Point(226, 30);
            this.lblTalepMusteri.Name = "lblTalepMusteri";
            this.lblTalepMusteri.Size = new System.Drawing.Size(60, 15);
            this.lblTalepMusteri.TabIndex = 2;
            this.lblTalepMusteri.Text = "Müşteri";
            // 
            // cmbTalepMusteri
            // 
            this.cmbTalepMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTalepMusteri.Location = new System.Drawing.Point(226, 48);
            this.cmbTalepMusteri.Name = "cmbTalepMusteri";
            this.cmbTalepMusteri.Size = new System.Drawing.Size(200, 23);
            this.cmbTalepMusteri.TabIndex = 3;
            // 
            // lblTalepTuru
            // 
            this.lblTalepTuru.AutoSize = true;
            this.lblTalepTuru.Location = new System.Drawing.Point(440, 30);
            this.lblTalepTuru.Name = "lblTalepTuru";
            this.lblTalepTuru.Size = new System.Drawing.Size(70, 15);
            this.lblTalepTuru.TabIndex = 4;
            this.lblTalepTuru.Text = "Talep türü";
            // 
            // cmbTalepTuru
            // 
            this.cmbTalepTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTalepTuru.Location = new System.Drawing.Point(440, 48);
            this.cmbTalepTuru.Name = "cmbTalepTuru";
            this.cmbTalepTuru.Size = new System.Drawing.Size(120, 23);
            this.cmbTalepTuru.TabIndex = 5;
            // 
            // lblTalepAciklama
            // 
            this.lblTalepAciklama.AutoSize = true;
            this.lblTalepAciklama.Location = new System.Drawing.Point(574, 30);
            this.lblTalepAciklama.Name = "lblTalepAciklama";
            this.lblTalepAciklama.Size = new System.Drawing.Size(60, 15);
            this.lblTalepAciklama.TabIndex = 6;
            this.lblTalepAciklama.Text = "Açıklama";
            // 
            // txtTalepAciklama
            // 
            this.txtTalepAciklama.Location = new System.Drawing.Point(574, 48);
            this.txtTalepAciklama.Name = "txtTalepAciklama";
            this.txtTalepAciklama.Size = new System.Drawing.Size(390, 23);
            this.txtTalepAciklama.TabIndex = 7;
            // 
            // btnTalepEkle
            // 
            this.btnTalepEkle.Location = new System.Drawing.Point(976, 46);
            this.btnTalepEkle.Name = "btnTalepEkle";
            this.btnTalepEkle.Size = new System.Drawing.Size(130, 27);
            this.btnTalepEkle.TabIndex = 8;
            this.btnTalepEkle.Text = "Talep Ekle";
            this.btnTalepEkle.UseVisualStyleBackColor = true;
            this.btnTalepEkle.Click += new System.EventHandler(this.btnTalepEkle_Click);
            // 
            // lblTalepDurumu
            // 
            this.lblTalepDurumu.AutoSize = true;
            this.lblTalepDurumu.Location = new System.Drawing.Point(12, 100);
            this.lblTalepDurumu.Name = "lblTalepDurumu";
            this.lblTalepDurumu.Size = new System.Drawing.Size(90, 15);
            this.lblTalepDurumu.TabIndex = 9;
            this.lblTalepDurumu.Text = "Yeni talep durumu";
            // 
            // cmbTalepDurumu
            // 
            this.cmbTalepDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTalepDurumu.Location = new System.Drawing.Point(12, 118);
            this.cmbTalepDurumu.Name = "cmbTalepDurumu";
            this.cmbTalepDurumu.Size = new System.Drawing.Size(150, 23);
            this.cmbTalepDurumu.TabIndex = 10;
            // 
            // btnTalepDurumGuncelle
            // 
            this.btnTalepDurumGuncelle.Location = new System.Drawing.Point(172, 117);
            this.btnTalepDurumGuncelle.Name = "btnTalepDurumGuncelle";
            this.btnTalepDurumGuncelle.Size = new System.Drawing.Size(170, 27);
            this.btnTalepDurumGuncelle.TabIndex = 11;
            this.btnTalepDurumGuncelle.Text = "Seçili Talebi Güncelle";
            this.btnTalepDurumGuncelle.UseVisualStyleBackColor = true;
            this.btnTalepDurumGuncelle.Click += new System.EventHandler(this.btnTalepDurumGuncelle_Click);
            // 
            // btnTalepYenile
            // 
            this.btnTalepYenile.Location = new System.Drawing.Point(352, 117);
            this.btnTalepYenile.Name = "btnTalepYenile";
            this.btnTalepYenile.Size = new System.Drawing.Size(110, 27);
            this.btnTalepYenile.TabIndex = 12;
            this.btnTalepYenile.Text = "Listeyi Yenile";
            this.btnTalepYenile.UseVisualStyleBackColor = true;
            this.btnTalepYenile.Click += new System.EventHandler(this.btnTalepYenile_Click);
            // 
            // btnTalepSil
            // 
            this.btnTalepSil.Location = new System.Drawing.Point(474, 117);
            this.btnTalepSil.Name = "btnTalepSil";
            this.btnTalepSil.Size = new System.Drawing.Size(140, 27);
            this.btnTalepSil.TabIndex = 13;
            this.btnTalepSil.Text = "Seçili Talebi Sil";
            this.btnTalepSil.UseVisualStyleBackColor = true;
            this.btnTalepSil.Click += new System.EventHandler(this.btnTalepSil_Click);
            // 
            // durumCubugu
            // 
            this.durumCubugu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.durumYazisi });
            this.durumCubugu.Location = new System.Drawing.Point(0, 694);
            this.durumCubugu.Name = "durumCubugu";
            this.durumCubugu.Size = new System.Drawing.Size(1192, 22);
            this.durumCubugu.TabIndex = 1;
            // 
            // durumYazisi
            // 
            this.durumYazisi.Name = "durumYazisi";
            this.durumYazisi.Size = new System.Drawing.Size(60, 17);
            this.durumYazisi.Text = "Hazır";
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1192, 716);
            this.Controls.Add(this.tabKontrol);
            this.Controls.Add(this.durumCubugu);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nakliye ve Kargo Yönetim Sistemi";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabKontrol;
        private System.Windows.Forms.TabPage tabGonderi;
        private System.Windows.Forms.DataGridView dgvGonderiler;
        private System.Windows.Forms.Label lblPaketler;
        private System.Windows.Forms.DataGridView dgvPaketler;
        private System.Windows.Forms.Label lblHareketler;
        private System.Windows.Forms.DataGridView dgvHareketler;
        private System.Windows.Forms.GroupBox grpIslem;
        private System.Windows.Forms.Button btnGonderiYenile;
        private System.Windows.Forms.Button btnYeniGonderi;
        private System.Windows.Forms.Button btnGonderiSil;
        private System.Windows.Forms.Label lblGonderiAra;
        private System.Windows.Forms.TextBox txtGonderiAra;
        private System.Windows.Forms.Button btnGonderiAra;
        private System.Windows.Forms.Button btnGonderiTemizle;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.Label lblSube;
        private System.Windows.Forms.ComboBox cmbSube;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Button btnHareketEkle;
        private System.Windows.Forms.Label lblKurye;
        private System.Windows.Forms.ComboBox cmbKurye;
        private System.Windows.Forms.Button btnKuryeAta;
        private System.Windows.Forms.Label lblFaturaNo;
        private System.Windows.Forms.TextBox txtFaturaNo;
        private System.Windows.Forms.Label lblKdv;
        private System.Windows.Forms.NumericUpDown numKdv;
        private System.Windows.Forms.Button btnFaturaOlustur;
        private System.Windows.Forms.TabPage tabMusteri;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.Label lblAdresler;
        private System.Windows.Forms.DataGridView dgvAdresler;
        private System.Windows.Forms.Button btnMusteriYenile;
        private System.Windows.Forms.Button btnYeniMusteri;
        private System.Windows.Forms.Button btnMusteriSil;
        private System.Windows.Forms.Label lblMusteriAra;
        private System.Windows.Forms.TextBox txtMusteriAra;
        private System.Windows.Forms.Button btnMusteriAra;
        private System.Windows.Forms.Button btnMusteriTemizle;
        private System.Windows.Forms.TabPage tabFatura;
        private System.Windows.Forms.DataGridView dgvFaturalar;
        private System.Windows.Forms.Label lblOdemeler;
        private System.Windows.Forms.DataGridView dgvOdemeler;
        private System.Windows.Forms.GroupBox grpOdeme;
        private System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.TextBox txtTutar;
        private System.Windows.Forms.Label lblYontem;
        private System.Windows.Forms.ComboBox cmbOdemeYontemi;
        private System.Windows.Forms.CheckBox chkOnay;
        private System.Windows.Forms.Button btnOdemeEkle;
        private System.Windows.Forms.Button btnFaturaYenile;
        private System.Windows.Forms.Button btnOdemeSil;
        private System.Windows.Forms.TabPage tabFilo;
        private System.Windows.Forms.Label lblKuryeler;
        private System.Windows.Forms.DataGridView dgvKuryeler;
        private System.Windows.Forms.Label lblSeferler;
        private System.Windows.Forms.DataGridView dgvSeferler;
        private System.Windows.Forms.Button btnKuryeAktiflik;
        private System.Windows.Forms.Button btnFiloYenile;
        private System.Windows.Forms.Button btnYeniKurye;
        private System.Windows.Forms.Button btnKuryeSil;
        private System.Windows.Forms.Label lblKuryeAra;
        private System.Windows.Forms.TextBox txtKuryeAra;
        private System.Windows.Forms.Button btnKuryeAra;
        private System.Windows.Forms.Button btnKuryeTemizle;
        private System.Windows.Forms.Button btnYeniSefer;
        private System.Windows.Forms.Button btnSeferSil;
        private System.Windows.Forms.Label lblSeferDurumu;
        private System.Windows.Forms.ComboBox cmbSeferDurumu;
        private System.Windows.Forms.Button btnSeferDurumGuncelle;
        private System.Windows.Forms.TabPage tabTalep;
        private System.Windows.Forms.DataGridView dgvTalepler;
        private System.Windows.Forms.GroupBox grpTalep;
        private System.Windows.Forms.Label lblTalepGonderi;
        private System.Windows.Forms.ComboBox cmbTalepGonderi;
        private System.Windows.Forms.Label lblTalepMusteri;
        private System.Windows.Forms.ComboBox cmbTalepMusteri;
        private System.Windows.Forms.Label lblTalepTuru;
        private System.Windows.Forms.ComboBox cmbTalepTuru;
        private System.Windows.Forms.Label lblTalepAciklama;
        private System.Windows.Forms.TextBox txtTalepAciklama;
        private System.Windows.Forms.Button btnTalepEkle;
        private System.Windows.Forms.Label lblTalepDurumu;
        private System.Windows.Forms.ComboBox cmbTalepDurumu;
        private System.Windows.Forms.Button btnTalepDurumGuncelle;
        private System.Windows.Forms.Button btnTalepYenile;
        private System.Windows.Forms.Button btnTalepSil;
        private System.Windows.Forms.StatusStrip durumCubugu;
        private System.Windows.Forms.ToolStripStatusLabel durumYazisi;
    }
}
