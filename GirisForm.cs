using System;
using System.Windows.Forms;

namespace RenkTuzagi
{
    public partial class GirisForm : Form
    {
        // ========================================
        // 1. FORM BAŞLANGIÇ İŞLEMLERİ
        // ========================================

        public GirisForm()
        {
            InitializeComponent();

            btnGirisYap.Click += btnGirisYap_Click;
            btnKayitOl.Click += btnKayitOl_Click;
        }


        // ========================================
        // 2. KULLANICI GİRİŞ İŞLEMLERİ
        // ========================================

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            // Kullanıcı adı veya şifre boşsa uyarı verir.
            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show(
                    "Lütfen kullanıcı adı ve şifrenizi giriniz.");

                return;
            }

            // Kullanıcı bilgilerini veritabanında kontrol eder.
            int kullaniciId =
                Veritabani.GirisYap(kullaniciAdi, sifre);

            // Kullanıcı kayıtlı değilse kayıt olmayı önerir.
            if (kullaniciId == -1)
            {
                DialogResult cevap = MessageBox.Show(
                    "Bu kullanıcı adı kayıtlı değil.\n" +
                    "Kayıt olmak ister misiniz?",
                    "Kullanıcı bulunamadı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (cevap == DialogResult.Yes)
                {
                    KayitFormAc(kullaniciAdi);
                }
            }

            // Şifre yanlışsa uyarı verir.
            else if (kullaniciId == 0)
            {
                MessageBox.Show("Şifreniz yanlış.");

                txtSifre.Clear();
                txtSifre.Focus();
            }

            // Giriş başarılıysa oyun ekranını açar.
            else
            {
                MessageBox.Show("Giriş başarılı!");

                // Kullanıcının ID numarasını ve adını gönderir.
                OyunForm oyunForm =
                    new OyunForm(kullaniciId, kullaniciAdi);

                this.Hide();

                oyunForm.ShowDialog();

                this.Show();

                txtSifre.Clear();
            }
        }


        // ========================================
        // 3. KAYIT FORMUNA GEÇİŞ İŞLEMLERİ
        // ========================================

        private void KayitFormAc(string kullaniciAdi)
        {
            KayitForm kayitForm =
                new KayitForm(kullaniciAdi);

            kayitForm.ShowDialog();

            txtSifre.Clear();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            KayitFormAc(txtKullaniciAdi.Text.Trim());
        }
    }
}