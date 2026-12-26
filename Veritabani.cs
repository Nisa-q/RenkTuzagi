using System;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;

namespace RenkTuzagi
{
    public static class Veritabani
    {
        // ========================================
        // 1. VERİTABANI BAĞLANTI BİLGİLERİ
        // ========================================

        static string dosyaYolu = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "RenkTuzagi.db");

        static string baglantiCumlesi =
            "Data Source=" + dosyaYolu + ";Version=3;";


        // ========================================
        // 2. VERİTABANI OLUŞTURMA İŞLEMLERİ
        // ========================================

        public static void VeritabaniOlustur()
        {
            // Veritabanı dosyası yoksa oluşturur.
            if (!File.Exists(dosyaYolu))
            {
                SQLiteConnection.CreateFile(dosyaYolu);
            }

            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                // Kullanıcılar tablosunu oluşturur.
                string kullaniciSorgusu = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL
                    )";

                using (SQLiteCommand komut =
                    new SQLiteCommand(kullaniciSorgusu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                // Oyun sonuçları tablosunu oluşturur.
                string sonucSorgusu = @"
                    CREATE TABLE IF NOT EXISTS Sonuclar
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Seviye1Puan INTEGER,
                        Seviye2Puan INTEGER,
                        ToplamPuan INTEGER,
                        Tarih TEXT,
                        FOREIGN KEY (KullaniciId)
                        REFERENCES Kullanicilar(Id)
                    )";

                using (SQLiteCommand komut =
                    new SQLiteCommand(sonucSorgusu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }


        // ========================================
        // 3. ŞİFRE GÜVENLİĞİ İŞLEMLERİ
        // ========================================

        static string SifreOlustur(string sifre)
        {
            // Her kullanıcı için rastgele 16 bayt üretir.
            byte[] tuz = new byte[16];

            using (RandomNumberGenerator rastgele =
                RandomNumberGenerator.Create())
            {
                rastgele.GetBytes(tuz);
            }

            // Şifrenin güvenli özetini oluşturur.
            using (Rfc2898DeriveBytes ozetleyici =
                new Rfc2898DeriveBytes(
                    sifre, tuz, 600000, HashAlgorithmName.SHA256))
            {
                byte[] ozet = ozetleyici.GetBytes(32);

                return Convert.ToBase64String(tuz) + ":" +
                       Convert.ToBase64String(ozet);
            }
        }

        static bool SifreKontrol(string sifre, string kayitliSifre)
        {
            // Kaydedilen rastgele değeri ve şifre özetini ayırır.
            string[] parcalar = kayitliSifre.Split(':');

            byte[] tuz = Convert.FromBase64String(parcalar[0]);

            using (Rfc2898DeriveBytes ozetleyici =
                new Rfc2898DeriveBytes(
                    sifre, tuz, 600000, HashAlgorithmName.SHA256))
            {
                string ozet =
                    Convert.ToBase64String(ozetleyici.GetBytes(32));

                // Girilen şifrenin özeti ile kayıtlı özeti karşılaştırır.
                return ozet == parcalar[1];
            }
        }


        // ========================================
        // 4. KULLANICI KAYIT İŞLEMLERİ
        // ========================================

        public static bool KullaniciKaydet(
            string kullaniciAdi, string sifre)
        {
            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                // Aynı kullanıcı adı varsa tekrar kayıt yapmaz.
                string sorgu = @"
                    INSERT OR IGNORE INTO Kullanicilar
                    (KullaniciAdi, Sifre)
                    VALUES (@ad, @sifre)";

                using (SQLiteCommand komut =
                    new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@ad", kullaniciAdi);

                    komut.Parameters.AddWithValue(
                        "@sifre", SifreOlustur(sifre));

                    // Bir satır eklendiyse kayıt başarılıdır.
                    return komut.ExecuteNonQuery() == 1;
                }
            }
        }


        // ========================================
        // 5. KULLANICI GİRİŞ İŞLEMLERİ
        // ========================================

        public static int GirisYap(
            string kullaniciAdi, string sifre)
        {
            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                // Girilen kullanıcı adını veritabanında arar.
                string sorgu = @"
                    SELECT Id, Sifre FROM Kullanicilar
                    WHERE KullaniciAdi = @ad";

                using (SQLiteCommand komut =
                    new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@ad", kullaniciAdi);

                    using (SQLiteDataReader okuyucu =
                        komut.ExecuteReader())
                    {
                        // Kullanıcı adı bulunamadıysa -1 döndürür.
                        if (!okuyucu.Read())
                        {
                            return -1;
                        }

                        string kayitliSifre =
                            okuyucu["Sifre"].ToString();

                        // Şifre yanlışsa 0 döndürür.
                        if (!SifreKontrol(sifre, kayitliSifre))
                        {
                            return 0;
                        }

                        // Giriş başarılıysa kullanıcının
                        // veritabanındaki numarasını döndürür.
                        return Convert.ToInt32(okuyucu["Id"]);
                    }
                }
            }
        }


        // ========================================
        // 6. OYUN SONUCU KAYDETME İŞLEMLERİ
        // ========================================

        public static void SonucKaydet(
            int kullaniciId, int seviye1Puan, int seviye2Puan)
        {
            using (SQLiteConnection baglanti =
                new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sorgu = @"
                    INSERT INTO Sonuclar
                    (KullaniciId, Seviye1Puan, Seviye2Puan,
                     ToplamPuan, Tarih)
                    VALUES
                    (@id, @puan1, @puan2, @toplam, @tarih)";

                using (SQLiteCommand komut =
                    new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@id", kullaniciId);

                    komut.Parameters.AddWithValue(
                        "@puan1", seviye1Puan);

                    komut.Parameters.AddWithValue(
                        "@puan2", seviye2Puan);

                    komut.Parameters.AddWithValue(
                        "@toplam", seviye1Puan + seviye2Puan);

                    komut.Parameters.AddWithValue(
                        "@tarih",
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    komut.ExecuteNonQuery();
                }
            }
        }
    }
}