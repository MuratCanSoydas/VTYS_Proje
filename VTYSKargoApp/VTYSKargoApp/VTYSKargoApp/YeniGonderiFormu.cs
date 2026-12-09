using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace VTYSKargoApp
{
    public partial class YeniGonderiFormu : Form
    {
        public YeniGonderiFormu()
        {
            InitializeComponent();
        }

        private void YeniGonderiFormu_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable musteriler = Veritabani.Sorgula(
                    "SELECT m.kisi_id, k.ad || ' ' || k.soyad AS musteri_adi " +
                    "FROM musteri m JOIN kisi k ON k.kisi_id = m.kisi_id ORDER BY k.ad;");
                DataTable musteriler2 = musteriler.Copy();

                cmbGonderici.DisplayMember = "musteri_adi";
                cmbGonderici.ValueMember = "kisi_id";
                cmbGonderici.DataSource = musteriler;

                cmbAlici.DisplayMember = "musteri_adi";
                cmbAlici.ValueMember = "kisi_id";
                cmbAlici.DataSource = musteriler2;

                DataTable subeler = Veritabani.Sorgula(
                    "SELECT sube_id, sube_adi FROM sube WHERE aktif_mi ORDER BY sube_adi;");
                DataTable subeler2 = subeler.Copy();

                cmbCikisSube.DisplayMember = "sube_adi";
                cmbCikisSube.ValueMember = "sube_id";
                cmbCikisSube.DataSource = subeler;

                cmbVarisSube.DisplayMember = "sube_adi";
                cmbVarisSube.ValueMember = "sube_id";
                cmbVarisSube.DataSource = subeler2;

                DataTable hizmetler = Veritabani.Sorgula(
                    "SELECT hizmet_turu_id, hizmet_adi || ' (taban: ' || taban_ucret || " +
                    " ' / birim: ' || birim_fiyat || ')' AS hizmet FROM hizmet_turu ORDER BY hizmet_adi;");
                cmbHizmetTuru.DisplayMember = "hizmet";
                cmbHizmetTuru.ValueMember = "hizmet_turu_id";
                cmbHizmetTuru.DataSource = hizmetler;

                DataTable personeller = Veritabani.Sorgula(
                    "SELECT p.kisi_id, k.ad || ' ' || k.soyad || ' (' || p.sicil_no || ')' AS personel_adi " +
                    "FROM personel p JOIN kisi k ON k.kisi_id = p.kisi_id ORDER BY k.ad;");
                cmbKabulPersonel.DisplayMember = "personel_adi";
                cmbKabulPersonel.ValueMember = "kisi_id";
                cmbKabulPersonel.DataSource = personeller;

                cmbOdemeSorumlulugu.Items.Clear();
                cmbOdemeSorumlulugu.Items.Add("gonderici");
                cmbOdemeSorumlulugu.Items.Add("alici");
                cmbOdemeSorumlulugu.SelectedIndex = 0;

                dtpTeslimTarihi.Value = DateTime.Today.AddDays(3);

                AliciAdreslerinYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbAlici_SelectedIndexChanged(object sender, EventArgs e)
        {
            AliciAdreslerinYukle();
        }

        private void AliciAdreslerinYukle()
        {
            if (cmbAlici.SelectedValue == null || cmbAlici.SelectedValue is DataRowView)
                return;

            try
            {
                DataTable adresler = Veritabani.Sorgula(
                    "SELECT adres_id, adres_basligi || ' - ' || il || ' / ' || ilce || ' - ' || acik_adres AS adres " +
                    "FROM kisi_adresi WHERE kisi_id = @kisi ORDER BY adres_id;",
                    Veritabani.P("@kisi", Convert.ToInt64(cmbAlici.SelectedValue)));

                cmbTeslimatAdresi.DisplayMember = "adres";
                cmbTeslimatAdresi.ValueMember = "adres_id";
                cmbTeslimatAdresi.DataSource = adresler;
            }
            catch (Exception hata)
            {
                MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbGonderici.SelectedValue == null || cmbAlici.SelectedValue == null ||
                cmbTeslimatAdresi.SelectedValue == null || cmbCikisSube.SelectedValue == null ||
                cmbVarisSube.SelectedValue == null || cmbHizmetTuru.SelectedValue == null ||
                cmbKabulPersonel.SelectedValue == null)
            {
                MessageBox.Show("Bütün seçimleri yapın.", "Bilgi");
                return;
            }
            if (txtTakipNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Takip numarası girin.", "Bilgi");
                return;
            }
            if (txtIcerik.Text.Trim().Length == 0)
            {
                MessageBox.Show("Paket içerik açıklaması girin.", "Bilgi");
                return;
            }
            if (Convert.ToInt64(cmbGonderici.SelectedValue) == Convert.ToInt64(cmbAlici.SelectedValue))
            {
                MessageBox.Show("Gönderici ve alıcı aynı müşteri olamaz.", "Bilgi");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti = Veritabani.Ac())
                using (NpgsqlTransaction islem = baglanti.BeginTransaction())
                {
                    long gonderiId;

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO gonderi (takip_numarasi, tahmini_teslim_tarihi, odeme_sorumlulugu, " +
                        "   gonderici_musteri_id, alici_musteri_id, cikis_sube_id, varis_sube_id, " +
                        "   teslimat_adresi_id, hizmet_turu_id) " +
                        "VALUES (@takip, @teslim, @odeme::odeme_sorumluluk_turu, @gonderici, @alici, " +
                        "   @cikis, @varis, @adres, @hizmet) RETURNING gonderi_id;", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@takip", txtTakipNo.Text.Trim());
                        komut.Parameters.AddWithValue("@teslim", DateOnly.FromDateTime(dtpTeslimTarihi.Value));
                        komut.Parameters.AddWithValue("@odeme", cmbOdemeSorumlulugu.Text);
                        komut.Parameters.AddWithValue("@gonderici", Convert.ToInt64(cmbGonderici.SelectedValue));
                        komut.Parameters.AddWithValue("@alici", Convert.ToInt64(cmbAlici.SelectedValue));
                        komut.Parameters.AddWithValue("@cikis", Convert.ToInt64(cmbCikisSube.SelectedValue));
                        komut.Parameters.AddWithValue("@varis", Convert.ToInt64(cmbVarisSube.SelectedValue));
                        komut.Parameters.AddWithValue("@adres", Convert.ToInt64(cmbTeslimatAdresi.SelectedValue));
                        komut.Parameters.AddWithValue("@hizmet", Convert.ToInt64(cmbHizmetTuru.SelectedValue));
                        gonderiId = Convert.ToInt64(komut.ExecuteScalar());
                    }

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "INSERT INTO paket (gonderi_id, en_cm, boy_cm, yukseklik_cm, gercek_agirlik_kg, icerik_aciklamasi) " +
                        "VALUES (@gonderi, @en, @boy, @yukseklik, @agirlik, @icerik);", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@gonderi", gonderiId);
                        komut.Parameters.AddWithValue("@en", numEn.Value);
                        komut.Parameters.AddWithValue("@boy", numBoy.Value);
                        komut.Parameters.AddWithValue("@yukseklik", numYukseklik.Value);
                        komut.Parameters.AddWithValue("@agirlik", numAgirlik.Value);
                        komut.Parameters.AddWithValue("@icerik", txtIcerik.Text.Trim());
                        komut.ExecuteNonQuery();
                    }

                    using (NpgsqlCommand komut = new NpgsqlCommand(
                        "CALL gonderi_hareketi_ekle(@gonderi, 'Kabul Edildi', @sube, @personel, @aciklama);",
                        baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@gonderi", gonderiId);
                        komut.Parameters.AddWithValue("@sube", Convert.ToInt64(cmbCikisSube.SelectedValue));
                        komut.Parameters.AddWithValue("@personel", Convert.ToInt64(cmbKabulPersonel.SelectedValue));
                        komut.Parameters.AddWithValue("@aciklama", "Gönderi şubede kabul edildi");
                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                }

                MessageBox.Show("Gönderi oluşturuldu.", "Tamam");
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
