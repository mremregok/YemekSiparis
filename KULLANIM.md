# Kullanım Kılavuzu - Sultan Yemek Sipariş

## 🚀 Başlangıç

### Uygulamayı Çalıştırma

```bash
cd YemekSiparis
dotnet run
```

Tarayıcınızda otomatik olarak açılacak. Manuel açmak isterseniz:
- **HTTPS**: https://localhost:5001
- **HTTP**: http://localhost:5000

## 📝 Adım Adım Kullanım

### 1. İlk Kez Menü Ekleme

1. Tarayıcıda uygulamayı açın
2. Üst menüden **"📋 Menü Yönetimi"** linkine tıklayın
3. **Menü Tarihi** seçin (varsayılan bugün)
4. Her kategori için yemekleri yapıştırın

**Örnek Ana Yemekler:**
```
İzmir köfte
Köri soslu tavuk
Piliç pane
Kırep sarma
Mardin usulü içli köfte
Nohut yemeği
Beşemal soslu tavuk
Kıymalı patates
Fırın tavuk
Etli hünkar beğendi
Pirinç pilavı
Bulgur pilavı
Patates kızartması
```

**Örnek Zeytinyağlılar:**
```
Z y kabak
Pırasa
Taze fasulye
Kereviz
Yaprak sarma
```

**Örnek Salatalar:**
```
Kısır
Börülce salatası
Karışık salata
Börülce piyazı
Patates salatası
Patlıcan salatası
Bırokoli
```

**Örnek Mezeler:**
```
Atom
Kuru cacık
Y köz patlıcan
Y köz biber
Haydari
Y karışık kızartma
Y makarna
Y havuç
Rus salatası
Pembe sultan
```

5. **"💾 Menüyü Kaydet"** butonuna tıklayın
6. Otomatik olarak ana sayfaya yönlendirileceksiniz

### 2. Sipariş Verme

1. **Ana Sayfa** otomatik açılır veya üst menüden **"🏠 Ana Sayfa"** linkine tıklayın
2. Sol tarafta **menü görüntülenir**
3. Sağ tarafta **sipariş formu** var
4. **Ad Soyad** alanına isim yazın
5. **Sipariş Detayları** alanına siparişi yazın:

**Örnek Sipariş:**
```
Ana Yemek: İzmir Köfte
Zeytinyağlı: Pırasa
Salata: Karışık Salata
Meze: Haydari
```

6. **"✅ Siparişi Kaydet"** butonuna tıklayın
7. Başarılı mesajı görünecek
8. Form otomatik temizlenecek
9. **"Bugünkü Siparişler"** bölümünde sipariş görünecek

### 3. Siparişleri Görüntüleme ve Dışa Aktarma

#### Siparişleri Görüntüleme:
1. Üst menüden **"📄 Siparişler"** linkine tıklayın
2. Tüm bugünkü siparişler listelenecek
3. Her sipariş kart görünümünde
4. Alt kısımda TXT format önizlemesi var

#### TXT Dosyası Olarak İndirme:
1. Siparişler sayfasında **"💾 TXT Olarak İndir"** butonuna tıklayın
2. Tarayıcı dosyayı indirecek
3. Dosya adı: `Siparisler_2025-10-27_1430.txt`
4. Dosya formatı:
```
---Ahmet Yılmaz---
Ana Yemek: İzmir Köfte
Zeytinyağlı: Pırasa

---Ayşe Demir---
Ana Yemek: Köri Soslu Tavuk
Salata: Karışık Salata

```

#### Panoya Kopyalama:
1. Siparişler sayfasında **"📋 Panoya Kopyala"** butonuna tıklayın
2. Başarı mesajı göreceksiniz
3. İndirilen TXT formatındaki tüm siparişler panoya kopyalanmış olur
4. Artık herhangi bir yere yapıştırabilirsiniz:
   - WhatsApp
   - E-posta
   - Word belgesi
   - Excel
   - Not defteri

### 4. Menü Güncelleme

1. Üst menüden **"📋 Menü Yönetimi"** linkine tıklayın
2. Mevcut menü otomatik yüklenecek
3. İstediğiniz değişikliği yapın
4. **"💾 Menüyü Kaydet"** butonuna tıklayın
5. Ana sayfaya yönlendirilecek ve yeni menü görünecek

### 5. Otomatik Temizlik

- **Her gün** uygulamayı ilk açtığınızda eski tarihli siparişler otomatik silinir
- Sadece **bugünün siparişleri** gösterilir ve işlenir
- Menü tarihe bağlı değildir, dilediğiniz tarih için menü oluşturabilirsiniz

## 💡 İpuçları ve Püf Noktaları

### Hızlı Menü Girişi
- Menüyü başka bir yerden (Excel, Word, PDF) kopyalarken:
  - Her yemek ayrı satırda olmalı
  - Boş satırlar otomatik temizlenir
  - Başlıkları eklemeyin (Menümüz, MEZELER vb.), sadece yemek isimleri

### Sipariş Formatı
Sipariş verirken istediğiniz formatı kullanabilirsiniz:

**Detaylı Format:**
```
Ana Yemek: İzmir Köfte
Zeytinyağlı: Pırasa (az)
Salata: Karışık Salata (sosuz)
Meze: Haydari
Not: Acı olmasın, ekmek ekstra
```

**Kısa Format:**
```
İzmir Köfte
Pırasa
Karışık Salata
Haydari
```

**Liste Format:**
```
1. Ana Yemek: İzmir Köfte
2. Zeytinyağlı: Pırasa
3. Salata: Karışık Salata
```

### Toplu İşlemler
- Günün sonunda **tüm siparişleri tek seferde** indirebilirsiniz
- Veya **doğrudan WhatsApp/E-posta**'ya panoya kopyalayıp yapıştırın
- İndirilen TXT dosyasını saklayarak **arşiv oluşturabilirsiniz**

### Çoklu Kullanıcı
- Aynı ağdaki farklı bilgisayarlardan erişilebilir
- Server IP'sini paylaşarak diğer kullanıcıların da sipariş vermesini sağlayın
- Örnek: `http://192.168.1.100:5000`

## 🔧 Sorun Giderme

### "Menü yüklenmedi" yazıyorsa
- İlk kez açıldığında normaldir
- Menü Yönetimi sayfasından menü ekleyin
- Menü eklendikten sonra ana sayfayı yenileyin

### Sipariş kaydedilmiyor
- **Ad Soyad** ve **Sipariş Detayları** alanlarının dolu olduğundan emin olun
- Herhangi bir hata mesajı varsa ekranda görünecektir
- Tarayıcı konsolunu kontrol edin (F12)

### Eski siparişler görünüyorsa
- Sayfayı yenileyin (F5)
- Uygulamayı durdurup yeniden başlatın
- Otomatik temizlik sayfa yüklendiğinde çalışır

### Panoya kopyalama çalışmıyorsa
- Modern tarayıcılar (Chrome, Edge, Firefox) kullanın
- HTTPS üzerinden erişin
- Tarayıcı izinlerini kontrol edin

### Siparişler kayboluyorsa
- `Data` klasöründeki JSON dosyaları kontrol edin
- Yedekleme için `Data` klasörünü düzenli olarak kopyalayın

## 📞 Veri Yedekleme

### Manuel Yedekleme
1. Uygulama klasöründe `Data` klasörü var
2. İçindeki dosyalar:
   - `menu.json` - Menü verisi
   - `orders.json` - Sipariş verisi
3. Bu klasörü düzenli olarak yedekleyin

### Yedek Geri Yükleme
1. Uygulamayı durdurun
2. Yedeklediğiniz `Data` klasörünü kopyalayın
3. Uygulamayı yeniden başlatın

## 🌐 Uzaktan Erişim

### Aynı Ağdan Erişim
1. Sunucu IP adresini bulun:
   ```bash
   ipconfig  # Windows
   ifconfig  # Linux/Mac
   ```
2. Diğer cihazlardan şu adresi açın:
   ```
   http://SUNUCU_IP:5000
   ```

### Port Değiştirme
`Properties/launchSettings.json` dosyasından port ayarlarını değiştirebilirsiniz.

## 📱 Mobil Erişim

- Uygulama mobil uyumludur (responsive)
- Aynı ağdaki telefonlardan erişilebilir
- Sunucu IP:PORT adresini telefonun tarayıcısında açın

## ⚙️ Gelişmiş Ayarlar

### Log Dosyaları
Sorun yaşarsanız, uygulama çalışırken konsol çıktısını kontrol edin.

### JSON Dosyalarını Manuel Düzenleme
Gerekirse JSON dosyalarını manuel olarak düzenleyebilirsiniz (uygulama kapalıyken).

## 📊 Performans

- Yüzlerce sipariş için optimize edilmiştir
- Hafif ve hızlı çalışır
- Internet bağlantısı gerektirmez
- Düşük sistem gereksinimleri

## 🎓 Klavye Kısayolları

Tarayıcı standart kısayolları:
- `F5` - Sayfayı yenile
- `Ctrl + R` - Sayfayı yenile
- `F12` - Geliştirici araçları (sorun giderme için)
- `Ctrl + Shift + Del` - Önbellek temizle (gerekirse)

