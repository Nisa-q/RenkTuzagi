using System;
using System.Drawing;
using System.Windows.Forms;

namespace RenkTuzagi
{
    public partial class OyunForm : Form
    {
        // ========================================
        // 1. OYUN DEĞİŞKENLERİ
        // ========================================

        int kullaniciId;
        string kullaniciAdi;

        int seviye = 1;
        int soruIndex = 0;

        int seviye1Puan = 0;
        int seviye2Puan = 0;

        int kalanSure = 5;


        // ========================================
        // 2. SORULAR VE RENKLER
        // ========================================

        // Ekranda gösterilecek kelimeler.
        string[] kelimeler =
        {
            "SARI",
            "YEŞİL",
            "KIRMIZI",
            "CAMGÖBEĞİ",
            "BORDO",
            "PATLICAN MORU"
        };

        // Kelimelerin gerçek yazı renkleri.
        Color[] renkler =
        {
            Color.Green,
            Color.Red,
            Color.Blue,
            Color.FromArgb(97, 64, 81),
            Color.Turquoise,
            Color.Maroon
        };

        // Soru kutusunun arka plan renkleri.
        Color[] arkaPlanRenkleri =
        {
            Color.White,
            Color.White,
            Color.White,
            Color.Aquamarine,
            Color.Maroon,
            Color.Plum
        };

        // Cevap butonlarının üzerinde yazacak renk isimleri.
        string[,] secenekler =
        {
            { "Kırmızı", "Mavi", "Yeşil" },
            { "Kırmızı", "Sarı", "Mavi" },
            { "Yeşil", "Mavi", "Sarı" },

            { "Camgöbeği", "Patlıcan moru", "Lacivert" },
            { "Turkuaz", "Bordo", "Pembe" },
            { "Lacivert", "Patlıcan moru", "Bordo" }
        };

        // Her sorunun doğru cevabı.
        string[] dogruCevaplar =
        {
            "Yeşil",
            "Kırmızı",
            "Mavi",
            "Patlıcan moru",
            "Turkuaz",
            "Bordo"
        };


        // ========================================
        // 3. CEVAP BUTONLARININ RENKLERİ
        // ========================================

        // Her sorudaki üç butonun arka plan renkleri.
        Color[,] butonArkaPlanRenkleri =
        {
            // Birinci seviyede arka planlar beyazdır.
            { Color.White, Color.White, Color.White },
            { Color.White, Color.White, Color.White },
            { Color.White, Color.White, Color.White },

            // İkinci seviyede yanıltıcı renkler kullanılır.
            { Color.Plum, Color.Yellow, Color.Orange },
            { Color.Pink, Color.Aquamarine, Color.Yellow },
            { Color.LightGreen, Color.LightBlue, Color.Orange }
        };

        // Her sorudaki üç butonun yazı renkleri.
        Color[,] butonYaziRenkleri =
        {
            // Birinci seviyede yazılar siyahtır.
            { Color.Black, Color.Black, Color.Black },
            { Color.Black, Color.Black, Color.Black },
            { Color.Black, Color.Black, Color.Black },

            // İkinci seviyede yanıltıcı yazı renkleri kullanılır.
            {
                Color.Navy,
                Color.Red,
                Color.FromArgb(97, 64, 81)
            },

            {
                Color.Maroon,
                Color.DarkBlue,
                Color.DarkGreen
            },

            {
                Color.Maroon,
                Color.DarkGreen,
                Color.Navy
            }
        };


        // ========================================
        // 4. FORM BAŞLANGIÇ İŞLEMLERİ
        // ========================================

        public OyunForm()
        {
            InitializeComponent();

            // Butonların tıklama olaylarını bağlar.
            btnBasla.Click += btnBasla_Click;

            btnCevap1.Click += Cevap_Click;
            btnCevap2.Click += Cevap_Click;
            btnCevap3.Click += Cevap_Click;

            // Menü seçeneklerinin tıklama olaylarını bağlar.
            menuYenidenBaslat.Click += menuYenidenBaslat_Click;
            menuCikis.Click += menuCikis_Click;
            menuNasilOynanir.Click += menuNasilOynanir_Click;

            // Timer'ın her saniyede bir çalışmasını sağlar.
            timerOyun.Interval = 1000;
            timerOyun.Tick += timerOyun_Tick;

            // Form kapandığında Timer'ı durdurur.
            this.FormClosed += OyunForm_FormClosed;

            // Butonların belirlediğimiz renklerde görünmesini sağlar.
            btnCevap1.UseVisualStyleBackColor = false;
            btnCevap2.UseVisualStyleBackColor = false;
            btnCevap3.UseVisualStyleBackColor = false;

            // Oyun başlamadan cevap verilmesini engeller.
            CevapButonlari(false);

            // Oyun başlamadan süreyi gizler.
            lblSure.Visible = false;
        }

        public OyunForm(int id, string ad) : this()
        {
            // Giriş formundan gelen bilgileri alır.
            kullaniciId = id;
            kullaniciAdi = ad;

            lblKullanici.Text = "Oyuncu: " + kullaniciAdi;
        }


        // ========================================
        // 5. OYUNU BAŞLATMA İŞLEMLERİ
        // ========================================

        private void btnBasla_Click(object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void OyunuBaslat()
        {
            // Önceden çalışan süre varsa durdurur.
            timerOyun.Stop();

            // Seviyeyi, soru numarasını ve puanları sıfırlar.
            seviye = 1;
            soruIndex = 0;

            seviye1Puan = 0;
            seviye2Puan = 0;

            // Başlat butonunu gizler.
            btnBasla.Visible = false;

            // İlk soruyu gösterir.
            SoruyuGoster();
        }

        private void CevapButonlari(bool durum)
        {
            // Üç cevap butonunu açar veya kapatır.
            btnCevap1.Enabled = durum;
            btnCevap2.Enabled = durum;
            btnCevap3.Enabled = durum;
        }


        // ========================================
        // 6. SORULARI GÖSTERME İŞLEMLERİ
        // ========================================

        private void SoruyuGoster()
        {
            // Soru kutusundaki kelimeyi belirler.
            lblRenk.Text = kelimeler[soruIndex];

            // Kelimenin gerçek yazı rengini belirler.
            lblRenk.ForeColor = renkler[soruIndex];

            // Soru kutusunun arka plan rengini belirler.
            lblRenk.BackColor = arkaPlanRenkleri[soruIndex];


            // ---------- CEVAP BUTONLARININ YAZILARI ----------

            btnCevap1.Text = secenekler[soruIndex, 0];
            btnCevap2.Text = secenekler[soruIndex, 1];
            btnCevap3.Text = secenekler[soruIndex, 2];


            // ---------- CEVAP BUTONLARININ ARKA PLANLARI ----------

            btnCevap1.BackColor =
                butonArkaPlanRenkleri[soruIndex, 0];

            btnCevap2.BackColor =
                butonArkaPlanRenkleri[soruIndex, 1];

            btnCevap3.BackColor =
                butonArkaPlanRenkleri[soruIndex, 2];


            // ---------- CEVAP BUTONLARININ YAZI RENKLERİ ----------

            btnCevap1.ForeColor =
                butonYaziRenkleri[soruIndex, 0];

            btnCevap2.ForeColor =
                butonYaziRenkleri[soruIndex, 1];

            btnCevap3.ForeColor =
                butonYaziRenkleri[soruIndex, 2];


            // ---------- SEVİYE, SORU VE PUAN ----------

            lblSeviye.Text = "Seviye: " + seviye;

            lblSoru.Text = "Soru: " +
                ((soruIndex % 3) + 1) + "/3";

            lblPuan.Text = "Puan: " +
                (seviye1Puan + seviye2Puan);

            // Oyuncuya ne yapması gerektiğini gösterir.
            if (seviye == 1)
            {
                lblAciklama.Text =
                    "Yazının gerçek renginin adını seçiniz.";
            }
            else
            {
                lblAciklama.Text =
                    "Butonların renklerine değil, yazılarına dikkat et!";
            }

            // Cevap butonlarını kullanılabilir hale getirir.
            CevapButonlari(true);

            // İkinci seviyedeyse süreyi başlatır.
            SureyiBaslat();
        }


        // ========================================
        // 7. CEVAP VE PUAN İŞLEMLERİ
        // ========================================

        private void Cevap_Click(object sender, EventArgs e)
        {
            // Cevap verildiğinde süreyi durdurur.
            timerOyun.Stop();

            // Aynı soruya tekrar cevap verilmesini engeller.
            CevapButonlari(false);

            // Hangi butona basıldığını öğrenir.
            Button tiklananButon = (Button)sender;

            // Butonun üzerinde yazan renk adını
            // doğru cevapla karşılaştırır.
            if (tiklananButon.Text == dogruCevaplar[soruIndex])
            {
                // Doğru cevapta ilgili seviyeye 10 puan ekler.
                if (seviye == 1)
                {
                    seviye1Puan += 10;
                }
                else
                {
                    seviye2Puan += 10;
                }

                // Ekrandaki toplam puanı günceller.
                lblPuan.Text = "Puan: " +
                    (seviye1Puan + seviye2Puan);

                MessageBox.Show("Doğru cevap! +10 puan");
            }
            else
            {
                MessageBox.Show(
                    "Yanlış cevap!\nDoğru cevap: " +
                    dogruCevaplar[soruIndex]);
            }

            // Bir sonraki soruya geçer.
            soruIndex++;

            SeviyeKontrol();
        }


        // ========================================
        // 8. SÜRE İŞLEMLERİ
        // ========================================

        private void SureyiBaslat()
        {
            timerOyun.Stop();

            // Sadece ikinci seviyede süre kullanılır.
            if (seviye == 2)
            {
                // Her soru için 5 saniye verir.
                kalanSure = 5;

                lblSure.Text = "Kalan süre: " + kalanSure;

                lblSure.Visible = true;

                timerOyun.Start();
            }
            else
            {
                // Birinci seviyede süre gösterilmez.
                lblSure.Visible = false;
            }
        }

        private void timerOyun_Tick(object sender, EventArgs e)
        {
            // Her saniye kalan süreyi 1 azaltır.
            kalanSure--;

            lblSure.Text = "Kalan süre: " + kalanSure;

            // Süre sıfıra ulaştıysa çalışır.
            if (kalanSure <= 0)
            {
                timerOyun.Stop();

                CevapButonlari(false);

                MessageBox.Show(
                    "Süren doldu!\nDoğru cevap: " +
                    dogruCevaplar[soruIndex]);

                // Puan vermeden sonraki soruya geçer.
                soruIndex++;

                SeviyeKontrol();
            }
        }

        private void OyunForm_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            // Form kapandığında süreyi durdurur.
            timerOyun.Stop();
        }


        // ========================================
        // 9. SEVİYE GEÇİŞ İŞLEMLERİ
        // ========================================

        private void SeviyeKontrol()
        {
            // İlk üç soru tamamlandıysa ikinci seviyeye geçer.
            if (soruIndex == 3)
            {
                seviye = 2;

                MessageBox.Show(
                    "1. seviye tamamlandı!\n\n" +
                    "Seviye puanın: " + seviye1Puan +
                    "\n\n2. seviyede her soru için 5 saniyen var." +
                    "\nSoru ve cevapların renkleri seni yanıltabilir!" +
                    "\nDoğru rengin adının yazdığı butona bas.");
            }

            // Altı soru tamamlandıysa oyunu bitirir.
            if (soruIndex == 6)
            {
                OyunuBitir();
            }
            else
            {
                SoruyuGoster();
            }
        }


        // ========================================
        // 10. OYUN BİTİRME VE SONUÇ FORMU
        // ========================================

        private void OyunuBitir()
        {
            // Süreyi durdurur ve gizler.
            timerOyun.Stop();
            lblSure.Visible = false;

            CevapButonlari(false);

            // Puanları SQLite veritabanına kaydeder.
            Veritabani.SonucKaydet(
                kullaniciId,
                seviye1Puan,
                seviye2Puan);

            lblRenk.Text = "OYUN BİTTİ!";
            lblRenk.ForeColor = Color.DarkSlateBlue;
            lblRenk.BackColor = Color.White;

            // Kullanıcı adını ve puanları sonuç formuna gönderir.
            using (SonucForm sonucForm = new SonucForm(
                kullaniciAdi,
                seviye1Puan,
                seviye2Puan))
            {
                // Oyun ekranını geçici olarak gizler.
                this.Hide();

                // Sonuç ekranını açar.
                DialogResult cevap = sonucForm.ShowDialog();

                // Tekrar Oyna seçildiyse oyunu yeniden başlatır.
                if (cevap == DialogResult.OK)
                {
                    this.Show();

                    OyunuBaslat();
                }
                else
                {
                    // Oyun formunu kapatıp giriş ekranına döner.
                    this.Close();
                }
            }
        }


        // ========================================
        // 11. MENÜ İŞLEMLERİ
        // ========================================

        private void menuYenidenBaslat_Click(
            object sender, EventArgs e)
        {
            OyunuBaslat();
        }

        private void menuCikis_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuNasilOynanir_Click(
            object sender, EventArgs e)
        {
            // Yardım açılmadan önce sürenin çalışıp
            // çalışmadığını öğrenir.
            bool sureCalisiyor = timerOyun.Enabled;

            // Yardım okunurken süreyi durdurur.
            timerOyun.Stop();

            MessageBox.Show(
                "Kelimenin anlamını değil, " +
                "yazının gerçek rengini bulunuz.\n\n" +
                "Doğru rengin adının yazdığı butona basınız.\n\n" +
                "Oyun 2 seviyeden oluşur.\n" +
                "Her seviyede 3 soru vardır.\n" +
                "Her doğru cevap 10 puandır.\n\n" +
                "1. seviyede süre sınırı yoktur.\n" +
                "2. seviyede her soru için 5 saniye vardır.\n\n" +
                "İkinci seviyede soru ve cevapların " +
                "renkleri sizi yanıltabilir.",
                "Nasıl Oynanır?");

            // Yardım kapanınca süreyi kaldığı yerden devam ettirir.
            if (sureCalisiyor)
            {
                timerOyun.Start();
            }
        }

        private void btnCevap3_Click(object sender, EventArgs e)
        {

        }
    }
}