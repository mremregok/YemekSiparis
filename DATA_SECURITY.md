# 🔐 Veri Güvenliği ve Yedekleme Kılavuzu

## 📦 Yedekleme Stratejisi

### Otomatik Yedekleme (Önerilen)

#### Windows için PowerShell Script
Kaydet: `backup-data.ps1`

```powershell
# Yedekleme Ayarları
$dataPath = "D:\Tryout\SultanYemekSoylemeAraci\YemekSiparis\YemekSiparis\Data"
$backupPath = "D:\Backups\YemekSiparis"
$date = Get-Date -Format "yyyy-MM-dd_HHmm"
$backupFile = "$backupPath\backup_$date.zip"

# Backup klasörü yoksa oluştur
if (-not (Test-Path $backupPath)) {
    New-Item -ItemType Directory -Path $backupPath
}

# Zip olarak yedekle
Compress-Archive -Path "$dataPath\*" -DestinationPath $backupFile -Force

# 30 günden eski yedekleri sil
Get-ChildItem $backupPath -Filter "backup_*.zip" | 
    Where-Object { $_.CreationTime -lt (Get-Date).AddDays(-30) } | 
    Remove-Item

Write-Host "Yedekleme tamamlandı: $backupFile"
```

**Zamanlanmış Görev Oluşturma:**
```powershell
# Windows Task Scheduler ile her gün saat 18:00'de çalışacak
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" -Argument "-File C:\Scripts\backup-data.ps1"
$trigger = New-ScheduledTaskTrigger -Daily -At 6PM
Register-ScheduledTask -TaskName "YemekSiparis_Backup" -Action $action -Trigger $trigger
```

#### Linux için Bash Script
Kaydet: `backup-data.sh`

```bash
#!/bin/bash

# Yedekleme Ayarları
DATA_PATH="/var/www/YemekSiparis/Data"
BACKUP_PATH="/backups/YemekSiparis"
DATE=$(date +%Y-%m-%d_%H%M)
BACKUP_FILE="$BACKUP_PATH/backup_$DATE.tar.gz"

# Backup klasörü yoksa oluştur
mkdir -p "$BACKUP_PATH"

# Tar.gz olarak yedekle
tar -czf "$BACKUP_FILE" -C "$DATA_PATH" .

# 30 günden eski yedekleri sil
find "$BACKUP_PATH" -name "backup_*.tar.gz" -mtime +30 -delete

echo "Yedekleme tamamlandı: $BACKUP_FILE"
```

**Cron Job Oluşturma:**
```bash
# Crontab düzenle
crontab -e

# Her gün saat 18:00'de çalıştır
0 18 * * * /home/user/scripts/backup-data.sh
```

### Manuel Yedekleme

#### Windows
```powershell
# Data klasörünü kopyala
Copy-Item -Path "Data" -Destination "D:\Backups\Data_$(Get-Date -Format 'yyyy-MM-dd')" -Recurse
```

#### Linux
```bash
# Data klasörünü kopyala
cp -r Data /backups/Data_$(date +%Y-%m-%d)
```

## 🔒 Veri Şifreleme

### 7-Zip ile Şifreli Yedekleme

```powershell
# PowerShell
$password = "GÜÇLÜ_ŞİFRE_BURAYA"
7z a -p$password -mhe=on "backup_encrypted.7z" "Data\"
```

```bash
# Linux
7z a -pGÜÇLÜ_ŞİFRE -mhe=on backup_encrypted.7z Data/
```

### GPG ile Şifreleme

```bash
# Yedekleme dosyasını şifrele
gpg --symmetric --cipher-algo AES256 backup.tar.gz

# Şifreyi çöz
gpg --decrypt backup.tar.gz.gpg > backup.tar.gz
```

## 📊 Veri Temizliği

### Otomatik Temizlik
Uygulama her açılışta eski siparişleri otomatik siler. Ancak yedeklerde kalabilir.

### Manuel Temizlik Script
`clean-old-data.ps1`:

```powershell
# 30 günden eski yedekleri temizle
$backupPath = "D:\Backups\YemekSiparis"
Get-ChildItem $backupPath -Filter "*.zip" | 
    Where-Object { $_.CreationTime -lt (Get-Date).AddDays(-30) } | 
    Remove-Item -Force

Write-Host "Eski yedekler temizlendi"
```

## 🔄 Geri Yükleme

### Yedekten Geri Yükleme

```powershell
# Windows
$backupFile = "D:\Backups\YemekSiparis\backup_2025-10-27.zip"
$restorePath = "D:\Tryout\SultanYemekSoylemeAraci\YemekSiparis\YemekSiparis\Data"

# Mevcut veriyi yedekle (ihtiyaten)
Rename-Item $restorePath "$restorePath.old"

# Yedekten geri yükle
Expand-Archive -Path $backupFile -DestinationPath $restorePath
```

```bash
# Linux
BACKUP_FILE="/backups/YemekSiparis/backup_2025-10-27.tar.gz"
RESTORE_PATH="/var/www/YemekSiparis/Data"

# Mevcut veriyi yedekle
mv "$RESTORE_PATH" "$RESTORE_PATH.old"

# Yedekten geri yükle
mkdir -p "$RESTORE_PATH"
tar -xzf "$BACKUP_FILE" -C "$RESTORE_PATH"
```

## 🗄️ Yedekleme Best Practices

### 3-2-1 Kuralı
- **3 kopya**: Orijinal + 2 yedek
- **2 farklı ortam**: Farklı diskler/sistemler
- **1 dış lokasyon**: Bulut veya farklı fiziksel konum

### Önerilen Strateji
1. **Günlük**: Local disk yedekleme
2. **Haftalık**: Harici disk yedekleme
3. **Aylık**: Bulut yedekleme (şifreli)

## ☁️ Bulut Yedekleme Örnekleri

### OneDrive/Google Drive
```powershell
# OneDrive klasörüne kopyala
$oneDrivePath = "$env:OneDrive\Backups\YemekSiparis"
Copy-Item -Path "backup.zip" -Destination $oneDrivePath
```

### AWS S3
```bash
# AWS CLI ile S3'e yükle
aws s3 cp backup.tar.gz s3://my-bucket/yemeksiparis/backup_$(date +%Y-%m-%d).tar.gz
```

### Azure Blob Storage
```powershell
# Azure CLI
az storage blob upload --account-name mystorageaccount --container-name backups --name backup.zip --file backup.zip
```

## 🔍 Yedek Doğrulama

### Yedek İçeriğini Kontrol Et

```powershell
# ZIP içeriğini listele
Get-ChildItem "backup.zip" | Select-Object -ExpandProperty Name
```

```bash
# TAR içeriğini listele
tar -tzf backup.tar.gz
```

### Yedek Bütünlüğü Kontrolü

```bash
# MD5 hash oluştur
md5sum backup.tar.gz > backup.tar.gz.md5

# Hash'i kontrol et
md5sum -c backup.tar.gz.md5
```

## 🚨 Acil Durum Planı

### Veri Kaybı Durumunda

1. **Panik yapmayın** - Sistemi durdurun
2. **En son yedeği bulun**
3. **Yedek bütünlüğünü kontrol edin**
4. **Test ortamında geri yükleyin**
5. **Doğrulama yapın**
6. **Üretim ortamına deploy edin**

### Yedek Test Programı

**Aylık test:**
```powershell
# Yedekten test geri yükleme
$testPath = "C:\Temp\YemekSiparis_Test"
Expand-Archive -Path $latestBackup -DestinationPath $testPath
Test-Path "$testPath\orders.json"  # Dosya var mı?
```

## 📝 Yedekleme Log Örneği

`backup-log.txt`:
```
2025-10-27 18:00:00 - Yedekleme başladı
2025-10-27 18:00:05 - orders.json (2.5 KB) yedeklendi
2025-10-27 18:00:05 - menu.json (1.2 KB) yedeklendi
2025-10-27 18:00:06 - Toplam: 3.7 KB
2025-10-27 18:00:06 - Yedekleme başarılı: backup_2025-10-27.zip
2025-10-27 18:00:07 - Eski yedekler temizlendi (5 dosya)
```

## 🔐 Güvenlik Kontrol Listesi

- [ ] Yedekleme scripti çalışıyor
- [ ] Otomatik yedekleme zamanlandı
- [ ] Yedekler şifreleniyor
- [ ] 3-2-1 kuralı uygulanıyor
- [ ] Aylık yedek testi yapılıyor
- [ ] Eski yedekler temizleniyor
- [ ] Yedek erişimi sınırlı
- [ ] Geri yükleme prosedürü test edildi

---

**Önemli**: Bu dokümanı güncel tutun ve ekip üyeleriyle paylaşın!

