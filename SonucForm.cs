using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RenkTuzagi
{
    public partial class SonucForm : Form
    {
        // ========================================
        // 1. SONUÇ DEĞİŞKENLERİ
        // ========================================

        string kullaniciAdi;

        int seviye1Puan;
        int seviye2Puan;
        int toplamPuan;


        // ========================================
        // 2. FORM BAŞLANGIÇ İŞLEMLERİ
        // ========================================

        public SonucForm()
        {
            InitializeComponent();

            // Butonların tıklama olaylarını bağlar.
            btnDosyaKaydet.Click += btnDosyaKaydet_Click;
            btnTekrarOyna.Click += btnTekrarOyna_Click;
            btnCikis.Click += btnCikis_Click;
        }

        public SonucForm(string ad, int puan1, int puan2) : this()
        {
            // Oyun formundan gelen kullanıcı adını alır.
            kullaniciAdi = ad;

            // Oyun formundan gelen puanları alır.
            seviye1Puan = puan1;
            seviye2Puan = puan2;

            // İki seviyenin puanlarını toplar.
            toplamPuan = seviye1Puan + seviye2Puan;

            // Puanları ekranda gösterir.
            SonuclariGoster();

            // Puan grafiğini oluşturur.
            GrafikOlustur();
        }


        // ========================================
        // 3. SONUÇLARI GÖSTERME İŞLEMLERİ
        // ========================================

        private void SonuclariGoster()
        {
            // Oyuncunun adını ekrana yazar.
            lblKullanici.Text = "Oyuncu: " + kullaniciAdi;

            // Birinci seviyenin puanını gösterir.
            lblSeviye1.Text =
                "1. Seviye\n" + seviye1Puan + "/30";

            // İkinci seviyenin puanını gösterir.
            lblSeviye2.Text =
                "2. Seviye\n" + seviye2Puan + "/30";

            // Toplam puanı gösterir.
            lblToplam.Text =
                "Toplam Puan\n" + toplamPuan + "/60";
        }


        // ========================================
        // 4. CHART - GRAFİK İŞLEMLERİ
        // ========================================

        private void GrafikOlustur()
        {
            // Designer'dan gelen varsayılan grafiği temizler.
            chartPuan.Series.Clear();
            chartPuan.ChartAreas.Clear();
            chartPuan.Titles.Clear();
            chartPuan.Legends.Clear();

            // Chart aracının arka planını beyaz yapar.
            chartPuan.BackColor = Color.White;


            // ---------- GRAFİK ALANI ----------

            // Grafiğin çizileceği alanı oluşturur.
            ChartArea grafikAlani = new ChartArea("PuanAlani");

            grafikAlani.BackColor = Color.White;

            // Dikey eksende gösterilecek puan aralığı.
            grafikAlani.AxisY.Minimum = 0;
            grafikAlani.AxisY.Maximum = 30;
            grafikAlani.AxisY.Interval = 10;

            // İki sütunun yatay eksendeki yerlerini belirler.
            grafikAlani.AxisX.Minimum = 0.5;
            grafikAlani.AxisX.Maximum = 2.5;
            grafikAlani.AxisX.Interval = 1;

            // Eksen başlıklarını belirler.
            grafikAlani.AxisY.Title = "Puan";
            grafikAlani.AxisX.Title = "Seviyeler";

            // Dikey çizgileri kaldırır.
            grafikAlani.AxisX.MajorGrid.Enabled = false;

            // Yatay çizgileri açık gri yapar.
            grafikAlani.AxisY.MajorGrid.LineColor =
                Color.LightGray;

            // Eksenlerdeki yazıların boyutunu belirler.
            grafikAlani.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 10);

            grafikAlani.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 10);

            // Grafiği üç boyutlu değil, düz olarak gösterir.
            grafikAlani.Area3DStyle.Enable3D = false;

            // Grafik alanını Chart aracına ekler.
            chartPuan.ChartAreas.Add(grafikAlani);


            // ---------- GRAFİK SERİSİ ----------

            // Puanların tutulacağı seriyi oluşturur.
            Series puanSerisi = new Series("Puanlar");

            // Sütun grafiği kullanılmasını sağlar.
            puanSerisi.ChartType = SeriesChartType.Column;

            // Serinin hangi grafik alanında gösterileceğini belirler.
            puanSerisi.ChartArea = "PuanAlani";

            // Puanların sütunların üzerinde yazmasını sağlar.
            puanSerisi.IsValueShownAsLabel = true;

            puanSerisi.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            puanSerisi.LabelForeColor = Color.Black;

            // Sütunların genişliğini belirler.
            puanSerisi["PointWidth"] = "0.5";


            // ---------- BİRİNCİ SEVİYE SÜTUNU ----------

            // Yatay eksenin 1. konumuna birinci puanı ekler.
            int nokta1 = puanSerisi.Points.AddXY(
                1, seviye1Puan);

            // Sütunun altında yazacak ismi belirler.
            puanSerisi.Points[nokta1].AxisLabel =
                "1. Seviye";

            // Birinci sütunun rengini belirler.
            puanSerisi.Points[nokta1].Color =
                Color.DarkTurquoise;

            // Puanı sütunun üzerinde gösterir.
            puanSerisi.Points[nokta1].Label =
                seviye1Puan.ToString();


            // ---------- İKİNCİ SEVİYE SÜTUNU ----------

            // Yatay eksenin 2. konumuna ikinci puanı ekler.
            int nokta2 = puanSerisi.Points.AddXY(
                2, seviye2Puan);

            // Sütunun altında yazacak ismi belirler.
            puanSerisi.Points[nokta2].AxisLabel =
                "2. Seviye";

            // İkinci sütunun rengini belirler.
            puanSerisi.Points[nokta2].Color =
                Color.YellowGreen;

            // Puanı sütunun üzerinde gösterir.
            puanSerisi.Points[nokta2].Label =
                seviye2Puan.ToString();


            // ---------- GRAFİĞİ TAMAMLAMA ----------

            // Hazırlanan puan serisini grafiğe ekler.
            chartPuan.Series.Add(puanSerisi);

            // Grafiğin başlığını oluşturur.
            Title grafikBasligi = new Title();

            grafikBasligi.Text = "Seviye Puanları";

            grafikBasligi.Font =
                new Font("Segoe UI", 14, FontStyle.Bold);

            chartPuan.Titles.Add(grafikBasligi);

            // Chart aracının görünmesini sağlar.
            chartPuan.Visible = true;

            // Chart aracını diğer araçların önüne getirir.
            chartPuan.BringToFront();

            // Grafiğin yeniden çizilmesini sağlar.
            chartPuan.Invalidate();
        }


        // ========================================
        // 5. DOSYALAMA İŞLEMLERİ
        // ========================================

        private void btnDosyaKaydet_Click(
            object sender, EventArgs e)
        {
            // Dosyanın kaydedileceği yeri seçmek için
            // bir pencere oluşturur.
            using (SaveFileDialog dosyaPenceresi =
                new SaveFileDialog())
            {
                // Dosyanın TXT biçiminde kaydedilmesini sağlar.
                dosyaPenceresi.Filter =
                    "Metin Dosyası (*.txt)|*.txt";

                // Dosyanın önerilen adını belirler.
                dosyaPenceresi.FileName =
                    "RenkTuzagi_Sonuc.txt";

                // Dosya kaydetme penceresinin başlığını belirler.
                dosyaPenceresi.Title =
                    "Oyun Sonucunu Kaydet";

                // Kullanıcı Kaydet butonuna bastıysa çalışır.
                if (dosyaPenceresi.ShowDialog() == DialogResult.OK)
                {
                    // Dosyanın içine yazılacak metni hazırlar.
                    string sonucMetni =
                        "RENK TUZAĞI - OYUN SONUCU\n" +
                        "------------------------------\n" +
                        "Oyuncu: " + kullaniciAdi + "\n" +
                        "Tarih: " +
                        DateTime.Now.ToString("dd.MM.yyyy HH:mm") +
                        "\n" +
                        "1. Seviye Puanı: " + seviye1Puan + "/30\n" +
                        "2. Seviye Puanı: " + seviye2Puan + "/30\n" +
                        "Toplam Puan: " + toplamPuan + "/60\n";

                    try
                    {
                        // Hazırlanan metni seçilen dosyaya yazar.
                        // UTF8, Türkçe karakterlerin düzgün yazılmasını sağlar.
                        File.WriteAllText(
                            dosyaPenceresi.FileName,
                            sonucMetni,
                            Encoding.UTF8);

                        MessageBox.Show(
                            "Oyun sonucu dosyaya kaydedildi!");
                    }
                    catch (Exception hata)
                    {
                        // Dosya kaydedilemezse hata mesajını gösterir.
                        MessageBox.Show(
                            "Dosya kaydedilemedi.\n" +
                            hata.Message);
                    }
                }
            }
        }


        // ========================================
        // 6. FORM GEÇİŞ İŞLEMLERİ
        // ========================================

        private void btnTekrarOyna_Click(
            object sender, EventArgs e)
        {
            // Oyun formuna tekrar oynama isteğini gönderir.
            this.DialogResult = DialogResult.OK;

            // Sonuç formunu kapatır.
            this.Close();
        }

        private void btnCikis_Click(
            object sender, EventArgs e)
        {
            // Oyun formuna çıkış isteğini gönderir.
            this.DialogResult = DialogResult.Cancel;

            // Sonuç formunu kapatır.
            this.Close();
        }
    }
}