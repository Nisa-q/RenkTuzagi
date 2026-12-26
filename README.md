# 🎨 Renk Tuzağı

## Projenin Amacı

Renk Tuzağı, C# Windows Forms kullanılarak geliştirilen, dikkat ve renk algısına dayalı bir oyundur. Oyuncunun ekranda gösterilen kelimenin anlamını değil, gerçek yazı rengini doğru şekilde belirlemesi amaçlanmaktadır.

## Oyun Kuralları

Oyun iki seviyeden oluşmaktadır. Her seviyede üç soru bulunmaktadır.

### 1. Seviye – Kolay

- Temel renkler kullanılır.
- Süre sınırı bulunmaz.
- Oyuncu, kelimenin gerçek yazı renginin adını seçer.

### 2. Seviye – Zor

- Daha karmaşık renkler kullanılır.
- Her soru için 5 saniye süre verilir.
- Soru kutusunun arka plan rengi değişir.
- Cevap seçeneklerinin yazı ve arka plan renkleri oyuncuyu yanıltacak şekilde düzenlenir.

Her doğru cevap 10 puandır. Oyunda alınabilecek en yüksek puan 60'tır.

## Projenin Özellikleri

- Kullanıcı kayıt ve giriş sistemi
- SQLite veritabanı
- İki farklı oyun seviyesi
- Puan hesaplama sistemi
- Timer ile süre kontrolü
- MenuStrip ile menü işlemleri
- Formlar arası veri aktarımı
- Chart ile puanların grafik üzerinde gösterilmesi
- Oyun sonuçlarının TXT dosyasına kaydedilmesi
- Oyunu yeniden başlatma

## Kullanılan Teknolojiler

- C#
- Windows Forms
- SQLite
- System.Data.SQLite
- Visual Studio
- Chart
- System.IO

## Proje Formları

| Form | Görevi |
|---|---|
| GirisForm | Kullanıcı giriş işlemleri |
| KayitForm | Yeni kullanıcı kayıt işlemleri |
| OyunForm | Oyun, sorular, süre ve puan işlemleri |
| SonucForm | Oyun sonuçları, grafik ve dosyalama işlemleri |

## Veritabanı

Projede SQLite veritabanı kullanılmaktadır.

- **Kullanicilar:** Kullanıcı bilgilerini saklar.
- **Sonuclar:** Oyuncuların seviye puanlarını, toplam puanlarını ve oyun tarihlerini saklar.

Veritabanı uygulama tarafından otomatik olarak oluşturulur. Kullanıcı şifreleri açık metin olarak saklanmaz.

## Projeyi Çalıştırma

1. GitHub üzerinden projeyi indirin veya klonlayın.
2. Visual Studio ile `RenkTuzagi.sln` dosyasını açın.
3. Gerekli NuGet paketlerini geri yükleyin.
4. F5 tuşuna basarak projeyi çalıştırın.
5. Kullanıcı kaydı oluşturup giriş yapın.
6. Oyunu başlatın.
