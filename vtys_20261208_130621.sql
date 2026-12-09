--
-- Nakliye ve Kargo Yönetim Sistemi - PostgreSQL Veritabanı Şeması (vtys)
--

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SET search_path = vtys, public;
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: vtys; Type: SCHEMA; Schema: -; Owner: postgres
--

CREATE SCHEMA vtys;


ALTER SCHEMA vtys OWNER TO postgres;

--
-- Name: dagitim_gorevi_durum_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.dagitim_gorevi_durum_turu AS ENUM (
    'atandi',
    'dagitimda',
    'teslim_edildi',
    'basarisiz'
);


ALTER TYPE vtys.dagitim_gorevi_durum_turu OWNER TO postgres;

--
-- Name: fatura_durumu_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.fatura_durumu_turu AS ENUM (
    'odeme_bekliyor',
    'kismi_odendi',
    'odendi',
    'iptal'
);


ALTER TYPE vtys.fatura_durumu_turu OWNER TO postgres;

--
-- Name: odeme_sorumluluk_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.odeme_sorumluluk_turu AS ENUM (
    'gonderici',
    'alici'
);


ALTER TYPE vtys.odeme_sorumluluk_turu OWNER TO postgres;

--
-- Name: odeme_yontemi_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.odeme_yontemi_turu AS ENUM (
    'nakit',
    'kredi_karti',
    'havale_eft'
);


ALTER TYPE vtys.odeme_yontemi_turu OWNER TO postgres;

--
-- Name: sefer_durumu_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.sefer_durumu_turu AS ENUM (
    'planlandi',
    'yolda',
    'tamamlandi',
    'iptal'
);


ALTER TYPE vtys.sefer_durumu_turu OWNER TO postgres;

--
-- Name: talep_durumu_turu; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.talep_durumu_turu AS ENUM (
    'acik',
    'inceleniyor',
    'cozuldu',
    'reddedildi'
);


ALTER TYPE vtys.talep_durumu_turu OWNER TO postgres;

--
-- Name: talep_turu_enum; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.talep_turu_enum AS ENUM (
    'sikayet',
    'iade'
);


ALTER TYPE vtys.talep_turu_enum OWNER TO postgres;

--
-- Name: tur_musteri; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.tur_musteri AS ENUM (
    'bireysel',
    'kurumsal'
);


ALTER TYPE vtys.tur_musteri OWNER TO postgres;

--
-- Name: tur_personel; Type: TYPE; Schema: vtys; Owner: postgres
--

CREATE TYPE vtys.tur_personel AS ENUM (
    'sube_personeli',
    'kurye'
);


ALTER TYPE vtys.tur_personel OWNER TO postgres;

--
-- Name: dagitim_atamasini_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.dagitim_atamasini_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN IF NOT EXISTS(SELECT 1 FROM kurye WHERE kisi_id=NEW.kurye_id AND aktif_mi)
 THEN RAISE EXCEPTION 'Pasif kuryeye dağıtım görevi atanamaz'; END IF; RETURN NEW; END $$;


ALTER FUNCTION vtys.dagitim_atamasini_dogrula() OWNER TO postgres;

--
-- Name: dagitim_gorevi_ata(bigint, bigint); Type: PROCEDURE; Schema: vtys; Owner: postgres
--

CREATE PROCEDURE vtys.dagitim_gorevi_ata(IN p_gonderi_id bigint, IN p_kurye_id bigint)
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF NOT EXISTS(SELECT 1 FROM gonderi WHERE gonderi_id=p_gonderi_id) THEN RAISE EXCEPTION 'Gönderi bulunamadı'; END IF;
 IF NOT EXISTS(SELECT 1 FROM kurye WHERE kisi_id=p_kurye_id AND aktif_mi) THEN RAISE EXCEPTION 'Kurye aktif değil veya bulunamadı'; END IF;
 INSERT INTO dagitim_gorevi(gonderi_id,kurye_id) VALUES(p_gonderi_id,p_kurye_id);
END $$;


ALTER PROCEDURE vtys.dagitim_gorevi_ata(IN p_gonderi_id bigint, IN p_kurye_id bigint) OWNER TO postgres;

--
-- Name: fatura_odeme_durumunu_guncelle(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.fatura_odeme_durumunu_guncelle() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE fatura_kimligi bigint; fatura_genel_toplami numeric; odenen_toplam numeric;
BEGIN
 fatura_kimligi:=coalesce(NEW.fatura_id,OLD.fatura_id);
 SELECT genel_toplam INTO fatura_genel_toplami FROM fatura WHERE fatura_id=fatura_kimligi;
 SELECT coalesce(sum(tutar),0) INTO odenen_toplam FROM odeme WHERE fatura_id=fatura_kimligi AND onaylandi_mi;
 IF odenen_toplam>fatura_genel_toplami THEN RAISE EXCEPTION 'Onaylı ödemeler faturanın genel toplamını aşamaz'; END IF;
 UPDATE fatura SET fatura_durumu=CASE WHEN fatura_durumu='iptal' THEN 'iptal'::fatura_durumu_turu
  WHEN odenen_toplam>=fatura_genel_toplami THEN 'odendi'::fatura_durumu_turu WHEN odenen_toplam>0 THEN 'kismi_odendi'::fatura_durumu_turu ELSE 'odeme_bekliyor'::fatura_durumu_turu END
 WHERE fatura_id=fatura_kimligi;
 RETURN NULL;
END $$;


ALTER FUNCTION vtys.fatura_odeme_durumunu_guncelle() OWNER TO postgres;

--
-- Name: fatura_olustur(bigint, text, numeric); Type: PROCEDURE; Schema: vtys; Owner: postgres
--

CREATE PROCEDURE vtys.fatura_olustur(IN p_gonderi_id bigint, IN p_fatura_no text, IN p_kdv_orani numeric DEFAULT 0.20)
    LANGUAGE plpgsql
    AS $$
DECLARE hesaplanan_ucret numeric;
BEGIN
 IF p_kdv_orani<0 THEN RAISE EXCEPTION 'KDV oranı negatif olamaz'; END IF;
 SELECT toplam_ucret INTO hesaplanan_ucret FROM gonderi WHERE gonderi_id=p_gonderi_id FOR UPDATE;
 IF NOT FOUND THEN RAISE EXCEPTION 'Gönderi bulunamadı'; END IF;
 INSERT INTO fatura(gonderi_id,fatura_numarasi,ara_toplam,kdv_tutari)
 VALUES(p_gonderi_id,p_fatura_no,hesaplanan_ucret,round(hesaplanan_ucret*p_kdv_orani,2));
END $$;


ALTER PROCEDURE vtys.fatura_olustur(IN p_gonderi_id bigint, IN p_fatura_no text, IN p_kdv_orani numeric) OWNER TO postgres;

--
-- Name: fatura_tutarlarini_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.fatura_tutarlarini_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE gonderi_ucreti numeric;
BEGIN
 SELECT toplam_ucret INTO gonderi_ucreti FROM gonderi WHERE gonderi_id=NEW.gonderi_id;
 IF NEW.ara_toplam<>gonderi_ucreti THEN RAISE EXCEPTION 'Fatura ara toplamı gönderi ücretine eşit olmalıdır (%)',gonderi_ucreti; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.fatura_tutarlarini_dogrula() OWNER TO postgres;

--
-- Name: gonderi_alt_kayit_kontrolu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.gonderi_alt_kayit_kontrolu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE kayit_kimligi bigint;
BEGIN kayit_kimligi:=coalesce(NEW.gonderi_id,OLD.gonderi_id); PERFORM gonderi_alt_kayitlarini_dogrula(kayit_kimligi); RETURN NULL; END $$;


ALTER FUNCTION vtys.gonderi_alt_kayit_kontrolu() OWNER TO postgres;

--
-- Name: gonderi_alt_kayitlarini_dogrula(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.gonderi_alt_kayitlarini_dogrula(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF EXISTS(SELECT 1 FROM gonderi WHERE gonderi_id=p_id) THEN
  IF NOT EXISTS(SELECT 1 FROM paket WHERE gonderi_id=p_id) THEN RAISE EXCEPTION 'Gönderi % en az bir paket içermelidir',p_id; END IF;
  IF NOT EXISTS(SELECT 1 FROM gonderi_hareketi WHERE gonderi_id=p_id) THEN RAISE EXCEPTION 'Gönderi % en az bir hareket içermelidir',p_id; END IF;
 END IF;
END $$;


ALTER FUNCTION vtys.gonderi_alt_kayitlarini_dogrula(p_id bigint) OWNER TO postgres;

--
-- Name: gonderi_hareketi_ekle(bigint, text, bigint, bigint, text); Type: PROCEDURE; Schema: vtys; Owner: postgres
--

CREATE PROCEDURE vtys.gonderi_hareketi_ekle(IN p_gonderi_id bigint, IN p_durum_adi text, IN p_sube_id bigint, IN p_personel_id bigint, IN p_aciklama text DEFAULT NULL::text)
    LANGUAGE plpgsql
    AS $$
DECLARE durum_kimligi bigint;
BEGIN
 SELECT durum_turu_id INTO durum_kimligi FROM gonderi_durum_turu WHERE durum_adi=p_durum_adi;
 IF durum_kimligi IS NULL THEN RAISE EXCEPTION 'Tanımsız gönderi durumu: %',p_durum_adi; END IF;
 INSERT INTO gonderi_hareketi(gonderi_id,durum_turu_id,sube_id,islemi_yapan_personel_id,aciklama)
 VALUES(p_gonderi_id,durum_kimligi,p_sube_id,p_personel_id,p_aciklama);
END $$;


ALTER PROCEDURE vtys.gonderi_hareketi_ekle(IN p_gonderi_id bigint, IN p_durum_adi text, IN p_sube_id bigint, IN p_personel_id bigint, IN p_aciklama text) OWNER TO postgres;

--
-- Name: gonderi_ucretini_hesapla(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.gonderi_ucretini_hesapla(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
BEGIN
 UPDATE gonderi g SET toplam_ucret=ht.taban_ucret + COALESCE((SELECT sum(greatest(p.gercek_agirlik_kg,p.hesaplanan_desi)*ht.birim_fiyat)
  FROM paket p WHERE p.gonderi_id=g.gonderi_id),0)
 FROM hizmet_turu ht WHERE g.gonderi_id=p_id AND ht.hizmet_turu_id=g.hizmet_turu_id;
END $$;


ALTER FUNCTION vtys.gonderi_ucretini_hesapla(p_id bigint) OWNER TO postgres;

--
-- Name: gonderiyi_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.gonderiyi_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF NOT EXISTS(SELECT 1 FROM kisi_adresi WHERE adres_id=NEW.teslimat_adresi_id AND kisi_id=NEW.alici_musteri_id) THEN
  RAISE EXCEPTION 'Teslimat adresi alıcı müşteriye ait olmalıdır'; END IF;
 IF NOT EXISTS(SELECT 1 FROM sube WHERE sube_id=NEW.cikis_sube_id AND aktif_mi) THEN RAISE EXCEPTION 'Çıkış şubesi aktif olmalıdır'; END IF;
 IF NOT EXISTS(SELECT 1 FROM sube WHERE sube_id=NEW.varis_sube_id AND aktif_mi) THEN RAISE EXCEPTION 'Varış şubesi aktif olmalıdır'; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.gonderiyi_dogrula() OWNER TO postgres;

--
-- Name: hareket_guncel_durumu_guncelle(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.hareket_guncel_durumu_guncelle() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE onceki_durum_adi text; yeni_durum_adi text;
BEGIN
 SELECT dt.durum_adi INTO yeni_durum_adi FROM gonderi_durum_turu dt WHERE dt.durum_turu_id=NEW.durum_turu_id;
 SELECT dt.durum_adi INTO onceki_durum_adi FROM gonderi g JOIN gonderi_durum_turu dt ON dt.durum_turu_id=g.guncel_durum_turu_id
 WHERE g.gonderi_id=NEW.gonderi_id;
 IF onceki_durum_adi IS NULL AND yeni_durum_adi<>'Kabul Edildi' THEN RAISE EXCEPTION 'İlk gönderi hareketi Kabul Edildi olmalıdır'; END IF;
 IF onceki_durum_adi='Kabul Edildi' AND yeni_durum_adi NOT IN ('Transferde','Dağıtımda','İade') THEN RAISE EXCEPTION 'Geçersiz durum geçişi'; END IF;
 IF onceki_durum_adi='Transferde' AND yeni_durum_adi NOT IN ('Dağıtımda','İade') THEN RAISE EXCEPTION 'Geçersiz durum geçişi'; END IF;
 IF onceki_durum_adi='Dağıtımda' AND yeni_durum_adi NOT IN ('Teslim Edildi','İade') THEN RAISE EXCEPTION 'Geçersiz durum geçişi'; END IF;
 IF onceki_durum_adi IN ('Teslim Edildi','İade') THEN RAISE EXCEPTION 'Son duruma ulaşmış gönderi değiştirilemez'; END IF;
 UPDATE gonderi SET guncel_durum_turu_id=NEW.durum_turu_id WHERE gonderi_id=NEW.gonderi_id;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.hareket_guncel_durumu_guncelle() OWNER TO postgres;

--
-- Name: kisi_adres_asgari_kontrolu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.kisi_adres_asgari_kontrolu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN PERFORM kisinin_adresi_var_mi(coalesce(NEW.kisi_id,OLD.kisi_id)); RETURN NULL; END $$;


ALTER FUNCTION vtys.kisi_adres_asgari_kontrolu() OWNER TO postgres;

--
-- Name: kisi_alt_turunu_dogrula(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.kisi_alt_turunu_dogrula(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
DECLARE alt_tur_sayisi integer;
BEGIN
 IF NOT EXISTS(SELECT 1 FROM kisi WHERE kisi_id=p_id) THEN RETURN; END IF;
 SELECT (EXISTS(SELECT 1 FROM musteri WHERE kisi_id=p_id))::int +
        (EXISTS(SELECT 1 FROM personel WHERE kisi_id=p_id))::int INTO alt_tur_sayisi;
 IF alt_tur_sayisi <> 1 THEN RAISE EXCEPTION 'Kişi % tam olarak müşteri veya personel olmalıdır',p_id; END IF;
END $$;


ALTER FUNCTION vtys.kisi_alt_turunu_dogrula(p_id bigint) OWNER TO postgres;

--
-- Name: kisi_tamlik_kontrolu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.kisi_tamlik_kontrolu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE kayit_kimligi bigint;
BEGIN kayit_kimligi:=coalesce(NEW.kisi_id,OLD.kisi_id); PERFORM kisi_alt_turunu_dogrula(kayit_kimligi); RETURN NULL; END $$;


ALTER FUNCTION vtys.kisi_tamlik_kontrolu() OWNER TO postgres;

--
-- Name: kisinin_adresi_var_mi(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.kisinin_adresi_var_mi(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
BEGIN IF EXISTS(SELECT 1 FROM kisi WHERE kisi_id=p_id) AND NOT EXISTS(SELECT 1 FROM kisi_adresi WHERE kisi_id=p_id)
 THEN RAISE EXCEPTION 'Kişi % en az bir adrese sahip olmalıdır',p_id; END IF; END $$;


ALTER FUNCTION vtys.kisinin_adresi_var_mi(p_id bigint) OWNER TO postgres;

--
-- Name: mesgul_kuryenin_pasiflestirilmesini_engelle(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.mesgul_kuryenin_pasiflestirilmesini_engelle() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF OLD.aktif_mi AND NOT NEW.aktif_mi AND (
   EXISTS(SELECT 1 FROM dagitim_gorevi WHERE kurye_id=OLD.kisi_id AND gorev_durumu IN ('atandi','dagitimda')) OR
   EXISTS(SELECT 1 FROM sefer WHERE kurye_id=OLD.kisi_id AND sefer_durumu IN ('planlandi','yolda')))
 THEN RAISE EXCEPTION 'Tamamlanmamış dağıtım görevi veya aktif seferi olan kurye pasifleştirilemez'; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.mesgul_kuryenin_pasiflestirilmesini_engelle() OWNER TO postgres;

--
-- Name: musteri_alt_turunu_dogrula(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.musteri_alt_turunu_dogrula(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
DECLARE alt_tur_sayisi integer; musteri_turu_degeri tur_musteri;
BEGIN
 SELECT musteri_turu INTO musteri_turu_degeri FROM musteri WHERE kisi_id=p_id;
 IF NOT FOUND THEN RETURN; END IF;
 SELECT (EXISTS(SELECT 1 FROM bireysel_musteri WHERE kisi_id=p_id))::int +
        (EXISTS(SELECT 1 FROM kurumsal_musteri WHERE kisi_id=p_id))::int INTO alt_tur_sayisi;
 IF alt_tur_sayisi <> 1 OR (musteri_turu_degeri='bireysel' AND NOT EXISTS(SELECT 1 FROM bireysel_musteri WHERE kisi_id=p_id))
    OR (musteri_turu_degeri='kurumsal' AND NOT EXISTS(SELECT 1 FROM kurumsal_musteri WHERE kisi_id=p_id)) THEN
   RAISE EXCEPTION 'Müşteri % türüne uygun tam olarak bir alt türe sahip olmalıdır',p_id;
 END IF;
END $$;


ALTER FUNCTION vtys.musteri_alt_turunu_dogrula(p_id bigint) OWNER TO postgres;

--
-- Name: musteri_tamlik_kontrolu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.musteri_tamlik_kontrolu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE kayit_kimligi bigint;
BEGIN kayit_kimligi:=coalesce(NEW.kisi_id,OLD.kisi_id); PERFORM musteri_alt_turunu_dogrula(kayit_kimligi); RETURN NULL; END $$;


ALTER FUNCTION vtys.musteri_tamlik_kontrolu() OWNER TO postgres;

--
-- Name: odeme_ekle(bigint, numeric, vtys.odeme_yontemi_turu, boolean); Type: PROCEDURE; Schema: vtys; Owner: postgres
--

CREATE PROCEDURE vtys.odeme_ekle(IN p_fatura_id bigint, IN p_tutar numeric, IN p_yontem vtys.odeme_yontemi_turu, IN p_onaylandi_mi boolean DEFAULT false)
    LANGUAGE plpgsql
    AS $$
DECLARE mevcut_durum fatura_durumu_turu;
BEGIN
 IF p_tutar<=0 THEN RAISE EXCEPTION 'Ödeme tutarı pozitif olmalıdır'; END IF;
 SELECT fatura_durumu INTO mevcut_durum FROM fatura WHERE fatura_id=p_fatura_id;
 IF NOT FOUND THEN RAISE EXCEPTION 'Fatura bulunamadı'; END IF;
 IF mevcut_durum='iptal' THEN RAISE EXCEPTION 'İptal edilmiş faturaya ödeme eklenemez'; END IF;
 INSERT INTO odeme(fatura_id,tutar,odeme_yontemi,onaylandi_mi) VALUES(p_fatura_id,p_tutar,p_yontem,p_onaylandi_mi);
END $$;


ALTER PROCEDURE vtys.odeme_ekle(IN p_fatura_id bigint, IN p_tutar numeric, IN p_yontem vtys.odeme_yontemi_turu, IN p_onaylandi_mi boolean) OWNER TO postgres;

--
-- Name: paket_ucret_tetikleyici_fonksiyonu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.paket_ucret_tetikleyici_fonksiyonu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN PERFORM gonderi_ucretini_hesapla(coalesce(NEW.gonderi_id,OLD.gonderi_id)); RETURN NULL; END $$;


ALTER FUNCTION vtys.paket_ucret_tetikleyici_fonksiyonu() OWNER TO postgres;

--
-- Name: personel_alt_turunu_dogrula(bigint); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.personel_alt_turunu_dogrula(p_id bigint) RETURNS void
    LANGUAGE plpgsql
    AS $$
DECLARE alt_tur_sayisi integer; personel_turu_degeri tur_personel;
BEGIN
 SELECT personel_turu INTO personel_turu_degeri FROM personel WHERE kisi_id=p_id;
 IF NOT FOUND THEN RETURN; END IF;
 SELECT (EXISTS(SELECT 1 FROM sube_personeli WHERE kisi_id=p_id))::int +
        (EXISTS(SELECT 1 FROM kurye WHERE kisi_id=p_id))::int INTO alt_tur_sayisi;
 IF alt_tur_sayisi <> 1 OR (personel_turu_degeri='sube_personeli' AND NOT EXISTS(SELECT 1 FROM sube_personeli WHERE kisi_id=p_id))
    OR (personel_turu_degeri='kurye' AND NOT EXISTS(SELECT 1 FROM kurye WHERE kisi_id=p_id)) THEN
   RAISE EXCEPTION 'Personel % türüne uygun tam olarak bir alt türe sahip olmalıdır',p_id;
 END IF;
END $$;


ALTER FUNCTION vtys.personel_alt_turunu_dogrula(p_id bigint) OWNER TO postgres;

--
-- Name: personel_tamlik_kontrolu(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.personel_tamlik_kontrolu() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE kayit_kimligi bigint;
BEGIN kayit_kimligi:=coalesce(NEW.kisi_id,OLD.kisi_id); PERFORM personel_alt_turunu_dogrula(kayit_kimligi); RETURN NULL; END $$;


ALTER FUNCTION vtys.personel_tamlik_kontrolu() OWNER TO postgres;

--
-- Name: sefer_atamasini_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.sefer_atamasini_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF NOT EXISTS(SELECT 1 FROM kurye WHERE kisi_id=NEW.kurye_id AND aktif_mi) THEN RAISE EXCEPTION 'Sefer için aktif kurye gereklidir'; END IF;
 IF NOT EXISTS(SELECT 1 FROM arac WHERE arac_id=NEW.arac_id AND aktif_mi) THEN RAISE EXCEPTION 'Sefer için aktif araç gereklidir'; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.sefer_atamasini_dogrula() OWNER TO postgres;

--
-- Name: sefer_yukunu_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.sefer_yukunu_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE arac_kaydi arac%ROWTYPE; toplam_agirlik numeric; toplam_desi numeric;
BEGIN
 IF NEW.indirme_zamani IS NOT NULL THEN RETURN NEW; END IF;
 SELECT * INTO arac_kaydi FROM arac WHERE arac_id=(SELECT arac_id FROM sefer WHERE sefer_id=NEW.sefer_id);
 SELECT coalesce(sum(p.gercek_agirlik_kg),0),coalesce(sum(p.hesaplanan_desi),0) INTO toplam_agirlik,toplam_desi
 FROM sefer_gonderi sg JOIN paket p ON p.gonderi_id=sg.gonderi_id
 WHERE sg.sefer_id=NEW.sefer_id AND sg.indirme_zamani IS NULL AND sg.sefer_gonderi_id<>coalesce(NEW.sefer_gonderi_id,-1);
 SELECT toplam_agirlik+coalesce(sum(gercek_agirlik_kg),0), toplam_desi+coalesce(sum(hesaplanan_desi),0) INTO toplam_agirlik,toplam_desi FROM paket WHERE gonderi_id=NEW.gonderi_id;
 IF toplam_agirlik>arac_kaydi.azami_agirlik_kg OR toplam_desi>arac_kaydi.azami_desi THEN RAISE EXCEPTION 'Sefer yükü araç kapasitesini aşıyor (ağırlık %, desi %)',toplam_agirlik,toplam_desi; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.sefer_yukunu_dogrula() OWNER TO postgres;

--
-- Name: talep_acan_musteriyi_dogrula(); Type: FUNCTION; Schema: vtys; Owner: postgres
--

CREATE FUNCTION vtys.talep_acan_musteriyi_dogrula() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
 IF NOT EXISTS(SELECT 1 FROM gonderi WHERE gonderi_id=NEW.gonderi_id AND NEW.musteri_id IN (gonderici_musteri_id,alici_musteri_id)) THEN
  RAISE EXCEPTION 'Talebi yalnızca gönderici veya alıcı müşteri açabilir'; END IF;
 RETURN NEW;
END $$;


ALTER FUNCTION vtys.talep_acan_musteriyi_dogrula() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: arac; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.arac (
    arac_id bigint NOT NULL,
    plaka character varying(15) NOT NULL,
    marka_model text NOT NULL,
    azami_agirlik_kg numeric(12,3) NOT NULL,
    azami_desi numeric(12,3) NOT NULL,
    aktif_mi boolean DEFAULT true NOT NULL,
    CONSTRAINT arac_azami_agirlik_kg_check CHECK ((azami_agirlik_kg > (0)::numeric)),
    CONSTRAINT arac_azami_desi_check CHECK ((azami_desi > (0)::numeric))
);


ALTER TABLE vtys.arac OWNER TO postgres;

--
-- Name: arac_arac_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.arac ALTER COLUMN arac_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.arac_arac_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: bireysel_musteri; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.bireysel_musteri (
    kisi_id bigint NOT NULL,
    tc_kimlik_no character(11) NOT NULL,
    CONSTRAINT bireysel_musteri_tc_kimlik_no_check CHECK ((tc_kimlik_no ~ '^[0-9]{11}$'::text))
);


ALTER TABLE vtys.bireysel_musteri OWNER TO postgres;

--
-- Name: dagitim_gorevi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.dagitim_gorevi (
    dagitim_gorevi_id bigint NOT NULL,
    kurye_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    atanma_zamani timestamp with time zone DEFAULT now() NOT NULL,
    gorev_durumu vtys.dagitim_gorevi_durum_turu DEFAULT 'atandi'::vtys.dagitim_gorevi_durum_turu NOT NULL,
    teslim_zamani timestamp with time zone,
    teslim_alan_kisi text,
    CONSTRAINT dagitim_gorevi_check CHECK ((((gorev_durumu = 'teslim_edildi'::vtys.dagitim_gorevi_durum_turu) AND (teslim_zamani IS NOT NULL) AND (btrim(COALESCE(teslim_alan_kisi, ''::text)) <> ''::text)) OR ((gorev_durumu <> 'teslim_edildi'::vtys.dagitim_gorevi_durum_turu) AND (teslim_zamani IS NULL) AND (teslim_alan_kisi IS NULL))))
);


ALTER TABLE vtys.dagitim_gorevi OWNER TO postgres;

--
-- Name: dagitim_gorevi_dagitim_gorevi_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.dagitim_gorevi ALTER COLUMN dagitim_gorevi_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.dagitim_gorevi_dagitim_gorevi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: fatura; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.fatura (
    fatura_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    fatura_numarasi character varying(40) NOT NULL,
    kesim_tarihi timestamp with time zone DEFAULT now() NOT NULL,
    ara_toplam numeric(12,2) NOT NULL,
    kdv_tutari numeric(12,2) NOT NULL,
    genel_toplam numeric(12,2) GENERATED ALWAYS AS ((ara_toplam + kdv_tutari)) STORED,
    fatura_durumu vtys.fatura_durumu_turu DEFAULT 'odeme_bekliyor'::vtys.fatura_durumu_turu NOT NULL,
    CONSTRAINT fatura_ara_toplam_check CHECK ((ara_toplam >= (0)::numeric)),
    CONSTRAINT fatura_kdv_tutari_check CHECK ((kdv_tutari >= (0)::numeric))
);


ALTER TABLE vtys.fatura OWNER TO postgres;

--
-- Name: fatura_fatura_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.fatura ALTER COLUMN fatura_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.fatura_fatura_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: gonderi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.gonderi (
    gonderi_id bigint NOT NULL,
    takip_numarasi character varying(40) NOT NULL,
    olusturulma_zamani timestamp with time zone DEFAULT now() NOT NULL,
    tahmini_teslim_tarihi date NOT NULL,
    toplam_ucret numeric(12,2) DEFAULT 0 NOT NULL,
    odeme_sorumlulugu vtys.odeme_sorumluluk_turu NOT NULL,
    guncel_durum_turu_id bigint,
    gonderici_musteri_id bigint NOT NULL,
    alici_musteri_id bigint NOT NULL,
    cikis_sube_id bigint NOT NULL,
    varis_sube_id bigint NOT NULL,
    teslimat_adresi_id bigint NOT NULL,
    hizmet_turu_id bigint NOT NULL,
    CONSTRAINT gonderi_check CHECK ((gonderici_musteri_id <> alici_musteri_id)),
    CONSTRAINT gonderi_check1 CHECK ((tahmini_teslim_tarihi >= ((olusturulma_zamani AT TIME ZONE 'UTC'::text))::date)),
    CONSTRAINT gonderi_toplam_ucret_check CHECK ((toplam_ucret >= (0)::numeric))
);


ALTER TABLE vtys.gonderi OWNER TO postgres;

--
-- Name: gonderi_durum_turu; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.gonderi_durum_turu (
    durum_turu_id bigint NOT NULL,
    durum_adi text NOT NULL,
    akis_sirasi smallint NOT NULL,
    CONSTRAINT gonderi_durum_turu_akis_sirasi_check CHECK ((akis_sirasi > 0))
);


ALTER TABLE vtys.gonderi_durum_turu OWNER TO postgres;

--
-- Name: gonderi_durum_turu_durum_turu_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.gonderi_durum_turu ALTER COLUMN durum_turu_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.gonderi_durum_turu_durum_turu_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: gonderi_gonderi_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.gonderi ALTER COLUMN gonderi_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.gonderi_gonderi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: gonderi_hareketi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.gonderi_hareketi (
    hareket_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    durum_turu_id bigint NOT NULL,
    islem_zamani timestamp with time zone DEFAULT now() NOT NULL,
    sube_id bigint NOT NULL,
    aciklama text,
    islemi_yapan_personel_id bigint NOT NULL
);


ALTER TABLE vtys.gonderi_hareketi OWNER TO postgres;

--
-- Name: gonderi_hareketi_hareket_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.gonderi_hareketi ALTER COLUMN hareket_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.gonderi_hareketi_hareket_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: hizmet_turu; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.hizmet_turu (
    hizmet_turu_id bigint NOT NULL,
    hizmet_adi text NOT NULL,
    taban_ucret numeric(12,2) NOT NULL,
    birim_fiyat numeric(12,2) NOT NULL,
    CONSTRAINT hizmet_turu_birim_fiyat_check CHECK ((birim_fiyat >= (0)::numeric)),
    CONSTRAINT hizmet_turu_taban_ucret_check CHECK ((taban_ucret >= (0)::numeric))
);


ALTER TABLE vtys.hizmet_turu OWNER TO postgres;

--
-- Name: hizmet_turu_hizmet_turu_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.hizmet_turu ALTER COLUMN hizmet_turu_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.hizmet_turu_hizmet_turu_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kisi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.kisi (
    kisi_id bigint NOT NULL,
    ad text NOT NULL,
    soyad text NOT NULL,
    telefon character varying(30) NOT NULL,
    e_posta character varying(254) NOT NULL,
    kayit_tarihi timestamp with time zone DEFAULT now() NOT NULL,
    CONSTRAINT kisi_ad_check CHECK ((btrim(ad) <> ''::text)),
    CONSTRAINT kisi_soyad_check CHECK ((btrim(soyad) <> ''::text))
);


ALTER TABLE vtys.kisi OWNER TO postgres;

--
-- Name: kisi_adresi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.kisi_adresi (
    adres_id bigint NOT NULL,
    kisi_id bigint NOT NULL,
    adres_basligi text NOT NULL,
    il text NOT NULL,
    ilce text NOT NULL,
    acik_adres text NOT NULL,
    posta_kodu character varying(12) NOT NULL
);


ALTER TABLE vtys.kisi_adresi OWNER TO postgres;

--
-- Name: kisi_adresi_adres_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.kisi_adresi ALTER COLUMN adres_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.kisi_adresi_adres_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kisi_kisi_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.kisi ALTER COLUMN kisi_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.kisi_kisi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kurumsal_musteri; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.kurumsal_musteri (
    kisi_id bigint NOT NULL,
    vergi_no character varying(20) NOT NULL,
    sirket_adi text NOT NULL,
    CONSTRAINT kurumsal_musteri_sirket_adi_check CHECK ((btrim(sirket_adi) <> ''::text))
);


ALTER TABLE vtys.kurumsal_musteri OWNER TO postgres;

--
-- Name: kurye; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.kurye (
    kisi_id bigint NOT NULL,
    ehliyet_sinifi character varying(10) NOT NULL,
    aktif_mi boolean DEFAULT true NOT NULL
);


ALTER TABLE vtys.kurye OWNER TO postgres;

--
-- Name: musteri; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.musteri (
    kisi_id bigint NOT NULL,
    musteri_turu vtys.tur_musteri NOT NULL
);


ALTER TABLE vtys.musteri OWNER TO postgres;

--
-- Name: musteri_talebi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.musteri_talebi (
    talep_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    musteri_id bigint NOT NULL,
    talep_turu vtys.talep_turu_enum NOT NULL,
    aciklama text NOT NULL,
    acilis_zamani timestamp with time zone DEFAULT now() NOT NULL,
    talep_durumu vtys.talep_durumu_turu DEFAULT 'acik'::vtys.talep_durumu_turu NOT NULL
);


ALTER TABLE vtys.musteri_talebi OWNER TO postgres;

--
-- Name: musteri_talebi_talep_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.musteri_talebi ALTER COLUMN talep_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.musteri_talebi_talep_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: odeme; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.odeme (
    odeme_id bigint NOT NULL,
    fatura_id bigint NOT NULL,
    tutar numeric(12,2) NOT NULL,
    odeme_zamani timestamp with time zone DEFAULT now() NOT NULL,
    odeme_yontemi vtys.odeme_yontemi_turu NOT NULL,
    onaylandi_mi boolean DEFAULT false NOT NULL,
    CONSTRAINT odeme_tutar_check CHECK ((tutar > (0)::numeric))
);


ALTER TABLE vtys.odeme OWNER TO postgres;

--
-- Name: odeme_odeme_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.odeme ALTER COLUMN odeme_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.odeme_odeme_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: paket; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.paket (
    paket_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    en_cm numeric(9,2) NOT NULL,
    boy_cm numeric(9,2) NOT NULL,
    yukseklik_cm numeric(9,2) NOT NULL,
    gercek_agirlik_kg numeric(10,3) NOT NULL,
    hesaplanan_desi numeric(10,3) GENERATED ALWAYS AS ((((en_cm * boy_cm) * yukseklik_cm) / (3000)::numeric)) STORED,
    icerik_aciklamasi text NOT NULL,
    CONSTRAINT paket_boy_cm_check CHECK ((boy_cm > (0)::numeric)),
    CONSTRAINT paket_en_cm_check CHECK ((en_cm > (0)::numeric)),
    CONSTRAINT paket_gercek_agirlik_kg_check CHECK ((gercek_agirlik_kg > (0)::numeric)),
    CONSTRAINT paket_yukseklik_cm_check CHECK ((yukseklik_cm > (0)::numeric))
);


ALTER TABLE vtys.paket OWNER TO postgres;

--
-- Name: paket_paket_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.paket ALTER COLUMN paket_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.paket_paket_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: personel; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.personel (
    kisi_id bigint NOT NULL,
    sicil_no character varying(30) NOT NULL,
    ise_giris_tarihi date NOT NULL,
    maas numeric(12,2) NOT NULL,
    sube_id bigint NOT NULL,
    personel_turu vtys.tur_personel NOT NULL,
    CONSTRAINT personel_maas_check CHECK ((maas >= (0)::numeric))
);


ALTER TABLE vtys.personel OWNER TO postgres;

--
-- Name: sefer; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.sefer (
    sefer_id bigint NOT NULL,
    arac_id bigint NOT NULL,
    kurye_id bigint NOT NULL,
    cikis_sube_id bigint NOT NULL,
    varis_sube_id bigint NOT NULL,
    kalkis_zamani timestamp with time zone NOT NULL,
    varis_zamani timestamp with time zone,
    sefer_durumu vtys.sefer_durumu_turu DEFAULT 'planlandi'::vtys.sefer_durumu_turu NOT NULL,
    CONSTRAINT sefer_check CHECK ((cikis_sube_id <> varis_sube_id)),
    CONSTRAINT sefer_check1 CHECK (((varis_zamani IS NULL) OR (varis_zamani >= kalkis_zamani)))
);


ALTER TABLE vtys.sefer OWNER TO postgres;

--
-- Name: sefer_gonderi; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.sefer_gonderi (
    sefer_gonderi_id bigint NOT NULL,
    sefer_id bigint NOT NULL,
    gonderi_id bigint NOT NULL,
    yukleme_zamani timestamp with time zone DEFAULT now() NOT NULL,
    indirme_zamani timestamp with time zone,
    CONSTRAINT sefer_gonderi_check CHECK (((indirme_zamani IS NULL) OR (indirme_zamani >= yukleme_zamani)))
);


ALTER TABLE vtys.sefer_gonderi OWNER TO postgres;

--
-- Name: sefer_gonderi_sefer_gonderi_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.sefer_gonderi ALTER COLUMN sefer_gonderi_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.sefer_gonderi_sefer_gonderi_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: sefer_sefer_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.sefer ALTER COLUMN sefer_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.sefer_sefer_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: sube; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.sube (
    sube_id bigint NOT NULL,
    sube_kodu character varying(20) NOT NULL,
    sube_adi text NOT NULL,
    il text NOT NULL,
    ilce text NOT NULL,
    acik_adres text NOT NULL,
    telefon character varying(30) NOT NULL,
    aktif_mi boolean DEFAULT true NOT NULL
);


ALTER TABLE vtys.sube OWNER TO postgres;

--
-- Name: sube_personeli; Type: TABLE; Schema: vtys; Owner: postgres
--

CREATE TABLE vtys.sube_personeli (
    kisi_id bigint NOT NULL,
    gorev_unvani text NOT NULL,
    yetki_seviyesi smallint NOT NULL,
    CONSTRAINT sube_personeli_yetki_seviyesi_check CHECK ((yetki_seviyesi > 0))
);


ALTER TABLE vtys.sube_personeli OWNER TO postgres;

--
-- Name: sube_sube_id_seq; Type: SEQUENCE; Schema: vtys; Owner: postgres
--

ALTER TABLE vtys.sube ALTER COLUMN sube_id ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME vtys.sube_sube_id_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Data for Name: arac; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.arac OVERRIDING SYSTEM VALUE VALUES
	(1, '34 KRG 101', 'Ford Transit', 1500.000, 900.000, true),
	(2, '06 KRG 202', 'Fiat Ducato', 1800.000, 1100.000, true);


--
-- Data for Name: bireysel_musteri; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.bireysel_musteri VALUES
	(1, '24851930412'),
	(2, '39174628504');


--
-- Data for Name: dagitim_gorevi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.dagitim_gorevi OVERRIDING SYSTEM VALUE VALUES
	(1, 7, 2, '2026-12-08 12:03:32.793673+03', 'teslim_edildi', '2026-12-07 12:03:32.793673+03', 'Selin Kaya'),
	(2, 8, 1, '2026-12-08 12:03:32.793673+03', 'basarisiz', NULL, NULL),
	(3, 8, 3, '2026-12-08 12:03:32.793673+03', 'dagitimda', NULL, NULL),
	(4, 7, 4, '2026-12-08 12:03:32.793673+03', 'atandi', NULL, NULL);


--
-- Data for Name: fatura; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.fatura OVERRIDING SYSTEM VALUE VALUES
	(2, 4, 'FTR-2026-0003', '2026-12-08 12:03:32.793673+03', 76.66, 15.33, DEFAULT, 'odeme_bekliyor'),
	(3, 3, 'FTR-2026-0002', '2026-12-08 12:03:32.793673+03', 320.00, 64.00, DEFAULT, 'kismi_odendi'),
	(4, 2, 'FTR-2026-0001', '2026-12-08 12:03:32.793673+03', 106.00, 21.20, DEFAULT, 'odendi'),
	(1, 1, 'FTR-2026-0004', '2026-12-08 12:03:32.793673+03', 43.00, 8.60, DEFAULT, 'odeme_bekliyor');


--
-- Data for Name: gonderi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.gonderi OVERRIDING SYSTEM VALUE VALUES
	(1, 'KRG-2026-0004', '2026-12-03 12:03:32.793673+03', '2026-12-11', 43.00, 'alici', 1, 4, 1, 1, 2, 1, 1),
	(4, 'KRG-2026-0003', '2026-12-03 12:03:32.793673+03', '2026-12-12', 76.66, 'gonderici', 2, 3, 4, 3, 1, 4, 1),
	(3, 'KRG-2026-0002', '2026-12-03 12:03:32.793673+03', '2026-12-10', 320.00, 'alici', 3, 2, 3, 2, 3, 3, 3),
	(2, 'KRG-2026-0001', '2026-12-03 12:03:32.793673+03', '2026-12-11', 106.00, 'gonderici', 4, 1, 2, 1, 2, 2, 2);


--
-- Data for Name: gonderi_durum_turu; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.gonderi_durum_turu OVERRIDING SYSTEM VALUE VALUES
	(1, 'Kabul Edildi', 1),
	(2, 'Transferde', 2),
	(3, 'Dağıtımda', 3),
	(4, 'Teslim Edildi', 4),
	(5, 'İade', 5);


--
-- Data for Name: gonderi_hareketi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.gonderi_hareketi OVERRIDING SYSTEM VALUE VALUES
	(1, 2, 1, '2026-12-03 12:03:32.793673+03', 1, 'Gönderi şubede kabul edildi', 5),
	(2, 1, 1, '2026-12-03 12:03:32.793673+03', 1, 'Gönderi şubede kabul edildi', 5),
	(3, 4, 1, '2026-12-03 12:03:32.793673+03', 3, 'Gönderi şubede kabul edildi', 5),
	(4, 3, 1, '2026-12-03 12:03:32.793673+03', 2, 'Gönderi şubede kabul edildi', 5),
	(5, 2, 2, '2026-12-04 12:03:32.793673+03', 1, 'Gönderi aktarma merkezine yönlendirildi', 5),
	(6, 3, 2, '2026-12-04 12:03:32.793673+03', 2, 'Gönderi aktarma merkezine yönlendirildi', 5),
	(7, 4, 2, '2026-12-04 12:03:32.793673+03', 3, 'Gönderi aktarma merkezine yönlendirildi', 5),
	(8, 2, 3, '2026-12-06 12:03:32.793673+03', 2, 'Gönderi alıcıya ulaştırılmak üzere dağıtımda', 6),
	(9, 3, 3, '2026-12-06 12:03:32.793673+03', 3, 'Gönderi alıcıya ulaştırılmak üzere dağıtımda', 6),
	(10, 2, 4, '2026-12-07 12:03:32.793673+03', 2, 'Gönderi alıcısına teslim edildi', 6);


--
-- Data for Name: hizmet_turu; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.hizmet_turu OVERRIDING SYSTEM VALUE VALUES
	(1, 'Standart Kargo', 35.00, 8.00),
	(2, 'Hızlı Kargo', 70.00, 12.00),
	(3, 'Ekspres Kargo', 120.00, 25.00);


--
-- Data for Name: kisi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.kisi OVERRIDING SYSTEM VALUE VALUES
	(1, 'Mert', 'Yılmaz', '+90 532 418 72 15', 'mert.yilmaz@gmail.com', '2026-10-29 12:03:32.793673+03'),
	(2, 'Selin', 'Kaya', '+90 533 629 14 80', 'selin.kaya@outlook.com', '2026-11-03 12:03:32.793673+03'),
	(3, 'Aylin', 'Demir', '+90 535 741 36 22', 'aylin@demirtasarim.com.tr', '2026-11-08 12:03:32.793673+03'),
	(4, 'Emre', 'Şahin', '+90 536 852 91 47', 'emre@sahinofis.com.tr', '2026-11-13 12:03:32.793673+03'),
	(5, 'Ece', 'Arslan', '+90 542 315 64 09', 'ece.arslan@kargonet.com.tr', '2026-02-11 12:03:32.793673+03'),
	(6, 'Can', 'Öztürk', '+90 543 527 83 18', 'can.ozturk@kargonet.com.tr', '2026-04-02 12:03:32.793673+03'),
	(7, 'Deniz', 'Çelik', '+90 544 639 45 71', 'deniz.celik@kargonet.com.tr', '2026-05-22 12:03:32.793673+03'),
	(8, 'Bora', 'Aydın', '+90 545 781 29 63', 'bora.aydin@kargonet.com.tr', '2026-07-11 12:03:32.793673+03');


--
-- Data for Name: kisi_adresi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.kisi_adresi OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 'Ev', 'İstanbul', 'Kadıköy', 'Osmanağa Mahallesi, Söğütlüçeşme Caddesi No: 12', '34714'),
	(2, 2, 'Ev', 'Ankara', 'Çankaya', 'Bahçelievler Mahallesi, 7. Cadde No: 25', '06490'),
	(3, 3, 'Ev', 'İzmir', 'Konak', 'Alsancak Mahallesi, 1453. Sokak No: 9', '35220'),
	(4, 4, 'Ev', 'İstanbul', 'Üsküdar', 'Acıbadem Mahallesi, Tekin Sokak No: 5', '34660'),
	(5, 5, 'Ev', 'İstanbul', 'Kadıköy', 'Rasimpaşa Mahallesi, Rıhtım Caddesi No: 3', '34716'),
	(6, 6, 'Ev', 'Ankara', 'Çankaya', 'Kocatepe Mahallesi, Mithatpaşa Caddesi No: 16', '06420'),
	(7, 7, 'Ev', 'İstanbul', 'Kadıköy', 'Fenerbahçe Mahallesi, Bağdat Caddesi No: 80', '34726'),
	(8, 8, 'Ev', 'İzmir', 'Konak', 'Göztepe Mahallesi, İnönü Caddesi No: 44', '35290');


--
-- Data for Name: kurumsal_musteri; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.kurumsal_musteri VALUES
	(3, '4820619354', 'Demir Tasarım Ltd. Şti.'),
	(4, '7193504826', 'Şahin Ofis Gereçleri A.Ş.');


--
-- Data for Name: kurye; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.kurye VALUES
	(7, 'B', true),
	(8, 'B', true);


--
-- Data for Name: musteri; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.musteri VALUES
	(1, 'bireysel'),
	(2, 'bireysel'),
	(3, 'kurumsal'),
	(4, 'kurumsal');


--
-- Data for Name: musteri_talebi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.musteri_talebi OVERRIDING SYSTEM VALUE VALUES
	(1, 2, 2, 'sikayet', 'Paketin dış ambalajı hasarlı ulaştı.', '2026-12-08 12:03:32.793673+03', 'cozuldu'),
	(2, 3, 3, 'iade', 'Ürün iadesi için taşıma talebi açıldı.', '2026-12-08 12:03:32.793673+03', 'inceleniyor');


--
-- Data for Name: odeme; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.odeme OVERRIDING SYSTEM VALUE VALUES
	(1, 3, 50.00, '2026-12-08 12:03:32.793673+03', 'havale_eft', true),
	(2, 4, 127.20, '2026-12-08 12:03:32.793673+03', 'kredi_karti', true),
	(3, 1, 20.00, '2026-12-08 12:03:32.793673+03', 'nakit', false);


--
-- Data for Name: paket; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.paket OVERRIDING SYSTEM VALUE VALUES
	(1, 2, 30.00, 20.00, 10.00, 3.000, DEFAULT, 'Kitap ve evrak'),
	(2, 1, 10.00, 10.00, 10.00, 1.000, DEFAULT, 'Küçük yedek parça'),
	(3, 4, 25.00, 25.00, 25.00, 2.000, DEFAULT, 'Seramik ürün'),
	(4, 3, 40.00, 30.00, 20.00, 5.000, DEFAULT, 'Ofis ekipmanı');


--
-- Data for Name: personel; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.personel VALUES
	(7, 'KR-2001', '2024-01-10', 29000.00, 1, 'kurye'),
	(5, 'PS-1001', '2024-03-01', 32000.00, 1, 'sube_personeli'),
	(6, 'PS-1002', '2023-08-15', 35000.00, 2, 'sube_personeli'),
	(8, 'KR-2002', '2022-11-20', 31000.00, 3, 'kurye');


--
-- Data for Name: sefer; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.sefer OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 7, 3, 1, '2026-12-06 12:03:32.793673+03', '2026-12-07 12:03:32.793673+03', 'tamamlandi'),
	(2, 2, 8, 2, 3, '2026-12-05 12:03:32.793673+03', '2026-12-06 12:03:32.793673+03', 'tamamlandi'),
	(3, 1, 7, 1, 2, '2026-12-05 12:03:32.793673+03', '2026-12-06 12:03:32.793673+03', 'tamamlandi');


--
-- Data for Name: sefer_gonderi; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.sefer_gonderi OVERRIDING SYSTEM VALUE VALUES
	(1, 3, 2, '2026-12-05 12:03:32.793673+03', '2026-12-06 12:03:32.793673+03'),
	(2, 2, 3, '2026-12-05 12:03:32.793673+03', '2026-12-06 12:03:32.793673+03'),
	(3, 1, 4, '2026-12-06 12:03:32.793673+03', '2026-12-07 12:03:32.793673+03'),
	(4, 3, 1, '2026-12-05 12:03:32.793673+03', NULL);


--
-- Data for Name: sube; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.sube OVERRIDING SYSTEM VALUE VALUES
	(1, 'IST-KDK', 'Kadıköy Şubesi', 'İstanbul', 'Kadıköy', 'Caferağa Mahallesi, Moda Caddesi No: 18', '+90 216 555 0101', true),
	(2, 'ANK-CNK', 'Çankaya Şubesi', 'Ankara', 'Çankaya', 'Kızılay Mahallesi, Atatürk Bulvarı No: 42', '+90 312 555 0102', true),
	(3, 'IZM-KNK', 'Konak Şubesi', 'İzmir', 'Konak', 'Alsancak Mahallesi, Kıbrıs Şehitleri Caddesi No: 7', '+90 232 555 0103', true);


--
-- Data for Name: sube_personeli; Type: TABLE DATA; Schema: vtys; Owner: postgres
--

INSERT INTO vtys.sube_personeli VALUES
	(5, 'Şube Operasyon Sorumlusu', 3),
	(6, 'Müşteri Temsilcisi', 2);


--
-- Name: arac_arac_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.arac_arac_id_seq', 4, true);


--
-- Name: dagitim_gorevi_dagitim_gorevi_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.dagitim_gorevi_dagitim_gorevi_id_seq', 4, true);


--
-- Name: fatura_fatura_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.fatura_fatura_id_seq', 4, true);


--
-- Name: gonderi_durum_turu_durum_turu_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.gonderi_durum_turu_durum_turu_id_seq', 15, true);


--
-- Name: gonderi_gonderi_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.gonderi_gonderi_id_seq', 4, true);


--
-- Name: gonderi_hareketi_hareket_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.gonderi_hareketi_hareket_id_seq', 10, true);


--
-- Name: hizmet_turu_hizmet_turu_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.hizmet_turu_hizmet_turu_id_seq', 6, true);


--
-- Name: kisi_adresi_adres_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.kisi_adresi_adres_id_seq', 8, true);


--
-- Name: kisi_kisi_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.kisi_kisi_id_seq', 16, true);


--
-- Name: musteri_talebi_talep_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.musteri_talebi_talep_id_seq', 2, true);


--
-- Name: odeme_odeme_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.odeme_odeme_id_seq', 3, true);


--
-- Name: paket_paket_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.paket_paket_id_seq', 4, true);


--
-- Name: sefer_gonderi_sefer_gonderi_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.sefer_gonderi_sefer_gonderi_id_seq', 4, true);


--
-- Name: sefer_sefer_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.sefer_sefer_id_seq', 3, true);


--
-- Name: sube_sube_id_seq; Type: SEQUENCE SET; Schema: vtys; Owner: postgres
--

SELECT pg_catalog.setval('vtys.sube_sube_id_seq', 6, true);


--
-- Name: arac arac_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.arac
    ADD CONSTRAINT arac_pkey PRIMARY KEY (arac_id);


--
-- Name: arac arac_plaka_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.arac
    ADD CONSTRAINT arac_plaka_key UNIQUE (plaka);


--
-- Name: bireysel_musteri bireysel_musteri_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.bireysel_musteri
    ADD CONSTRAINT bireysel_musteri_pkey PRIMARY KEY (kisi_id);


--
-- Name: bireysel_musteri bireysel_musteri_tc_kimlik_no_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.bireysel_musteri
    ADD CONSTRAINT bireysel_musteri_tc_kimlik_no_key UNIQUE (tc_kimlik_no);


--
-- Name: dagitim_gorevi dagitim_gorevi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.dagitim_gorevi
    ADD CONSTRAINT dagitim_gorevi_pkey PRIMARY KEY (dagitim_gorevi_id);


--
-- Name: fatura fatura_fatura_numarasi_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.fatura
    ADD CONSTRAINT fatura_fatura_numarasi_key UNIQUE (fatura_numarasi);


--
-- Name: fatura fatura_gonderi_id_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.fatura
    ADD CONSTRAINT fatura_gonderi_id_key UNIQUE (gonderi_id);


--
-- Name: fatura fatura_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.fatura
    ADD CONSTRAINT fatura_pkey PRIMARY KEY (fatura_id);


--
-- Name: gonderi_durum_turu gonderi_durum_turu_akis_sirasi_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_durum_turu
    ADD CONSTRAINT gonderi_durum_turu_akis_sirasi_key UNIQUE (akis_sirasi);


--
-- Name: gonderi_durum_turu gonderi_durum_turu_durum_adi_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_durum_turu
    ADD CONSTRAINT gonderi_durum_turu_durum_adi_key UNIQUE (durum_adi);


--
-- Name: gonderi_durum_turu gonderi_durum_turu_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_durum_turu
    ADD CONSTRAINT gonderi_durum_turu_pkey PRIMARY KEY (durum_turu_id);


--
-- Name: gonderi_hareketi gonderi_hareketi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_hareketi
    ADD CONSTRAINT gonderi_hareketi_pkey PRIMARY KEY (hareket_id);


--
-- Name: gonderi gonderi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_pkey PRIMARY KEY (gonderi_id);


--
-- Name: gonderi gonderi_takip_numarasi_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_takip_numarasi_key UNIQUE (takip_numarasi);


--
-- Name: hizmet_turu hizmet_turu_hizmet_adi_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.hizmet_turu
    ADD CONSTRAINT hizmet_turu_hizmet_adi_key UNIQUE (hizmet_adi);


--
-- Name: hizmet_turu hizmet_turu_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.hizmet_turu
    ADD CONSTRAINT hizmet_turu_pkey PRIMARY KEY (hizmet_turu_id);


--
-- Name: kisi_adresi kisi_adresi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kisi_adresi
    ADD CONSTRAINT kisi_adresi_pkey PRIMARY KEY (adres_id);


--
-- Name: kisi kisi_e_posta_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kisi
    ADD CONSTRAINT kisi_e_posta_key UNIQUE (e_posta);


--
-- Name: kisi kisi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kisi
    ADD CONSTRAINT kisi_pkey PRIMARY KEY (kisi_id);


--
-- Name: kisi kisi_telefon_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kisi
    ADD CONSTRAINT kisi_telefon_key UNIQUE (telefon);


--
-- Name: kurumsal_musteri kurumsal_musteri_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kurumsal_musteri
    ADD CONSTRAINT kurumsal_musteri_pkey PRIMARY KEY (kisi_id);


--
-- Name: kurumsal_musteri kurumsal_musteri_vergi_no_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kurumsal_musteri
    ADD CONSTRAINT kurumsal_musteri_vergi_no_key UNIQUE (vergi_no);


--
-- Name: kurye kurye_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kurye
    ADD CONSTRAINT kurye_pkey PRIMARY KEY (kisi_id);


--
-- Name: musteri musteri_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.musteri
    ADD CONSTRAINT musteri_pkey PRIMARY KEY (kisi_id);


--
-- Name: musteri_talebi musteri_talebi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.musteri_talebi
    ADD CONSTRAINT musteri_talebi_pkey PRIMARY KEY (talep_id);


--
-- Name: odeme odeme_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.odeme
    ADD CONSTRAINT odeme_pkey PRIMARY KEY (odeme_id);


--
-- Name: paket paket_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.paket
    ADD CONSTRAINT paket_pkey PRIMARY KEY (paket_id);


--
-- Name: personel personel_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.personel
    ADD CONSTRAINT personel_pkey PRIMARY KEY (kisi_id);


--
-- Name: personel personel_sicil_no_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.personel
    ADD CONSTRAINT personel_sicil_no_key UNIQUE (sicil_no);


--
-- Name: sefer_gonderi sefer_gonderi_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer_gonderi
    ADD CONSTRAINT sefer_gonderi_pkey PRIMARY KEY (sefer_gonderi_id);


--
-- Name: sefer sefer_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer
    ADD CONSTRAINT sefer_pkey PRIMARY KEY (sefer_id);


--
-- Name: sube_personeli sube_personeli_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sube_personeli
    ADD CONSTRAINT sube_personeli_pkey PRIMARY KEY (kisi_id);


--
-- Name: sube sube_pkey; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sube
    ADD CONSTRAINT sube_pkey PRIMARY KEY (sube_id);


--
-- Name: sube sube_sube_kodu_key; Type: CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sube
    ADD CONSTRAINT sube_sube_kodu_key UNIQUE (sube_kodu);


--
-- Name: tek_aktif_sefer_gonderi; Type: INDEX; Schema: vtys; Owner: postgres
--

CREATE UNIQUE INDEX tek_aktif_sefer_gonderi ON vtys.sefer_gonderi USING btree (gonderi_id) WHERE (indirme_zamani IS NULL);


--
-- Name: gonderi_fatura_ozeti _RETURN; Type: RULE; Schema: vtys; Owner: postgres
--

CREATE OR REPLACE VIEW vtys.gonderi_fatura_ozeti AS
 SELECT g.gonderi_id,
    g.takip_numarasi,
    g.toplam_ucret,
    f.fatura_numarasi,
    f.ara_toplam,
    f.kdv_tutari,
    f.genel_toplam,
    f.fatura_durumu,
    COALESCE(sum(o.tutar) FILTER (WHERE o.onaylandi_mi), (0)::numeric) AS onayli_tahsilat
   FROM ((vtys.gonderi g
     LEFT JOIN vtys.fatura f ON ((f.gonderi_id = g.gonderi_id)))
     LEFT JOIN vtys.odeme o ON ((o.fatura_id = f.fatura_id)))
  GROUP BY g.gonderi_id, g.takip_numarasi, g.toplam_ucret, f.fatura_id;


ALTER VIEW vtys.gonderi_fatura_ozeti OWNER TO postgres;


--
-- Name: bireysel_musteri bireysel_musteri_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER bireysel_musteri_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.bireysel_musteri DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.musteri_tamlik_kontrolu();


--
-- Name: dagitim_gorevi dagitim_atama_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER dagitim_atama_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE ON vtys.dagitim_gorevi FOR EACH ROW EXECUTE FUNCTION vtys.dagitim_atamasini_dogrula();


--
-- Name: fatura fatura_tutar_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER fatura_tutar_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE OF gonderi_id, ara_toplam ON vtys.fatura FOR EACH ROW EXECUTE FUNCTION vtys.fatura_tutarlarini_dogrula();


--
-- Name: gonderi gonderi_asgari_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER gonderi_asgari_kisit AFTER INSERT ON vtys.gonderi DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.gonderi_alt_kayit_kontrolu();


--
-- Name: gonderi gonderi_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER gonderi_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE ON vtys.gonderi FOR EACH ROW EXECUTE FUNCTION vtys.gonderiyi_dogrula();


--
-- Name: gonderi_hareketi hareket_asgari_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER hareket_asgari_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.gonderi_hareketi DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.gonderi_alt_kayit_kontrolu();


--
-- Name: gonderi_hareketi hareket_guncel_durum_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER hareket_guncel_durum_tetikleyicisi AFTER INSERT ON vtys.gonderi_hareketi FOR EACH ROW EXECUTE FUNCTION vtys.hareket_guncel_durumu_guncelle();


--
-- Name: kisi_adresi kisi_adres_asgari_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER kisi_adres_asgari_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.kisi_adresi DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.kisi_adres_asgari_kontrolu();


--
-- Name: kisi kisi_adres_zorunlu_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER kisi_adres_zorunlu_kisit AFTER INSERT ON vtys.kisi DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.kisi_adres_asgari_kontrolu();


--
-- Name: kisi kisi_tamlik_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER kisi_tamlik_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.kisi DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.kisi_tamlik_kontrolu();


--
-- Name: kurumsal_musteri kurumsal_musteri_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER kurumsal_musteri_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.kurumsal_musteri DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.musteri_tamlik_kontrolu();


--
-- Name: kurye kurye_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER kurye_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.kurye DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.personel_tamlik_kontrolu();


--
-- Name: kurye kurye_pasiflestirme_koruyucusu; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER kurye_pasiflestirme_koruyucusu BEFORE UPDATE OF aktif_mi ON vtys.kurye FOR EACH ROW EXECUTE FUNCTION vtys.mesgul_kuryenin_pasiflestirilmesini_engelle();


--
-- Name: musteri musteri_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER musteri_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.musteri DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.musteri_tamlik_kontrolu();


--
-- Name: musteri musteri_tamlik_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER musteri_tamlik_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.musteri DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.kisi_tamlik_kontrolu();


--
-- Name: odeme odeme_fatura_esitleme_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER odeme_fatura_esitleme_tetikleyicisi AFTER INSERT OR DELETE OR UPDATE ON vtys.odeme FOR EACH ROW EXECUTE FUNCTION vtys.fatura_odeme_durumunu_guncelle();


--
-- Name: paket paket_asgari_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER paket_asgari_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.paket DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.gonderi_alt_kayit_kontrolu();


--
-- Name: paket paket_ucret_guncelleme_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER paket_ucret_guncelleme_tetikleyicisi AFTER INSERT OR DELETE OR UPDATE ON vtys.paket FOR EACH ROW EXECUTE FUNCTION vtys.paket_ucret_tetikleyici_fonksiyonu();


--
-- Name: personel personel_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER personel_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.personel DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.personel_tamlik_kontrolu();


--
-- Name: personel personel_tamlik_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER personel_tamlik_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.personel DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.kisi_tamlik_kontrolu();


--
-- Name: sefer sefer_atama_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER sefer_atama_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE ON vtys.sefer FOR EACH ROW EXECUTE FUNCTION vtys.sefer_atamasini_dogrula();


--
-- Name: sefer_gonderi sefer_kapasite_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER sefer_kapasite_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE ON vtys.sefer_gonderi FOR EACH ROW EXECUTE FUNCTION vtys.sefer_yukunu_dogrula();


--
-- Name: sube_personeli sube_personeli_alt_tur_kisit; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE CONSTRAINT TRIGGER sube_personeli_alt_tur_kisit AFTER INSERT OR DELETE OR UPDATE ON vtys.sube_personeli DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION vtys.personel_tamlik_kontrolu();


--
-- Name: musteri_talebi talep_musteri_dogrulama_tetikleyicisi; Type: TRIGGER; Schema: vtys; Owner: postgres
--

CREATE TRIGGER talep_musteri_dogrulama_tetikleyicisi BEFORE INSERT OR UPDATE ON vtys.musteri_talebi FOR EACH ROW EXECUTE FUNCTION vtys.talep_acan_musteriyi_dogrula();


--
-- Name: bireysel_musteri bireysel_musteri_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.bireysel_musteri
    ADD CONSTRAINT bireysel_musteri_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.musteri(kisi_id) ON DELETE CASCADE;


--
-- Name: dagitim_gorevi dagitim_gorevi_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.dagitim_gorevi
    ADD CONSTRAINT dagitim_gorevi_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id);


--
-- Name: dagitim_gorevi dagitim_gorevi_kurye_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.dagitim_gorevi
    ADD CONSTRAINT dagitim_gorevi_kurye_id_fkey FOREIGN KEY (kurye_id) REFERENCES vtys.kurye(kisi_id);


--
-- Name: fatura fatura_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.fatura
    ADD CONSTRAINT fatura_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id);


--
-- Name: gonderi gonderi_alici_musteri_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_alici_musteri_id_fkey FOREIGN KEY (alici_musteri_id) REFERENCES vtys.musteri(kisi_id);


--
-- Name: gonderi gonderi_cikis_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_cikis_sube_id_fkey FOREIGN KEY (cikis_sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: gonderi gonderi_gonderici_musteri_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_gonderici_musteri_id_fkey FOREIGN KEY (gonderici_musteri_id) REFERENCES vtys.musteri(kisi_id);


--
-- Name: gonderi gonderi_guncel_durum_turu_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_guncel_durum_turu_id_fkey FOREIGN KEY (guncel_durum_turu_id) REFERENCES vtys.gonderi_durum_turu(durum_turu_id);


--
-- Name: gonderi_hareketi gonderi_hareketi_durum_turu_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_hareketi
    ADD CONSTRAINT gonderi_hareketi_durum_turu_id_fkey FOREIGN KEY (durum_turu_id) REFERENCES vtys.gonderi_durum_turu(durum_turu_id);


--
-- Name: gonderi_hareketi gonderi_hareketi_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_hareketi
    ADD CONSTRAINT gonderi_hareketi_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id) ON DELETE CASCADE;


--
-- Name: gonderi_hareketi gonderi_hareketi_islemi_yapan_personel_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_hareketi
    ADD CONSTRAINT gonderi_hareketi_islemi_yapan_personel_id_fkey FOREIGN KEY (islemi_yapan_personel_id) REFERENCES vtys.personel(kisi_id);


--
-- Name: gonderi_hareketi gonderi_hareketi_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi_hareketi
    ADD CONSTRAINT gonderi_hareketi_sube_id_fkey FOREIGN KEY (sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: gonderi gonderi_hizmet_turu_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_hizmet_turu_id_fkey FOREIGN KEY (hizmet_turu_id) REFERENCES vtys.hizmet_turu(hizmet_turu_id);


--
-- Name: gonderi gonderi_teslimat_adresi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_teslimat_adresi_id_fkey FOREIGN KEY (teslimat_adresi_id) REFERENCES vtys.kisi_adresi(adres_id);


--
-- Name: gonderi gonderi_varis_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.gonderi
    ADD CONSTRAINT gonderi_varis_sube_id_fkey FOREIGN KEY (varis_sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: kisi_adresi kisi_adresi_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kisi_adresi
    ADD CONSTRAINT kisi_adresi_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.kisi(kisi_id) ON DELETE CASCADE;


--
-- Name: kurumsal_musteri kurumsal_musteri_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kurumsal_musteri
    ADD CONSTRAINT kurumsal_musteri_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.musteri(kisi_id) ON DELETE CASCADE;


--
-- Name: kurye kurye_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.kurye
    ADD CONSTRAINT kurye_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.personel(kisi_id) ON DELETE CASCADE;


--
-- Name: musteri musteri_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.musteri
    ADD CONSTRAINT musteri_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.kisi(kisi_id) ON DELETE CASCADE;


--
-- Name: musteri_talebi musteri_talebi_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.musteri_talebi
    ADD CONSTRAINT musteri_talebi_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id);


--
-- Name: musteri_talebi musteri_talebi_musteri_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.musteri_talebi
    ADD CONSTRAINT musteri_talebi_musteri_id_fkey FOREIGN KEY (musteri_id) REFERENCES vtys.musteri(kisi_id);


--
-- Name: odeme odeme_fatura_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.odeme
    ADD CONSTRAINT odeme_fatura_id_fkey FOREIGN KEY (fatura_id) REFERENCES vtys.fatura(fatura_id);


--
-- Name: paket paket_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.paket
    ADD CONSTRAINT paket_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id) ON DELETE CASCADE;


--
-- Name: personel personel_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.personel
    ADD CONSTRAINT personel_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.kisi(kisi_id) ON DELETE CASCADE;


--
-- Name: personel personel_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.personel
    ADD CONSTRAINT personel_sube_id_fkey FOREIGN KEY (sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: sefer sefer_arac_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer
    ADD CONSTRAINT sefer_arac_id_fkey FOREIGN KEY (arac_id) REFERENCES vtys.arac(arac_id);


--
-- Name: sefer sefer_cikis_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer
    ADD CONSTRAINT sefer_cikis_sube_id_fkey FOREIGN KEY (cikis_sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: sefer_gonderi sefer_gonderi_gonderi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer_gonderi
    ADD CONSTRAINT sefer_gonderi_gonderi_id_fkey FOREIGN KEY (gonderi_id) REFERENCES vtys.gonderi(gonderi_id);


--
-- Name: sefer_gonderi sefer_gonderi_sefer_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer_gonderi
    ADD CONSTRAINT sefer_gonderi_sefer_id_fkey FOREIGN KEY (sefer_id) REFERENCES vtys.sefer(sefer_id);


--
-- Name: sefer sefer_kurye_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer
    ADD CONSTRAINT sefer_kurye_id_fkey FOREIGN KEY (kurye_id) REFERENCES vtys.kurye(kisi_id);


--
-- Name: sefer sefer_varis_sube_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sefer
    ADD CONSTRAINT sefer_varis_sube_id_fkey FOREIGN KEY (varis_sube_id) REFERENCES vtys.sube(sube_id);


--
-- Name: sube_personeli sube_personeli_kisi_id_fkey; Type: FK CONSTRAINT; Schema: vtys; Owner: postgres
--

ALTER TABLE ONLY vtys.sube_personeli
    ADD CONSTRAINT sube_personeli_kisi_id_fkey FOREIGN KEY (kisi_id) REFERENCES vtys.personel(kisi_id) ON DELETE CASCADE;


--
-- PostgreSQL database dump complete
--


