using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace VTYSKargoApp
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            try
            {
                CombolariDoldur();
                GonderileriYukle();
                MusterileriYukle();
                FaturalariYukle();
                FiloyuYukle();
                TalepleriYukle();
                durumYazisi.Text = "Bağlantı: " + Veritabani.Kullanici + "@" + Veritabani.Sunucu +
                                   " / " + Veritabani.VeritabaniAdi + " (şema: " + Veritabani.Sema + ")";
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void HataGoster(Exception hata)
        {
            MessageBox.Show(hata.Message, "Veritabanı uyarısı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ComboDoldur(ComboBox kutu, DataTable tablo, string gosterilenKolon, string degerKolon)
        {
            kutu.DataSource = tablo;
            kutu.DisplayMember = gosterilenKolon;
            kutu.ValueMember = degerKolon;
            kutu.SelectedIndex = tablo.Rows.Count > 0 ? 0 : -1;
        }

        private long SeciliId(DataGridView izgara, string kolonAdi)
        {
            DataGridViewRow satir = izgara.SelectedRows.Count > 0 ? izgara.SelectedRows[0] : izgara.CurrentRow;
            if (satir == null)
                return -1;
            object deger = satir.Cells[kolonAdi].Value;
            if (deger == null || deger == DBNull.Value)
                return -1;
            return Convert.ToInt64(deger);
        }

        private void SatirSec(DataGridView izgara, string kolonAdi, long hedefId)
        {
            foreach (DataGridViewRow satir in izgara.Rows)
            {
                object deger = satir.Cells[kolonAdi].Value;
                if (deger != null && deger != DBNull.Value && Convert.ToInt64(deger) == hedefId)
                {
                    izgara.ClearSelection();
                    satir.Selected = true;
                    izgara.CurrentCell = satir.Cells[0];
                    break;
                }
            }
        }

        private void CombolariDoldur()
        {
            DataTable durumlar = Veritabani.Sorgula(
                "SELECT durum_adi FROM gonderi_durum_turu ORDER BY akis_sirasi;");
            ComboDoldur(cmbDurum, durumlar, "durum_adi", "durum_adi");

            DataTable subeler = Veritabani.Sorgula(
                "SELECT sube_id, sube_adi FROM sube WHERE aktif_mi ORDER BY sube_adi;");
            ComboDoldur(cmbSube, subeler, "sube_adi", "sube_id");

            PersonelCombosunuDoldur();
            KuryeCombosunuDoldur();

            cmbSeferDurumu.Items.Clear();
            cmbSeferDurumu.Items.Add("planlandi");
            cmbSeferDurumu.Items.Add("yolda");
            cmbSeferDurumu.Items.Add("tamamlandi");
            cmbSeferDurumu.Items.Add("iptal");
            cmbSeferDurumu.SelectedIndex = 0;

            cmbOdemeYontemi.Items.Clear();
            cmbOdemeYontemi.Items.Add("nakit");
            cmbOdemeYontemi.Items.Add("kredi_karti");
            cmbOdemeYontemi.Items.Add("havale_eft");
            cmbOdemeYontemi.SelectedIndex = 0;

            cmbTalepTuru.Items.Clear();
            cmbTalepTuru.Items.Add("sikayet");
            cmbTalepTuru.Items.Add("iade");
            cmbTalepTuru.SelectedIndex = 0;

            cmbTalepDurumu.Items.Clear();
            cmbTalepDurumu.Items.Add("acik");
            cmbTalepDurumu.Items.Add("inceleniyor");
            cmbTalepDurumu.Items.Add("cozuldu");
            cmbTalepDurumu.Items.Add("reddedildi");
            cmbTalepDurumu.SelectedIndex = 0;

            TalepCombolariniDoldur();
        }

        private void PersonelCombosunuDoldur()
        {
            DataTable personeller = Veritabani.Sorgula(
                "SELECT p.kisi_id, k.ad || ' ' || k.soyad || ' (' || p.sicil_no || ')' AS personel_adi " +
                "FROM personel p JOIN kisi k ON k.kisi_id = p.kisi_id ORDER BY k.ad;");
            ComboDoldur(cmbPersonel, personeller, "personel_adi", "kisi_id");
        }

        private void KuryeCombosunuDoldur()
        {
            DataTable kuryeler = Veritabani.Sorgula(
                "SELECT ku.kisi_id, k.ad || ' ' || k.soyad AS kurye_adi " +
                "FROM kurye ku JOIN kisi k ON k.kisi_id = ku.kisi_id " +
                "WHERE ku.aktif_mi ORDER BY k.ad;");
            ComboDoldur(cmbKurye, kuryeler, "kurye_adi", "kisi_id");
        }

        private void TalepCombolariniDoldur()
        {
            DataTable gonderiler = Veritabani.Sorgula(
                "SELECT gonderi_id, takip_numarasi FROM gonderi ORDER BY takip_numarasi;");
            ComboDoldur(cmbTalepGonderi, gonderiler, "takip_numarasi", "gonderi_id");

            DataTable musteriler = Veritabani.Sorgula(
                "SELECT m.kisi_id, k.ad || ' ' || k.soyad AS musteri_adi " +
                "FROM musteri m JOIN kisi k ON k.kisi_id = m.kisi_id ORDER BY k.ad;");
            ComboDoldur(cmbTalepMusteri, musteriler, "musteri_adi", "kisi_id");
        }

        private void GonderileriYukle(string arama = null)
        {
            string sql =
                "SELECT g.gonderi_id, g.takip_numarasi, " +
                "       gk.ad || ' ' || gk.soyad AS gonderici, " +
                "       ak.ad || ' ' || ak.soyad AS alici, " +
                "       cs.sube_adi AS cikis_subesi, vs.sube_adi AS varis_subesi, " +
                "       h.hizmet_adi, d.durum_adi AS guncel_durum, " +
                "       g.toplam_ucret, g.odeme_sorumlulugu, g.tahmini_teslim_tarihi " +
                "FROM gonderi g " +
                "JOIN kisi gk ON gk.kisi_id = g.gonderici_musteri_id " +
                "JOIN kisi ak ON ak.kisi_id = g.alici_musteri_id " +
                "JOIN sube cs ON cs.sube_id = g.cikis_sube_id " +
                "JOIN sube vs ON vs.sube_id = g.varis_sube_id " +
                "JOIN hizmet_turu h ON h.hizmet_turu_id = g.hizmet_turu_id " +
                "LEFT JOIN gonderi_durum_turu d ON d.durum_turu_id = g.guncel_durum_turu_id ";

            if (!string.IsNullOrWhiteSpace(arama))
            {
                sql +=
                    "WHERE g.takip_numarasi ILIKE @ara " +
                    "   OR (gk.ad || ' ' || gk.soyad) ILIKE @ara " +
                    "   OR (ak.ad || ' ' || ak.soyad) ILIKE @ara " +
                    "   OR COALESCE(d.durum_adi, '') ILIKE @ara " +
                    "ORDER BY g.gonderi_id;";

                dgvGonderiler.DataSource = Veritabani.Sorgula(sql, Veritabani.P("@ara", "%" + arama.Trim() + "%"));
            }
            else
            {
                sql += "ORDER BY g.gonderi_id;";
                dgvGonderiler.DataSource = Veritabani.Sorgula(sql);
            }

            GonderiDetayiniYukle();
        }

        private void GonderiDetayiniYukle()
        {
            long gonderiId = SeciliId(dgvGonderiler, "gonderi_id");
            if (gonderiId < 0)
            {
                dgvPaketler.DataSource = null;
                dgvHareketler.DataSource = null;
                return;
            }

            dgvPaketler.DataSource = Veritabani.Sorgula(
                "SELECT paket_id, en_cm, boy_cm, yukseklik_cm, gercek_agirlik_kg, " +
                "       hesaplanan_desi, icerik_aciklamasi " +
                "FROM paket WHERE gonderi_id = @gonderi ORDER BY paket_id;",
                Veritabani.P("@gonderi", gonderiId));

            dgvHareketler.DataSource = Veritabani.Sorgula(
                "SELECT gh.hareket_id, d.durum_adi, gh.islem_zamani, s.sube_adi, " +
                "       k.ad || ' ' || k.soyad AS personel, gh.aciklama " +
                "FROM gonderi_hareketi gh " +
                "JOIN gonderi_durum_turu d ON d.durum_turu_id = gh.durum_turu_id " +
                "JOIN sube s ON s.sube_id = gh.sube_id " +
                "JOIN kisi k ON k.kisi_id = gh.islemi_yapan_personel_id " +
                "WHERE gh.gonderi_id = @gonderi ORDER BY gh.islem_zamani, gh.hareket_id;",
                Veritabani.P("@gonderi", gonderiId));
        }

        private void dgvGonderiler_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                GonderiDetayiniYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnGonderiYenile_Click(object sender, EventArgs e)
        {
            try
            {
                GonderileriYukle(txtGonderiAra.Text);
                TalepCombolariniDoldur();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnGonderiAra_Click(object sender, EventArgs e)
        {
            try
            {
                GonderileriYukle(txtGonderiAra.Text);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void txtGonderiAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnGonderiAra_Click(sender, EventArgs.Empty);
            }
        }

        private void btnGonderiTemizle_Click(object sender, EventArgs e)
        {
            txtGonderiAra.Clear();
            try
            {
                GonderileriYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnGonderiSil_Click(object sender, EventArgs e)
        {
            long gonderiId = SeciliId(dgvGonderiler, "gonderi_id");
            if (gonderiId < 0)
            {
                MessageBox.Show("Önce listeden bir gönderi seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili gönderi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM gonderi WHERE gonderi_id = @gonderi;",
                    Veritabani.P("@gonderi", gonderiId));

                GonderileriYukle(txtGonderiAra.Text);
                FaturalariYukle();
                TalepCombolariniDoldur();
                MessageBox.Show("Gönderi silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnYeniGonderi_Click(object sender, EventArgs e)
        {
            using (YeniGonderiFormu form = new YeniGonderiFormu())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        txtGonderiAra.Clear();
                        GonderileriYukle();
                        FaturalariYukle();
                        TalepCombolariniDoldur();
                    }
                    catch (Exception hata)
                    {
                        HataGoster(hata);
                    }
                }
            }
        }

        private void btnHareketEkle_Click(object sender, EventArgs e)
        {
            long gonderiId = SeciliId(dgvGonderiler, "gonderi_id");
            if (gonderiId < 0)
            {
                MessageBox.Show("Önce listeden bir gönderi seçin.", "Bilgi");
                return;
            }
            if (cmbDurum.SelectedIndex < 0 || cmbSube.SelectedIndex < 0 || cmbPersonel.SelectedIndex < 0)
            {
                MessageBox.Show("Durum, şube ve personel seçimi zorunludur.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir(
                    "CALL gonderi_hareketi_ekle(@gonderi, @durum, @sube, @personel, @aciklama);",
                    Veritabani.P("@gonderi", gonderiId),
                    Veritabani.P("@durum", cmbDurum.Text),
                    Veritabani.P("@sube", Convert.ToInt64(cmbSube.SelectedValue)),
                    Veritabani.P("@personel", Convert.ToInt64(cmbPersonel.SelectedValue)),
                    Veritabani.PMetin("@aciklama", txtAciklama.Text.Trim()));

                txtAciklama.Clear();
                GonderileriYukle(txtGonderiAra.Text);
                MessageBox.Show("Hareket eklendi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnKuryeAta_Click(object sender, EventArgs e)
        {
            long gonderiId = SeciliId(dgvGonderiler, "gonderi_id");
            if (gonderiId < 0)
            {
                MessageBox.Show("Önce listeden bir gönderi seçin.", "Bilgi");
                return;
            }
            if (cmbKurye.SelectedIndex < 0)
            {
                MessageBox.Show("Aktif bir kurye seçin.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir("CALL dagitim_gorevi_ata(@gonderi, @kurye);",
                    Veritabani.P("@gonderi", gonderiId),
                    Veritabani.P("@kurye", Convert.ToInt64(cmbKurye.SelectedValue)));

                FiloyuYukle();
                MessageBox.Show("Dağıtım görevi oluşturuldu.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnFaturaOlustur_Click(object sender, EventArgs e)
        {
            long gonderiId = SeciliId(dgvGonderiler, "gonderi_id");
            if (gonderiId < 0)
            {
                MessageBox.Show("Önce listeden bir gönderi seçin.", "Bilgi");
                return;
            }
            if (txtFaturaNo.Text.Trim().Length == 0)
            {
                MessageBox.Show("Fatura numarası girin.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir("CALL fatura_olustur(@gonderi, @faturaNo, @kdv);",
                    Veritabani.P("@gonderi", gonderiId),
                    Veritabani.P("@faturaNo", txtFaturaNo.Text.Trim()),
                    Veritabani.P("@kdv", numKdv.Value));

                txtFaturaNo.Clear();
                FaturalariYukle();
                MessageBox.Show("Fatura oluşturuldu.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void MusterileriYukle(string arama = null)
        {
            string sql =
                "SELECT k.kisi_id, k.ad, k.soyad, k.telefon, k.e_posta, " +
                "       m.musteri_turu, b.tc_kimlik_no, ku.vergi_no, ku.sirket_adi, k.kayit_tarihi " +
                "FROM musteri m " +
                "JOIN kisi k ON k.kisi_id = m.kisi_id " +
                "LEFT JOIN bireysel_musteri b ON b.kisi_id = m.kisi_id " +
                "LEFT JOIN kurumsal_musteri ku ON ku.kisi_id = m.kisi_id ";

            if (!string.IsNullOrWhiteSpace(arama))
            {
                sql +=
                    "WHERE (k.ad || ' ' || k.soyad) ILIKE @ara " +
                    "   OR k.telefon ILIKE @ara " +
                    "   OR k.e_posta ILIKE @ara " +
                    "   OR COALESCE(ku.sirket_adi, '') ILIKE @ara " +
                    "ORDER BY k.kisi_id;";

                dgvMusteriler.DataSource = Veritabani.Sorgula(sql, Veritabani.P("@ara", "%" + arama.Trim() + "%"));
            }
            else
            {
                sql += "ORDER BY k.kisi_id;";
                dgvMusteriler.DataSource = Veritabani.Sorgula(sql);
            }

            MusteriAdreslerinYukle();
        }

        private void MusteriAdreslerinYukle()
        {
            long kisiId = SeciliId(dgvMusteriler, "kisi_id");
            if (kisiId < 0)
            {
                dgvAdresler.DataSource = null;
                return;
            }

            dgvAdresler.DataSource = Veritabani.Sorgula(
                "SELECT adres_id, adres_basligi, il, ilce, acik_adres, posta_kodu " +
                "FROM kisi_adresi WHERE kisi_id = @kisi ORDER BY adres_id;",
                Veritabani.P("@kisi", kisiId));
        }

        private void dgvMusteriler_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                MusteriAdreslerinYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnMusteriYenile_Click(object sender, EventArgs e)
        {
            try
            {
                MusterileriYukle(txtMusteriAra.Text);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            try
            {
                MusterileriYukle(txtMusteriAra.Text);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void txtMusteriAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnMusteriAra_Click(sender, EventArgs.Empty);
            }
        }

        private void btnMusteriTemizle_Click(object sender, EventArgs e)
        {
            txtMusteriAra.Clear();
            try
            {
                MusterileriYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            long kisiId = SeciliId(dgvMusteriler, "kisi_id");
            if (kisiId < 0)
            {
                MessageBox.Show("Önce listeden bir müşteri seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili müşteri silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM kisi WHERE kisi_id = @kisi;",
                    Veritabani.P("@kisi", kisiId));

                MusterileriYukle(txtMusteriAra.Text);
                TalepCombolariniDoldur();
                MessageBox.Show("Müşteri silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnYeniMusteri_Click(object sender, EventArgs e)
        {
            using (MusteriEkleFormu form = new MusteriEkleFormu())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        txtMusteriAra.Clear();
                        MusterileriYukle();
                        TalepCombolariniDoldur();
                    }
                    catch (Exception hata)
                    {
                        HataGoster(hata);
                    }
                }
            }
        }

        private void FaturalariYukle()
        {
            dgvFaturalar.DataSource = Veritabani.Sorgula(
                "SELECT o.gonderi_id, o.takip_numarasi, o.toplam_ucret, o.fatura_numarasi, " +
                "       o.ara_toplam, o.kdv_tutari, o.genel_toplam, o.fatura_durumu, o.onayli_tahsilat, " +
                "       f.fatura_id " +
                "FROM gonderi_fatura_ozeti o " +
                "LEFT JOIN fatura f ON f.gonderi_id = o.gonderi_id " +
                "ORDER BY o.gonderi_id;");

            OdemeleriYukle();
        }

        private void OdemeleriYukle()
        {
            long faturaId = SeciliId(dgvFaturalar, "fatura_id");
            if (faturaId < 0)
            {
                dgvOdemeler.DataSource = null;
                return;
            }

            dgvOdemeler.DataSource = Veritabani.Sorgula(
                "SELECT odeme_id, tutar, odeme_zamani, odeme_yontemi, onaylandi_mi " +
                "FROM odeme WHERE fatura_id = @fatura ORDER BY odeme_id;",
                Veritabani.P("@fatura", faturaId));
        }

        private void dgvFaturalar_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                OdemeleriYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnFaturaYenile_Click(object sender, EventArgs e)
        {
            try
            {
                FaturalariYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnOdemeEkle_Click(object sender, EventArgs e)
        {
            long faturaId = SeciliId(dgvFaturalar, "fatura_id");
            if (faturaId < 0)
            {
                MessageBox.Show("Önce faturası kesilmiş bir satır seçin.", "Bilgi");
                return;
            }

            decimal tutar;
            if (!decimal.TryParse(txtTutar.Text.Trim().Replace(".", ","), NumberStyles.Number,
                    new CultureInfo("tr-TR"), out tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli ve pozitif bir tutar girin.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir(
                    "CALL odeme_ekle(@fatura, @tutar, @yontem::odeme_yontemi_turu, @onay);",
                    Veritabani.P("@fatura", faturaId),
                    Veritabani.P("@tutar", tutar),
                    Veritabani.P("@yontem", cmbOdemeYontemi.Text),
                    Veritabani.P("@onay", chkOnay.Checked));

                txtTutar.Clear();
                chkOnay.Checked = false;
                FaturalariYukle();
                MessageBox.Show("Ödeme kaydedildi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnOdemeSil_Click(object sender, EventArgs e)
        {
            long odemeId = SeciliId(dgvOdemeler, "odeme_id");
            if (odemeId < 0)
            {
                MessageBox.Show("Önce silinecek bir ödeme seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili ödeme silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM odeme WHERE odeme_id = @odeme;",
                    Veritabani.P("@odeme", odemeId));

                FaturalariYukle();
                MessageBox.Show("Ödeme silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void FiloyuYukle(string kuryeArama = null)
        {
            string kuryeSql =
                "SELECT ku.kisi_id, k.ad, k.soyad, ku.ehliyet_sinifi, ku.aktif_mi, " +
                "       s.sube_adi, p.sicil_no, " +
                "       (SELECT count(*) FROM dagitim_gorevi dg " +
                "         WHERE dg.kurye_id = ku.kisi_id " +
                "           AND dg.gorev_durumu IN ('atandi','dagitimda')) AS acik_gorev " +
                "FROM kurye ku " +
                "JOIN personel p ON p.kisi_id = ku.kisi_id " +
                "JOIN kisi k ON k.kisi_id = ku.kisi_id " +
                "JOIN sube s ON s.sube_id = p.sube_id ";

            if (!string.IsNullOrWhiteSpace(kuryeArama))
            {
                kuryeSql +=
                    "WHERE (k.ad || ' ' || k.soyad) ILIKE @ara " +
                    "   OR p.sicil_no ILIKE @ara " +
                    "   OR s.sube_adi ILIKE @ara " +
                    "ORDER BY ku.kisi_id;";
                dgvKuryeler.DataSource = Veritabani.Sorgula(kuryeSql, Veritabani.P("@ara", "%" + kuryeArama.Trim() + "%"));
            }
            else
            {
                kuryeSql += "ORDER BY ku.kisi_id;";
                dgvKuryeler.DataSource = Veritabani.Sorgula(kuryeSql);
            }

            dgvSeferler.DataSource = Veritabani.Sorgula(
                "SELECT se.sefer_id, a.plaka, a.marka_model, " +
                "       k.ad || ' ' || k.soyad AS kurye, " +
                "       cs.sube_adi AS cikis_subesi, vs.sube_adi AS varis_subesi, " +
                "       se.kalkis_zamani, se.varis_zamani, se.sefer_durumu, " +
                "       (SELECT count(*) FROM sefer_gonderi sg WHERE sg.sefer_id = se.sefer_id) AS gonderi_sayisi " +
                "FROM sefer se " +
                "JOIN arac a ON a.arac_id = se.arac_id " +
                "JOIN kisi k ON k.kisi_id = se.kurye_id " +
                "JOIN sube cs ON cs.sube_id = se.cikis_sube_id " +
                "JOIN sube vs ON vs.sube_id = se.varis_sube_id " +
                "ORDER BY se.sefer_id;");
        }

        private void btnFiloYenile_Click(object sender, EventArgs e)
        {
            try
            {
                FiloyuYukle(txtKuryeAra.Text);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnKuryeAra_Click(object sender, EventArgs e)
        {
            try
            {
                FiloyuYukle(txtKuryeAra.Text);
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void txtKuryeAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnKuryeAra_Click(sender, EventArgs.Empty);
            }
        }

        private void btnKuryeTemizle_Click(object sender, EventArgs e)
        {
            txtKuryeAra.Clear();
            try
            {
                FiloyuYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnYeniKurye_Click(object sender, EventArgs e)
        {
            using (KuryeEkleFormu form = new KuryeEkleFormu())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        txtKuryeAra.Clear();
                        FiloyuYukle();
                        KuryeCombosunuDoldur();
                        PersonelCombosunuDoldur();
                    }
                    catch (Exception hata)
                    {
                        HataGoster(hata);
                    }
                }
            }
        }

        private void btnKuryeSil_Click(object sender, EventArgs e)
        {
            long kuryeId = SeciliId(dgvKuryeler, "kisi_id");
            if (kuryeId < 0)
            {
                MessageBox.Show("Önce silinecek bir kurye seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili kurye silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM kisi WHERE kisi_id = @kisi;",
                    Veritabani.P("@kisi", kuryeId));

                FiloyuYukle(txtKuryeAra.Text);
                KuryeCombosunuDoldur();
                PersonelCombosunuDoldur();
                MessageBox.Show("Kurye silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnKuryeAktiflik_Click(object sender, EventArgs e)
        {
            long kuryeId = SeciliId(dgvKuryeler, "kisi_id");
            if (kuryeId < 0)
            {
                MessageBox.Show("Önce bir kurye seçin.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir("UPDATE kurye SET aktif_mi = NOT aktif_mi WHERE kisi_id = @kurye;",
                    Veritabani.P("@kurye", kuryeId));

                FiloyuYukle(txtKuryeAra.Text);
                SatirSec(dgvKuryeler, "kisi_id", kuryeId);
                KuryeCombosunuDoldur();
                MessageBox.Show("Kurye aktiflik durumu güncellendi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void dgvSeferler_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow satir = dgvSeferler.SelectedRows.Count > 0
                ? dgvSeferler.SelectedRows[0]
                : dgvSeferler.CurrentRow;
            if (satir == null)
                return;

            object durum = satir.Cells["sefer_durumu"].Value;
            if (durum != null && durum != DBNull.Value)
            {
                int indeks = cmbSeferDurumu.Items.IndexOf(durum.ToString());
                if (indeks >= 0)
                    cmbSeferDurumu.SelectedIndex = indeks;
            }
        }

        private void btnYeniSefer_Click(object sender, EventArgs e)
        {
            using (SeferEkleFormu form = new SeferEkleFormu())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        FiloyuYukle(txtKuryeAra.Text);
                    }
                    catch (Exception hata)
                    {
                        HataGoster(hata);
                    }
                }
            }
        }

        private void btnSeferDurumGuncelle_Click(object sender, EventArgs e)
        {
            long seferId = SeciliId(dgvSeferler, "sefer_id");
            if (seferId < 0)
            {
                MessageBox.Show("Önce bir sefer seçin.", "Bilgi");
                return;
            }
            if (cmbSeferDurumu.SelectedItem == null)
            {
                MessageBox.Show("Sefer durumunu seçin.", "Bilgi");
                return;
            }

            string yeniDurum = cmbSeferDurumu.SelectedItem.ToString();

            try
            {
                Veritabani.Calistir(
                    "UPDATE sefer SET sefer_durumu = @durum::sefer_durumu_turu, " +
                    "    varis_zamani = CASE WHEN @durum = 'tamamlandi' AND varis_zamani IS NULL " +
                    "                        THEN GREATEST(kalkis_zamani, now()) ELSE varis_zamani END " +
                    "WHERE sefer_id = @sefer;",
                    Veritabani.P("@durum", yeniDurum),
                    Veritabani.P("@sefer", seferId));

                FiloyuYukle(txtKuryeAra.Text);
                SatirSec(dgvSeferler, "sefer_id", seferId);
                MessageBox.Show("Sefer durumu güncellendi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnSeferSil_Click(object sender, EventArgs e)
        {
            long seferId = SeciliId(dgvSeferler, "sefer_id");
            if (seferId < 0)
            {
                MessageBox.Show("Önce silinecek bir sefer seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili sefer silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM sefer WHERE sefer_id = @sefer;",
                    Veritabani.P("@sefer", seferId));

                FiloyuYukle(txtKuryeAra.Text);
                MessageBox.Show("Sefer silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void TalepleriYukle()
        {
            dgvTalepler.DataSource = Veritabani.Sorgula(
                "SELECT t.talep_id, g.takip_numarasi, " +
                "       k.ad || ' ' || k.soyad AS musteri, " +
                "       t.talep_turu, t.aciklama, t.acilis_zamani, t.talep_durumu " +
                "FROM musteri_talebi t " +
                "JOIN gonderi g ON g.gonderi_id = t.gonderi_id " +
                "JOIN kisi k ON k.kisi_id = t.musteri_id " +
                "ORDER BY t.talep_id;");
        }

        private void dgvTalepler_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow satir = dgvTalepler.SelectedRows.Count > 0
                ? dgvTalepler.SelectedRows[0]
                : dgvTalepler.CurrentRow;
            if (satir == null)
                return;

            object durum = satir.Cells["talep_durumu"].Value;
            if (durum != null && durum != DBNull.Value)
            {
                int indeks = cmbTalepDurumu.Items.IndexOf(durum.ToString());
                if (indeks >= 0)
                    cmbTalepDurumu.SelectedIndex = indeks;
            }
        }

        private void btnTalepYenile_Click(object sender, EventArgs e)
        {
            try
            {
                TalepleriYukle();
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnTalepEkle_Click(object sender, EventArgs e)
        {
            if (cmbTalepGonderi.SelectedIndex < 0 || cmbTalepMusteri.SelectedIndex < 0)
            {
                MessageBox.Show("Gönderi ve müşteri seçimi zorunludur.", "Bilgi");
                return;
            }
            if (txtTalepAciklama.Text.Trim().Length == 0)
            {
                MessageBox.Show("Açıklama girin.", "Bilgi");
                return;
            }

            try
            {
                Veritabani.Calistir(
                    "INSERT INTO musteri_talebi (gonderi_id, musteri_id, talep_turu, aciklama) " +
                    "VALUES (@gonderi, @musteri, @tur::talep_turu_enum, @aciklama);",
                    Veritabani.P("@gonderi", Convert.ToInt64(cmbTalepGonderi.SelectedValue)),
                    Veritabani.P("@musteri", Convert.ToInt64(cmbTalepMusteri.SelectedValue)),
                    Veritabani.P("@tur", cmbTalepTuru.Text),
                    Veritabani.P("@aciklama", txtTalepAciklama.Text.Trim()));

                txtTalepAciklama.Clear();
                TalepleriYukle();
                MessageBox.Show("Talep kaydedildi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnTalepDurumGuncelle_Click(object sender, EventArgs e)
        {
            long talepId = SeciliId(dgvTalepler, "talep_id");
            if (talepId < 0)
            {
                MessageBox.Show("Önce bir talep seçin.", "Bilgi");
                return;
            }
            if (cmbTalepDurumu.SelectedItem == null)
            {
                MessageBox.Show("Yeni talep durumunu seçin.", "Bilgi");
                return;
            }

            string yeniDurum = cmbTalepDurumu.SelectedItem.ToString();
            string yeniAciklama = txtTalepAciklama.Text.Trim();

            try
            {
                int etkilenen;
                if (yeniAciklama.Length > 0)
                {
                    etkilenen = Veritabani.Calistir(
                        "UPDATE musteri_talebi SET talep_durumu = @durum::talep_durumu_turu, aciklama = @aciklama WHERE talep_id = @talep;",
                        Veritabani.P("@durum", yeniDurum),
                        Veritabani.P("@aciklama", yeniAciklama),
                        Veritabani.P("@talep", talepId));
                    txtTalepAciklama.Clear();
                }
                else
                {
                    etkilenen = Veritabani.Calistir(
                        "UPDATE musteri_talebi SET talep_durumu = @durum::talep_durumu_turu WHERE talep_id = @talep;",
                        Veritabani.P("@durum", yeniDurum),
                        Veritabani.P("@talep", talepId));
                }

                if (etkilenen == 0)
                {
                    MessageBox.Show("Güncellenecek talep kaydı bulunamadı.", "Bilgi");
                    return;
                }

                TalepleriYukle();
                SatirSec(dgvTalepler, "talep_id", talepId);
                MessageBox.Show("Talep güncellendi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }

        private void btnTalepSil_Click(object sender, EventArgs e)
        {
            long talepId = SeciliId(dgvTalepler, "talep_id");
            if (talepId < 0)
            {
                MessageBox.Show("Önce silinecek bir talep seçin.", "Bilgi");
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili talep silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
                return;

            try
            {
                Veritabani.Calistir("DELETE FROM musteri_talebi WHERE talep_id = @talep;",
                    Veritabani.P("@talep", talepId));

                TalepleriYukle();
                MessageBox.Show("Talep silindi.", "Tamam");
            }
            catch (Exception hata)
            {
                HataGoster(hata);
            }
        }
    }
}
