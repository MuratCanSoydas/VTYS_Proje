namespace VTYSKargoApp
{
    partial class SeferEkleFormu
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
            this.lblArac = new System.Windows.Forms.Label();
            this.cmbArac = new System.Windows.Forms.ComboBox();
            this.lblKurye = new System.Windows.Forms.Label();
            this.cmbKurye = new System.Windows.Forms.ComboBox();
            this.lblCikisSube = new System.Windows.Forms.Label();
            this.cmbCikisSube = new System.Windows.Forms.ComboBox();
            this.lblVarisSube = new System.Windows.Forms.Label();
            this.cmbVarisSube = new System.Windows.Forms.ComboBox();
            this.lblKalkis = new System.Windows.Forms.Label();
            this.dtpKalkis = new System.Windows.Forms.DateTimePicker();
            this.lblSeferDurumu = new System.Windows.Forms.Label();
            this.cmbSeferDurumu = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblArac
            //
            this.lblArac.AutoSize = true;
            this.lblArac.Location = new System.Drawing.Point(18, 26);
            this.lblArac.Name = "lblArac";
            this.lblArac.Size = new System.Drawing.Size(40, 15);
            this.lblArac.TabIndex = 0;
            this.lblArac.Text = "Araç";
            //
            // cmbArac
            //
            this.cmbArac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArac.Location = new System.Drawing.Point(130, 22);
            this.cmbArac.Name = "cmbArac";
            this.cmbArac.Size = new System.Drawing.Size(310, 23);
            this.cmbArac.TabIndex = 1;
            //
            // lblKurye
            //
            this.lblKurye.AutoSize = true;
            this.lblKurye.Location = new System.Drawing.Point(18, 60);
            this.lblKurye.Name = "lblKurye";
            this.lblKurye.Size = new System.Drawing.Size(45, 15);
            this.lblKurye.TabIndex = 2;
            this.lblKurye.Text = "Kurye";
            //
            // cmbKurye
            //
            this.cmbKurye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKurye.Location = new System.Drawing.Point(130, 56);
            this.cmbKurye.Name = "cmbKurye";
            this.cmbKurye.Size = new System.Drawing.Size(310, 23);
            this.cmbKurye.TabIndex = 3;
            //
            // lblCikisSube
            //
            this.lblCikisSube.AutoSize = true;
            this.lblCikisSube.Location = new System.Drawing.Point(18, 94);
            this.lblCikisSube.Name = "lblCikisSube";
            this.lblCikisSube.Size = new System.Drawing.Size(80, 15);
            this.lblCikisSube.TabIndex = 4;
            this.lblCikisSube.Text = "Çıkış şubesi";
            //
            // cmbCikisSube
            //
            this.cmbCikisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCikisSube.Location = new System.Drawing.Point(130, 90);
            this.cmbCikisSube.Name = "cmbCikisSube";
            this.cmbCikisSube.Size = new System.Drawing.Size(310, 23);
            this.cmbCikisSube.TabIndex = 5;
            //
            // lblVarisSube
            //
            this.lblVarisSube.AutoSize = true;
            this.lblVarisSube.Location = new System.Drawing.Point(18, 128);
            this.lblVarisSube.Name = "lblVarisSube";
            this.lblVarisSube.Size = new System.Drawing.Size(80, 15);
            this.lblVarisSube.TabIndex = 6;
            this.lblVarisSube.Text = "Varış şubesi";
            //
            // cmbVarisSube
            //
            this.cmbVarisSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVarisSube.Location = new System.Drawing.Point(130, 124);
            this.cmbVarisSube.Name = "cmbVarisSube";
            this.cmbVarisSube.Size = new System.Drawing.Size(310, 23);
            this.cmbVarisSube.TabIndex = 7;
            //
            // lblKalkis
            //
            this.lblKalkis.AutoSize = true;
            this.lblKalkis.Location = new System.Drawing.Point(18, 162);
            this.lblKalkis.Name = "lblKalkis";
            this.lblKalkis.Size = new System.Drawing.Size(90, 15);
            this.lblKalkis.TabIndex = 8;
            this.lblKalkis.Text = "Kalkış zamanı";
            //
            // dtpKalkis
            //
            this.dtpKalkis.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpKalkis.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpKalkis.Location = new System.Drawing.Point(130, 158);
            this.dtpKalkis.Name = "dtpKalkis";
            this.dtpKalkis.Size = new System.Drawing.Size(200, 23);
            this.dtpKalkis.TabIndex = 9;
            //
            // lblSeferDurumu
            //
            this.lblSeferDurumu.AutoSize = true;
            this.lblSeferDurumu.Location = new System.Drawing.Point(18, 196);
            this.lblSeferDurumu.Name = "lblSeferDurumu";
            this.lblSeferDurumu.Size = new System.Drawing.Size(90, 15);
            this.lblSeferDurumu.TabIndex = 10;
            this.lblSeferDurumu.Text = "Sefer durumu";
            //
            // cmbSeferDurumu
            //
            this.cmbSeferDurumu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSeferDurumu.Location = new System.Drawing.Point(130, 192);
            this.cmbSeferDurumu.Name = "cmbSeferDurumu";
            this.cmbSeferDurumu.Size = new System.Drawing.Size(200, 23);
            this.cmbSeferDurumu.TabIndex = 11;
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(200, 238);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(115, 30);
            this.btnKaydet.TabIndex = 12;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnIptal
            //
            this.btnIptal.Location = new System.Drawing.Point(325, 238);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(115, 30);
            this.btnIptal.TabIndex = 13;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // SeferEkleFormu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(462, 286);
            this.Controls.Add(this.lblArac);
            this.Controls.Add(this.cmbArac);
            this.Controls.Add(this.lblKurye);
            this.Controls.Add(this.cmbKurye);
            this.Controls.Add(this.lblCikisSube);
            this.Controls.Add(this.cmbCikisSube);
            this.Controls.Add(this.lblVarisSube);
            this.Controls.Add(this.cmbVarisSube);
            this.Controls.Add(this.lblKalkis);
            this.Controls.Add(this.dtpKalkis);
            this.Controls.Add(this.lblSeferDurumu);
            this.Controls.Add(this.cmbSeferDurumu);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SeferEkleFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Sefer";
            this.Load += new System.EventHandler(this.SeferEkleFormu_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblArac;
        private System.Windows.Forms.ComboBox cmbArac;
        private System.Windows.Forms.Label lblKurye;
        private System.Windows.Forms.ComboBox cmbKurye;
        private System.Windows.Forms.Label lblCikisSube;
        private System.Windows.Forms.ComboBox cmbCikisSube;
        private System.Windows.Forms.Label lblVarisSube;
        private System.Windows.Forms.ComboBox cmbVarisSube;
        private System.Windows.Forms.Label lblKalkis;
        private System.Windows.Forms.DateTimePicker dtpKalkis;
        private System.Windows.Forms.Label lblSeferDurumu;
        private System.Windows.Forms.ComboBox cmbSeferDurumu;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnIptal;
    }
}
