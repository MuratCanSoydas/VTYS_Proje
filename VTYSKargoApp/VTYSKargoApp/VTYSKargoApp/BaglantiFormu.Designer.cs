namespace VTYSKargoApp
{
    partial class BaglantiFormu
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblSunucu = new System.Windows.Forms.Label();
            this.txtSunucu = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblVeritabani = new System.Windows.Forms.Label();
            this.txtVeritabani = new System.Windows.Forms.TextBox();
            this.lblKullanici = new System.Windows.Forms.Label();
            this.txtKullanici = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(260, 20);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Veritabanı Bağlantı Bilgileri";
            // 
            // lblSunucu
            // 
            this.lblSunucu.AutoSize = true;
            this.lblSunucu.Location = new System.Drawing.Point(22, 60);
            this.lblSunucu.Name = "lblSunucu";
            this.lblSunucu.Size = new System.Drawing.Size(60, 15);
            this.lblSunucu.TabIndex = 1;
            this.lblSunucu.Text = "Sunucu";
            // 
            // txtSunucu
            // 
            this.txtSunucu.Location = new System.Drawing.Point(130, 56);
            this.txtSunucu.Name = "txtSunucu";
            this.txtSunucu.Size = new System.Drawing.Size(200, 23);
            this.txtSunucu.TabIndex = 2;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(22, 92);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(40, 15);
            this.lblPort.TabIndex = 3;
            this.lblPort.Text = "Port";
            // 
            // txtPort
            // 
            this.txtPort.Location = new System.Drawing.Point(130, 88);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(200, 23);
            this.txtPort.TabIndex = 4;
            // 
            // lblVeritabani
            // 
            this.lblVeritabani.AutoSize = true;
            this.lblVeritabani.Location = new System.Drawing.Point(22, 124);
            this.lblVeritabani.Name = "lblVeritabani";
            this.lblVeritabani.Size = new System.Drawing.Size(70, 15);
            this.lblVeritabani.TabIndex = 5;
            this.lblVeritabani.Text = "Veritabanı";
            // 
            // txtVeritabani
            // 
            this.txtVeritabani.Location = new System.Drawing.Point(130, 120);
            this.txtVeritabani.Name = "txtVeritabani";
            this.txtVeritabani.Size = new System.Drawing.Size(200, 23);
            this.txtVeritabani.TabIndex = 6;
            // 
            // lblKullanici
            // 
            this.lblKullanici.AutoSize = true;
            this.lblKullanici.Location = new System.Drawing.Point(22, 156);
            this.lblKullanici.Name = "lblKullanici";
            this.lblKullanici.Size = new System.Drawing.Size(70, 15);
            this.lblKullanici.TabIndex = 7;
            this.lblKullanici.Text = "Kullanıcı";
            // 
            // txtKullanici
            // 
            this.txtKullanici.Location = new System.Drawing.Point(130, 152);
            this.txtKullanici.Name = "txtKullanici";
            this.txtKullanici.Size = new System.Drawing.Size(200, 23);
            this.txtKullanici.TabIndex = 8;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(22, 188);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(40, 15);
            this.lblSifre.TabIndex = 9;
            this.lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            this.txtSifre.Location = new System.Drawing.Point(130, 184);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(200, 23);
            this.txtSifre.TabIndex = 10;
            // 
            // btnBaglan
            // 
            this.btnBaglan.Location = new System.Drawing.Point(130, 226);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(95, 30);
            this.btnBaglan.TabIndex = 11;
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.UseVisualStyleBackColor = true;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Location = new System.Drawing.Point(235, 226);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(95, 30);
            this.btnIptal.TabIndex = 12;
            this.btnIptal.Text = "İptal";
            this.btnIptal.UseVisualStyleBackColor = true;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // BaglantiFormu
            // 
            this.AcceptButton = this.btnBaglan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(364, 281);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtKullanici);
            this.Controls.Add(this.lblKullanici);
            this.Controls.Add(this.txtVeritabani);
            this.Controls.Add(this.lblVeritabani);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtSunucu);
            this.Controls.Add(this.lblSunucu);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BaglantiFormu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bağlantı";
            this.Load += new System.EventHandler(this.BaglantiFormu_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblSunucu;
        private System.Windows.Forms.TextBox txtSunucu;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblVeritabani;
        private System.Windows.Forms.TextBox txtVeritabani;
        private System.Windows.Forms.Label lblKullanici;
        private System.Windows.Forms.TextBox txtKullanici;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnIptal;
    }
}
