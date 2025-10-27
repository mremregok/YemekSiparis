# ⚠️ KVKK UYARI - KİŞİSEL VERİLERİN KORUNMASI

## 🔒 Önemli Güvenlik Bilgileri

Bu uygulama kişisel verileri (ad-soyad, sipariş detayları) işlemektedir. KVKK (Kişisel Verilerin Korunması Kanunu) kapsamında aşağıdaki kurallara dikkat edilmelidir.

## 📋 Korunan Veri Tipleri

### 1. Kişisel Veriler
- **Ad Soyad** bilgileri (orders.json)
- **Sipariş detayları** (orders.json)
- **Sipariş saatleri** (orders.json)

### 2. Hassas Dosyalar
- `Data/menu.json` - Menü bilgileri
- `Data/orders.json` - **KİŞİSEL VERİ İÇERİR** ⚠️
- `Siparisler_*.txt` - Dışa aktarılan sipariş dosyaları
- `Data/keys/` - Data Protection anahtarları

## 🚫 Git'e Gitmemesi Gerekenler

`.gitignore` dosyasında aşağıdaki dosya ve klasörler **ENGELLENMİŞTİR**:

```
Data/                    # Tüm veri klasörü
menu.json               # Menü JSON dosyası
orders.json             # ⚠️ KİŞİSEL VERİ
Siparisler_*.txt        # Sipariş çıktıları
keys/                   # Şifreleme anahtarları
```

## ✅ Yapılması Gerekenler

### Geliştirme Ortamında
1. **Asla** gerçek kişi isimleri kullanmayın
2. Test için: "Test Kullanıcı 1", "Deneme İsim" gibi isimler kullanın
3. `orders.json` dosyasını Git'e eklemeyin
4. Geliştirme tamamlandıktan sonra `Data/` klasörünü temizleyin

### Üretim Ortamında
1. **Data klasörünü** düzenli yedekleyin (Git harici)
2. **Şifreli** yedekleme yapın
3. **Yedekleme rotasyonu** uygulayın (örn: 30 gün)
4. **Eski siparişleri** düzenli silin (uygulama otomatik siliyor)
5. **Fiziksel erişim** güvenliğini sağlayın

## 🔐 Güvenlik Önlemleri

### Uygulama Seviyesinde
- ✅ Antiforgery Token (CSRF koruması)
- ✅ Günlük otomatik veri temizliği
- ✅ Data Protection ile şifreleme
- ✅ Local storage (internet bağlantısı gerektirmiyor)

### Sistem Seviyesinde
- 🔒 Sunucu erişimini sınırlayın
- 🔒 Güçlü şifreler kullanın
- 🔒 Firewall kuralları yapılandırın
- 🔒 Düzenli güvenlik güncellemeleri

## 📊 Veri Saklama Süresi

- **Siparişler**: Sadece sipariş günü (otomatik silinir)
- **Menü**: Manuel güncelleme gerekir
- **Loglar**: Uygulamaya bağlı (ayarlanabilir)

## 🗑️ Veri Silme

### Otomatik Silme
Uygulama her açılışta önceki günlere ait siparişleri otomatik siler.

### Manuel Silme
```bash
# Tüm siparişleri temizle
cd YemekSiparis
rm -rf Data/orders.json

# Menüyü temizle
rm -rf Data/menu.json

# Tüm veriyi temizle
rm -rf Data/
```

## 📝 KVKK Uyumluluk Kontrol Listesi

- [ ] `.gitignore` dosyası güncel
- [ ] `Data/` klasörü Git'te yok
- [ ] Gerçek kişi verileri test ortamında kullanılmıyor
- [ ] Yedekleme stratejisi mevcut
- [ ] Sunucu güvenliği sağlanmış
- [ ] Veri saklama süresi belirlenmiş
- [ ] Kullanıcılar veri işleme hakkında bilgilendirilmiş

## ⚖️ Yasal Sorumluluk

Bu uygulamayı kullanarak KVKK'ya uygun davranma sorumluluğunu kabul etmiş olursunuz. Kişisel verilerin korunması konusunda gerekli önlemleri almanız gerekmektedir.

## 📞 Önemli Hatırlatmalar

1. **ASLA** `Data/orders.json` dosyasını Git'e eklemeyin
2. **ASLA** gerçek kişi verilerini test için kullanmayın
3. **ASLA** yedekleri şifrelenmemiş paylaşmayın
4. **HER ZAMAN** günlük siparişleri kontrol edin
5. **HER ZAMAN** yedekleme yapın (Git harici)

## 🔍 Veri İhlali Durumunda

1. Derhal sistemi kapatın
2. Etkilenen kişileri bilgilendirin
3. Kişisel Verileri Koruma Kurumu'na bildirin (72 saat içinde)
4. Güvenlik açığını kapatın
5. Denetim raporu hazırlayın

---

**Son Güncelleme**: 2025-10-27  
**KVKK Uyumluluk Seviyesi**: Orta Risk  
**Veri Kategorisi**: Kişisel Veri (Ad-Soyad)

