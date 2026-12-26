using System;
using System.Windows.Forms;

namespace RenkTuzagi
{
    public partial class KayitForm : Form
    {
        // ========================================
        // 1. FORM BAŞLANGIÇ İŞLEMLERİ
        // ========================================

        public KayitForm()
        {
            InitializeComponent();

            // Butonlara tıklandığında çalışacak metotları belirler.
            btnKayitOl.Click += btnKayitOl_Click;
            btnGeri.Click += btnGeri_Click;
        }

        public KayitForm(string kullaniciAdi) : this()
        {
            // Giriş formundan gelen kullanıcı adını kutuya yazar.
            txtKullaniciAdi.Text = kullaniciAdi;
        }


        // ========================================
        // 2. KULLANICI KAYIT İŞLEMLERİ
        // ========================================

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            // Boş bırakılan alan olup olmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre) ||
                string.IsNullOrWhiteSpace(sifreTekrar))
            {
                MessageBox.Show("Lütfen bütün alanları doldurunuz.");
                return;
            }

            // İki şifrenin aynı olup olmadığını kontrol eder.
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle aynı değil.");
                return;
            }

            // Şifrenin en az 6 karakter olmasını sağlar.
            if (sifre.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır.");
                return;
            }

            // Kullanıcıyı veritabanına kaydeder.
            bool kayitBasarili =
                Veritabani.KullaniciKaydet(kullaniciAdi, sifre);

            if (kayitBasarili)
            {
                MessageBox.Show(
                    "Kayıt başarılı! Artık giriş yapabilirsiniz.");

                // Kayıt formunu kapatır.
                this.Close();
            }
            else
            {
                MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.");
            }
        }


        // ========================================
        // 3. FORM GEÇİŞ İŞLEMLERİ
        // ========================================

        private void btnGeri_Click(object sender, EventArgs e)
        {
            // Kayıt formunu kapatıp giriş ekranına döner.
            this.Close();
        }
    }
}