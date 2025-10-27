# Sultan Yemek Sipariş Uygulaması

Modern ASP.NET Core Razor Pages tabanlı yemek sipariş yönetim sistemi. Yapay zeka ile geliştirildi, tamamen hobi amaçlıdır. (Claude 4.5 sonnet)

## 🎯 Özellikler

- **Menü Yönetimi**: Günlük menüyü kolayca kopyala-yapıştır ile yükleyin
- **Sipariş Alma**: Kullanıcılar web üzerinden sipariş girebilir
- **Otomatik Temizlik**: Eski tarihli siparişler otomatik olarak temizlenir
- **Sipariş Saati Kontrolü**: Belirlenen saattan sonra sipariş alımı otomatik kapanır
- **Tekil Sipariş**: Aynı ad-soyad ile birden fazla sipariş verilemez
- **Dışa Aktarma**: Siparişleri TXT dosyası olarak indirin
- **Panoya Kopyala**: Siparişleri tek tıkla panoya kopyalayın
- **JSON Depolama**: Tüm veriler yerel JSON dosyalarında saklanır
- **Responsive Tasarım**: Mobil uyumlu Bootstrap 5 arayüz
- **Toast Bildirimler**: Modern ve kullanıcı dostu bildirim sistemi (5 saniye otomatik kapanma)
- **Güvenlik**: Antiforgery token ile CSRF koruması

## 📋 Kategoriler

Menü 4 kategori içerir:
- 🍖 Ana Yemekler
- 🫒 Zeytinyağlılar
- 🥗 Salatalar
- 🍽️ Mezeler

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- .NET 9.0 SDK veya üzeri
- Windows/Linux/macOS

### Çalıştırma
```bash
# Proje klasörüne gidin
cd YemekSiparis

# Paketleri yükleyin
dotnet restore

# Uygulamayı çalıştırın
dotnet run
```

Tarayıcınızda otomatik olarak açılacaktır (genellikle https://localhost:5001)

### Derleme
```bash
dotnet build
```

### Yayınlama
```bash
dotnet publish -c Release -o ./publish
```

## 📖 Kullanım

### 1. Menü Ekleme
1. "📋 Menü Yönetimi" sayfasına gidin
2. Menü tarihini seçin
3. Her kategori için yemekleri satır satır yapıştırın
4. "💾 Menüyü Kaydet" butonuna tıklayın

### 2. Sipariş Verme
1. Ana sayfada sipariş formu sağ tarafta
2. Ad Soyad alanını doldurun (Her isim sadece bir kez sipariş verebilir)
3. Sipariş detaylarını yazın (menüden bakarak)
4. "✅ Siparişi Kaydet" butonuna tıklayın
5. Başarılı toast mesajı görünür

### 3. Siparişleri Görüntüleme
1. "📄 Siparişler" sayfasına gidin
2. Tüm bugünkü siparişleri görüntüleyin
3. **TXT İndir**: Dosya olarak kaydedin
4. **Panoya Kopyala**: Hızlı paylaşım için

## ⚙️ Yapılandırma

### appsettings.json
```json
{
  "DataProtectionKey": "ÖZEL_GÜVENLİK_ANAHTARI",
  "OrderSettings": {
    "DeadlineHour": 11,
    "DeadlineMinute": 30,
    "PriceInfo": "3 çeşit 270, 5 çeşit 300 TL. Kredi kartı ve yemek kartı geçiyor",
    "DeadlineWarning": "Yemeklerin gecikmemesi için siparişler en geç {0} saatine kadar alınacaktır..."
  }
}
```

#### Ayarlanabilir Değerler:
- **DataProtectionKey**: CSRF token şifreleme anahtarı
- **DeadlineHour**: Sipariş kapanış saati (0-23)
- **DeadlineMinute**: Sipariş kapanış dakikası (0-59)
- **PriceInfo**: Fiyat bilgisi metni
- **DeadlineWarning**: Uyarı mesajı ({0} yerine saat otomatik gelir)

## 💾 Veri Depolama

- `Data/menu.json` - Güncel menü bilgileri
- `Data/orders.json` - Bugünkü siparişler (eski siparişler otomatik temizlenir)

## 📄 Sipariş Çıktı Formatı

```
---Ahmet Yılmaz---
Ana Yemek: İzmir Köfte
Salata: Karışık Salata
Meze: Haydari

---Ayşe Kaya---
Ana Yemek: Köri Soslu Tavuk
Zeytinyağlı: Pırasa
```

## 🔒 Güvenlik Özellikleri

- ✅ **Antiforgery Token**: CSRF saldırılarına karşı koruma
- ✅ **Data Protection**: Güvenli token şifreleme
- ✅ **Tekil Sipariş**: Aynı ad-soyad ile mükerrer sipariş engelleme
- ✅ **Sipariş Saati Kontrolü**: Belirlenen saatten sonra sipariş engelleme
- ✅ **Local Storage**: Veriler sadece sunucuda tutulur

## 🎨 Kullanıcı Deneyimi

- 📱 **Responsive**: Tüm cihazlarda mükemmel görünüm
- 🎨 **Modern UI**: Bootstrap 5 ile şık tasarım
- 🍞 **Toast Bildirimler**: 5 saniye otomatik kapanan bildirimler
- 💡 **Bilgilendirici**: Fiyat ve sipariş saati uyarıları
- 🚦 **Durum Göstergeleri**: Sipariş durumu görsel gösterimi

## 🛠️ Teknolojiler

- ASP.NET Core 9.0
- Razor Pages
- Bootstrap 5
- jQuery
- Newtonsoft.Json
- C# 13

## 🌐 Sayfalar

- **/** - Ana sayfa (Sipariş verme ve menü görüntüleme)
- **/MenuManagement** - Menü yönetim paneli
- **/Orders** - Sipariş görüntüleme ve dışa aktarma

## 📝 Önemli Notlar

- Siparişler sadece bugünün tarihinde tutulur
- Her gün otomatik olarak eski siparişler temizlenir
- Aynı ad-soyad ile sadece bir sipariş verilebilir
- Belirlenen saatten sonra sistem otomatik kapanır
- Menü istediğiniz zaman güncellenebilir
- Tüm işlemler sunucu tarafında gerçekleşir
- Internet bağlantısı gerekmez (local çalışır)

## 🎯 Sipariş Kuralları

1. ⏰ **Son Sipariş Saati**: Ayarlanabilir (varsayılan 11:30)
2. 👤 **Tekil İsim**: Bir kişi sadece bir sipariş verebilir
3. 🔄 **Günlük Reset**: Her gün eski siparişler otomatik temizlenir
4. 🔒 **Güvenli**: CSRF koruması ile güvenli sipariş

## 🆘 Sorun Giderme

### Sipariş veremiyorum
- Saat kontrolünü yapın (11:30 geçmiş olabilir)
- Aynı ad-soyad ile daha önce sipariş verilmiş olabilir
- Tarayıcı konsolunu kontrol edin (F12)

### Toast mesajlar görünmüyor
- jQuery ve Bootstrap yüklendiğinden emin olun
- Tarayıcı konsolunda hata var mı kontrol edin

### Antiforgery hatası
- Sayfayı yenileyin (F5)
- Çerezleri temizleyin
- DataProtectionKey ayarını kontrol edin

## 📞 Destek

Sorun yaşarsanız loglara bakın veya uygulamayı yeniden başlatın.

## 📜 Lisans

Bu proje özel kullanım içindir.
