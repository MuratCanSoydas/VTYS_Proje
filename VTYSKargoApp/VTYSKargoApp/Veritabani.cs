using System;
using System.Data;
using Npgsql;

namespace VTYSKargoApp
{
    internal static class Veritabani
    {
        public const string Sema = "vtys";

        public static string Sunucu = "localhost";
        public static string Port = "5432";
        public static string VeritabaniAdi = "postgres";
        public static string Kullanici = "postgres";
        public static string Sifre = "";

        public static string BaglantiMetni()
        {
            int portNo;
            if (!int.TryParse(Port, out portNo) || portNo <= 0 || portNo > 65535)
                throw new InvalidOperationException("Geçerli bir port numarası girin.");

            NpgsqlConnectionStringBuilder olusturucu = new NpgsqlConnectionStringBuilder
            {
                Host = Sunucu,
                Port = portNo,
                Database = VeritabaniAdi,
                Username = Kullanici,
                Password = Sifre
            };
            return olusturucu.ConnectionString;
        }

        public static NpgsqlConnection Ac()
        {
            NpgsqlConnection baglanti = new NpgsqlConnection(BaglantiMetni());
            baglanti.Open();
            using (NpgsqlCommand komut = new NpgsqlCommand("SET search_path TO " + Sema + ", public;", baglanti))
            {
                komut.ExecuteNonQuery();
            }
            return baglanti;
        }

        public static NpgsqlParameter P(string ad, object deger)
        {
            return new NpgsqlParameter(ad, deger ?? DBNull.Value);
        }

        public static NpgsqlParameter PMetin(string ad, string deger)
        {
            NpgsqlParameter parametre = new NpgsqlParameter(ad, NpgsqlTypes.NpgsqlDbType.Text);
            parametre.Value = string.IsNullOrWhiteSpace(deger) ? (object)DBNull.Value : deger;
            return parametre;
        }

        public static DataTable Sorgula(string sql, params NpgsqlParameter[] parametreler)
        {
            using (NpgsqlConnection baglanti = Ac())
            using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                    komut.Parameters.AddRange(parametreler);

                DataTable tablo = new DataTable();
                using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                {
                    tablo.Load(okuyucu);
                }
                return tablo;
            }
        }

        public static int Calistir(string sql, params NpgsqlParameter[] parametreler)
        {
            using (NpgsqlConnection baglanti = Ac())
            using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
            {
                if (parametreler != null && parametreler.Length > 0)
                    komut.Parameters.AddRange(parametreler);

                return komut.ExecuteNonQuery();
            }
        }

        public static void BaglantiyiTestEt()
        {
            using (NpgsqlConnection baglanti = Ac())
            using (NpgsqlCommand komut = new NpgsqlCommand(
                "SELECT 1 FROM information_schema.schemata WHERE schema_name = @sema;", baglanti))
            {
                komut.Parameters.AddWithValue("@sema", Sema);
                if (komut.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException(
                        "Bağlantı kuruldu ancak '" + Sema + "' şeması bu veritabanında bulunamadı.");
                }
            }
        }
    }
}
