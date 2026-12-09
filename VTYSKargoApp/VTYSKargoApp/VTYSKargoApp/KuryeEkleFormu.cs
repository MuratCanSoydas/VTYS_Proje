using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace VTYSKargoApp
{
    public partial class KuryeEkleFormu : Form
    {
        public KuryeEkleFormu()
        {
            InitializeComponent();
        }

        private void KuryeEkleFormu_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable subeler = Veritabani.Sorgula(
                    "SELECT sube_id, sube_adi FROM sube WHERE aktif_mi ORDER BY sube_adi;");
                cmbSube.DisplayMember = "sube_adi";
                cmbSube.ValueMember = "sube_id";
                cmbSube.DataSource = subeler;

                cmbEhliyet.Items.Clear();
                cmbEhliyet.Items.Add("A2");
                cmbEhliyet.Items.Add("A");
                cmbEhliyet.Items.Add("B");
                cmbEhliyet.Items.Add("C");
                cmbEhliyet.Items.Add("CE");
                cmbEhliyet.Items.Add("D");
                cmbEhliyet.SelectedItem = "B";

                dtpIseGiris.Value = DateTime.Today;
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim().Length == 0 || txtSoyad.Text.Trim().Length == 0 ||
                txtTelefon.Text.Trim().Length == 0 || txtEposta.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ad, soyad, telefon ve e-posta zorunludur.", "Bilgi");
                return;
            }
            if (txtSicilNo.Text.Trim().Length == 0 || cmbSube.SelectedValue == null || cmbEhliyet.SelectedItem == null)
            {
                MessageBox.Show("Sicil no, şube ve ehliyet sınıfı zorunludur.", "Bilgi");
                return;
            }
            if (txtAdresBasligi.Text.Trim().Length == 0 || txtIl.Text.Trim().Length == 0 ||
                txtIlce.Text.Trim().Length == 0 || txtAcikAdres.Text.Trim().Length == 0 ||
                txtPostaKodu.Text.Trim().Length == 0)
            {
                MessageBox.Show("Adres bilgilerinin tamamı zorunludur (her kişinin en az bir adresi olmalıdır).", "Bilgi");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti = Veritabani.Ac())
                using (NpgsqlTransaction islem = baglanti.BeginTransaction())
                {
                    long kisiId;

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO kisi (ad, soyad, telefon, e_posta) " +
                        "VALUES (@ad, @soyad, @telefon, @eposta) RETURNING kisi_id;", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@telefon", txtTelefon.Text.Trim());
                        komut.Parameters.AddWithValue("@eposta", txtEposta.Text.Trim());
                        kisiId = Convert.ToInt64(komut.ExecuteScalar());
                    }

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO personel (kisi_id, sicil_no, ise_giris_tarihi, maas, sube_id, personel_turu) " +
                        "VALUES (@kisi, @sicil, @giris, @maas, @sube, 'kurye'::tur_personel);", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kisi", kisiId);
                        komut.Parameters.AddWithValue("@sicil", txtSicilNo.Text.Trim());
                        komut.Parameters.AddWithValue("@giris", DateOnly.FromDateTime(dtpIseGiris.Value));
                        komut.Parameters.AddWithValue("@maas", numMaas.Value);
                        komut.Parameters.AddWithValue("@sube", Convert.ToInt64(cmbSube.SelectedValue));
                        komut.ExecuteNonQuery();
                    }

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO kurye (kisi_id, ehliyet_sinifi, aktif_mi) " +
                        "VALUES (@kisi, @ehliyet, true);", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kisi", kisiId);
                        komut.Parameters.AddWithValue("@ehliyet", cmbEhliyet.SelectedItem.ToString());
                        komut.ExecuteNonQuery();
                    }

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO kisi_adresi (kisi_id, adres_basligi, il, ilce, acik_adres, posta_kodu) " +
                        "VALUES (@kisi, @baslik, @il, @ilce, @acik, @posta);", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kisi", kisiId);
                        komut.Parameters.AddWithValue("@baslik", txtAdresBasligi.Text.Trim());
                        komut.Parameters.AddWithValue("@il", txtIl.Text.Trim());
                        komut.Parameters.AddWithValue("@ilce", txtIlce.Text.Trim());
                        komut.Parameters.AddWithValue("@acik", txtAcikAdres.Text.Trim());
                        komut.Parameters.AddWithValue("@posta", txtPostaKodu.Text.Trim());
                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                }

                MessageBox.Show("Kurye kaydedildi.", "Tamam");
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
