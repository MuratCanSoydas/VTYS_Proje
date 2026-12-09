using System;
using System.Windows.Forms;
using Npgsql;

namespace VTYSKargoApp
{
    public partial class MusteriEkleFormu : Form
    {
        public MusteriEkleFormu()
        {
            InitializeComponent();
        }

        private void MusteriEkleFormu_Load(object sender, EventArgs e)
        {
            rdoBireysel.Checked = true;
            TurDegisti(null, null);
        }

        private void TurDegisti(object sender, EventArgs e)
        {
            txtTcKimlik.Enabled = rdoBireysel.Checked;
            txtVergiNo.Enabled = !rdoBireysel.Checked;
            txtSirketAdi.Enabled = !rdoBireysel.Checked;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim().Length == 0 || txtSoyad.Text.Trim().Length == 0 ||
                txtTelefon.Text.Trim().Length == 0 || txtEposta.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ad, soyad, telefon ve e-posta zorunludur.", "Bilgi");
                return;
            }
            if (rdoBireysel.Checked && txtTcKimlik.Text.Trim().Length != 11)
            {
                MessageBox.Show("T.C. kimlik numarası 11 haneli olmalıdır.", "Bilgi");
                return;
            }
            if (!rdoBireysel.Checked &&
                (txtVergiNo.Text.Trim().Length == 0 || txtSirketAdi.Text.Trim().Length == 0))
            {
                MessageBox.Show("Vergi numarası ve şirket adı zorunludur.", "Bilgi");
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
                        "INSERT INTO musteri (kisi_id, musteri_turu) VALUES (@kisi, @tur::tur_musteri);",
                        baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kisi", kisiId);
                        komut.Parameters.AddWithValue("@tur", rdoBireysel.Checked ? "bireysel" : "kurumsal");
                        komut.ExecuteNonQuery();
                    }

                    if (rdoBireysel.Checked)
                    {
                        using (NpgsqlCommand komut = new NpgsqlCommand(
                            "INSERT INTO bireysel_musteri (kisi_id, tc_kimlik_no) VALUES (@kisi, @tc);",
                            baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@kisi", kisiId);
                            komut.Parameters.AddWithValue("@tc", txtTcKimlik.Text.Trim());
                            komut.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (NpgsqlCommand komut = new NpgsqlCommand(
                            "INSERT INTO kurumsal_musteri (kisi_id, vergi_no, sirket_adi) " +
                            "VALUES (@kisi, @vergi, @sirket);", baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@kisi", kisiId);
                            komut.Parameters.AddWithValue("@vergi", txtVergiNo.Text.Trim());
                            komut.Parameters.AddWithValue("@sirket", txtSirketAdi.Text.Trim());
                            komut.ExecuteNonQuery();
                        }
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

                MessageBox.Show("Müşteri kaydedildi.", "Tamam");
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
