using System;
using System.Data;
using System.Windows.Forms;

namespace VTYSKargoApp
{
    public partial class SeferEkleFormu : Form
    {
        public SeferEkleFormu()
        {
            InitializeComponent();
        }

        private void SeferEkleFormu_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable araclar = Veritabani.Sorgula(
                    "SELECT arac_id, plaka || ' - ' || marka_model AS arac_bilgi " +
                    "FROM arac WHERE aktif_mi ORDER BY plaka;");
                cmbArac.DisplayMember = "arac_bilgi";
                cmbArac.ValueMember = "arac_id";
                cmbArac.DataSource = araclar;

                DataTable kuryeler = Veritabani.Sorgula(
                    "SELECT ku.kisi_id, k.ad || ' ' || k.soyad AS kurye_adi " +
                    "FROM kurye ku JOIN kisi k ON k.kisi_id = ku.kisi_id " +
                    "WHERE ku.aktif_mi ORDER BY k.ad;");
                cmbKurye.DisplayMember = "kurye_adi";
                cmbKurye.ValueMember = "kisi_id";
                cmbKurye.DataSource = kuryeler;

                DataTable subeler = Veritabani.Sorgula(
                    "SELECT sube_id, sube_adi FROM sube WHERE aktif_mi ORDER BY sube_adi;");
                DataTable subeler2 = subeler.Copy();

                cmbCikisSube.DisplayMember = "sube_adi";
                cmbCikisSube.ValueMember = "sube_id";
                cmbCikisSube.DataSource = subeler;

                cmbVarisSube.DisplayMember = "sube_adi";
                cmbVarisSube.ValueMember = "sube_id";
                cmbVarisSube.DataSource = subeler2;
                if (subeler2.Rows.Count > 1)
                    cmbVarisSube.SelectedIndex = 1;

                cmbSeferDurumu.Items.Clear();
                cmbSeferDurumu.Items.Add("planlandi");
                cmbSeferDurumu.Items.Add("yolda");
                cmbSeferDurumu.Items.Add("tamamlandi");
                cmbSeferDurumu.Items.Add("iptal");
                cmbSeferDurumu.SelectedIndex = 0;

                dtpKalkis.Value = DateTime.Now;
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbArac.SelectedValue == null || cmbKurye.SelectedValue == null ||
                cmbCikisSube.SelectedValue == null || cmbVarisSube.SelectedValue == null)
            {
                MessageBox.Show("Bütün seçimleri yapın.", "Bilgi");
                return;
            }
            if (Convert.ToInt64(cmbCikisSube.SelectedValue) == Convert.ToInt64(cmbVarisSube.SelectedValue))
            {
                MessageBox.Show("Çıkış ve varış şubesi aynı olamaz.", "Bilgi");
                return;
            }

            try
            {
                string durum = cmbSeferDurumu.SelectedItem.ToString();
                DateTimeOffset kalkis = new DateTimeOffset(dtpKalkis.Value);

                Veritabani.Calistir(
                    "INSERT INTO sefer (arac_id, kurye_id, cikis_sube_id, varis_sube_id, kalkis_zamani, sefer_durumu) " +
                    "VALUES (@arac, @kurye, @cikis, @varis, @kalkis, @durum::sefer_durumu_turu);",
                    Veritabani.P("@arac", Convert.ToInt64(cmbArac.SelectedValue)),
                    Veritabani.P("@kurye", Convert.ToInt64(cmbKurye.SelectedValue)),
                    Veritabani.P("@cikis", Convert.ToInt64(cmbCikisSube.SelectedValue)),
                    Veritabani.P("@varis", Convert.ToInt64(cmbVarisSube.SelectedValue)),
                    Veritabani.P("@kalkis", kalkis),
                    Veritabani.P("@durum", durum));

                MessageBox.Show("Sefer kaydedildi.", "Tamam");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
