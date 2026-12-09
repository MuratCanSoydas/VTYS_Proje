using System;
using System.Windows.Forms;

namespace VTYSKargoApp
{
    public partial class BaglantiFormu : Form
    {
        public BaglantiFormu()
        {
            InitializeComponent();
        }

        private void BaglantiFormu_Load(object sender, EventArgs e)
        {
            txtSunucu.Text = Veritabani.Sunucu;
            txtPort.Text = Veritabani.Port;
            txtVeritabani.Text = Veritabani.VeritabaniAdi;
            txtKullanici.Text = Veritabani.Kullanici;
            txtSifre.Text = Veritabani.Sifre;
        }

        private void btnBaglan_Click(object sender, EventArgs e)
        {
            Veritabani.Sunucu = txtSunucu.Text.Trim();
            Veritabani.Port = txtPort.Text.Trim();
            Veritabani.VeritabaniAdi = txtVeritabani.Text.Trim();
            Veritabani.Kullanici = txtKullanici.Text.Trim();
            Veritabani.Sifre = txtSifre.Text;

            try
            {
                Veritabani.BaglantiyiTestEt();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bağlantı kurulamadı:" + Environment.NewLine + hata.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
