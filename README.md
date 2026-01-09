# BDE Log Okuyucu - Excel Dönüþtürücü

Profesyonel BDE (CNC Makine) log dosyalarýný Excel formatýna dönüþtüren Windows masaüstü uygulamasý.

## ?? Özellikler

### Ana Ýþlevler
- ? **BDE Log ? Excel**: .log dosyalarýný otomatik olarak .xlsx formatýna çevirme
- ? **Log Birleþtirme**: Birden fazla log dosyasýný tek bir Excel'de birleþtirme
- ? **Tarih Filtreleme**: Belirli tarih aralýðýndaki verileri filtreleme
- ? **Otomatik Yeniden Adlandýrma**: Excel dosyalarýný ilk-son tarihlerine göre otomatik adlandýrma
- ? **Renk Kodlama**: Farklý kategori ve statülere göre satýrlarý renklendirme

### Terminal Modu (Komut Satýrý)
- ? **Otomatik Ýþleme**: `BDEReadWinForms.exe -a` komutuyla arka planda iþlem yapma
- ? **Zamanlý Ýþlem**: Windows Task Scheduler ile otomatik rapor oluþturma
- ? **Çýktý Kontrol**: Terminal modunun baþarýlý/baþarýsýz olmasýný .csv log dosyasýndan izleme
- ? **Çok Dosya Desteði**: Log klasöründeki tüm *bde* dosyalarýný otomatik birleþtirme

### Yapýlandýrma Seçenekleri
- ?? **Rapor Aralýðý**: Hepsi, Günlük, Haftalýk, Aylýk
- ?? **Terminal Ayarlarý**: Log ve rapor klasörü seçimi
- ?? **Otomatik Kapama**: Terminal modundan baþarýlý iþlemde otomatik çýkýþ
- ?? **Günlükleme**: Terminal iþlemlerinin .csv log dosyasýnda kaydedilmesi

## ?? Sistem Gereksinimleri

- **Ýþletim Sistemi**: Windows 7 veya sonrasý (32/64 bit)
- **.NET Framework**: .NET Framework 4.0+
- **RAM**: En az 512 MB
- **Disk Alaný**: En az 50 MB

## ?? Kurulum

### Gerekli Dosyalar
```
BDEReadWinForms.exe          - Ana uygulama
BDEReadWinForms.exe.config   - Yapýlandýrma dosyasý
ClosedXML.dll                - Excel iþlemleri için kütüphane
DocumentFormat.OpenXml.dll   - OpenXML formatý desteði
CNC_Log_to_Excel.ico         - Uygulama simgesi (Resources klasörü içinde)
```

### Adýmlar
1. Release dosyalarýný indirin veya derleyin
2. Tüm dosyalarý ayný klasöre yerleþtirin
3. `BDEReadWinForms.exe` dosyasýný çalýþtýrýn

## ?? Kullaným

### GUI Modu (Grafik Arayüz)

```bash
BDEReadWinForms.exe
```

1. **Log dosyasý seçin**: "Seç..." butonuyla .log dosyasýný seçin
2. **Çýktý yolunu belirleyin**: Excel dosyasýnýn kaydedileceði yeri seçin
3. **(Ýsteðe baðlý) Tarih filtresi**: "Tarih aralýðý filtrele" ile belirli tarihleri seçin
4. **Baþlat**: "Baþlat" butonuyla iþlemi baþlatýn

### Terminal Modu (Otomatik)

```bash
# Otomatik mod (uzun format)
BDEReadWinForms.exe -auto

# Otomatik mod (kýsa format)
BDEReadWinForms.exe -a
```

**Ön Koþul**: Terminal Ayarlarý menüsünden log klasörü ve rapor çýktý klasörü yapýlandýrýlmýþ olmalýdýr.

### Terminal Ayarlarý

**Menü**: Ayarlar ? Terminal Ayarlarý

- **Loglar Nerede**: Log dosyalarýnýn bulunduðu klasör
- **Rapor Kayýt Yeri**: Excel dosyalarýnýn kaydedileceði klasör
- **Rapor Aralýðý**: 
  - Hepsi: Tüm kayýtlarý iþle
  - Günlük: Son 1 gün
  - Haftalýk: Son 7 gün (varsayýlan)
  - Aylýk: Son 30 gün
- **Baþarýlý iþlemlerden sonra kapat**: Terminal penceresi otomatik kapanýr
- **Günlüklemeyi etkinleþtir**: Terminal_Log-2025.csv dosyasýna iþlem kaydý yazýlýr

## ?? Excel Çýktýsý

### Sütunlar
| Hafta | Tarih | Saat | Ncp Dosya Adý | Parça Adý (LZR) | Parça Adý (IFS) | Parça Sayýsý | Cut Time | Plaka Ölçüsü |
|-------|-------|------|---------------|-----------------|-----------------|--------------|----------|-------------|

### Renk Kodlama
- ?? **Mavi**: Standart parça (IFS)
- ?? **Yeþil**: CommonCutPart
- ?? **Kýrmýzý**: PARCA_ADI_YOK (bilinmeyen parça)
- ?? **Turuncu**: ResidualSheetCuts / SkeletonCut

## ?? Terminal Log Dosyasý

**Konum**: Uygulamanýn bulunduðu klasör ? `Terminal_Log-2025.csv`

**Format**: Noktalý virgülle ayrýlmýþ (;)

```
Baþlama Tarihi;Baþlama Saati;Bitiþ Saati;Log Klasörü;Rapor Çýktý Klasörü;Dosya Adý;Sonuç
25.12.2025;14:30:26;14:30:43;C:\Logs;C:\Reports;BDE_25.12.25-14.30.xlsx;? BAÞARILI
26.12.2025;09:15:00;09:16:15;C:\Logs;C:\Reports;BDE_26.12.25-09.15.xlsx;? BAÞARILI
```

## ?? Geliþmiþ Kullaným

### Windows Task Scheduler ile Otomatik Rapor

1. **Task Scheduler'ý açýn**: `TaskScheduler.msc`
2. **Yeni görev oluþturun**:
   - **Tetikleyici**: Günlük, saat 08:00
   - **Ýþlem**: 
     ```
     Program/Script: C:\Yol\BDEReadWinForms.exe
     Parametreler: -a
     Baþlangýç dizini: C:\Yol
     ```
3. **Baþarýlý!** Her gün saat 08:00'de otomatik rapor oluþturulacak

### Manifest Dosyasý

**Dosya**: `Properties/App.manifest`

**Ýçeriði**:
- **UAC (User Account Control)**: Normal kullanýcý izinleriyle çalýþ (`asInvoker`)
- **DPI Uyumluluðu**: 4K ve 2K gibi yüksek çözünürlüklü ekranlarda düzgün görüntüleme
- **.NET Framework Uyumluluðu**: .NET 4.0+ ile uyumlu

```xml
<!-- Uygulama administrator haklarý gerektirmez, normal kullanýcý izinleriyle çalýþýr -->
<requestedExecutionLevel level="asInvoker" uiAccess="false" />

<!-- Yüksek DPI ekranlarda piksel mükemmelliði saðlar -->
<dpiAware>true</dpiAware>
```

## ?? Daðýtým Ayarlarý

### Release Build
```bash
# Visual Studio ile derleme
# Configuration: Release
# Platform: x86 (32-bit) veya x64 (64-bit)
```

**Çýktý Klasörü**: `bin\x86\Release\`

### Daðýtýlacak Dosyalar
- BDEReadWinForms.exe (390 KB)
- BDEReadWinForms.exe.config
- BDEReadWinForms.pdb (debug info)
- ClosedXML.dll (807 KB)
- ClosedXML.pdb
- DocumentFormat.OpenXml.dll (5.8 MB)
- Resources/CNC_Log_to_Excel.ico (icon dosyasý)

**Toplam**: ~7 MB

## ??? Sorun Giderme

### Simge Gözükmüyor
- `Resources/CNC_Log_to_Excel.ico` dosyasýnýn uygulamayla ayný klasörde olduðundan emin olun
- Dosya yoksa otomatik olarak Windows varsayýlan icon'u kullanýlýr

### Excel Açýlmýyor
- Microsoft Office 2007+ veya LibreOffice yüklü olduðundan emin olun
- .xlsx dosyasý korumalý bir klasörde deðilse kontrol edin

### Log Dosyasý Bulunamýyor
- Terminal Ayarlarý'nda log klasörünün doðru yol olduðunu kontrol edin
- Log dosyalarý `*bde*` adýnda olmalýdýr (örn: `bde_live.log`, `bde_archive.log`)

## ????? Geliþtirici Bilgileri

**Geliþtirici**: Yetkin AYDIN
- ?? Email: yetkina@gmail.com
- ?? Telefon: +90 (545) 540 3553

## ?? Lisans ve Hukuki Uyarý

© 2025 Tüm Haklarý Saklýdýr.

Bu yazýlým **sadece yetkili kullanýcýlar tarafýndan** ve **izin alýnarak** kullanýlabilir. 

**Yasaktýr:**
- ? Ýzinsiz kopyalama
- ? Ýzinsiz daðýtým
- ? Ticari kullaným
- ? Kaynak kodu deðiþtirerek yeniden pazarlama

## ?? Teknik Detaylar

### Kullanýlan Kütüphaneler
- **ClosedXML 0.87.1**: Excel dosya iþlemleri
- **DocumentFormat.OpenXml 2.5.0**: OOXML desteði

### Derleme Gereksinimleri
- **C# Version**: 7.3
- **Target Framework**: .NET Framework 4.0
- **Platform**: x86 (32-bit)

### Derleme Komutu
```bash
msbuild BDEReadWinForms.csproj /p:Configuration=Release /p:Platform=x86
```

## ?? Sürüm Geçmiþi

### v1.0.0 (Ocak 2026)
- ? Ýlk sürüm
- ? GUI ve Terminal modlarý
- ? Otomatik log birleþtirme
- ? Excel formatýna dönüþtürme
- ? Tarih filtreleme
- ? Terminal günlüðü

## ?? Destek ve Ýletiþim

Sorun, hata raporu veya özellik talebi için lütfen iletiþime geçin:

?? **Email**: yetkina@gmail.com  
?? **Telefon**: +90 (545) 540 3553

---

**Not**: Bu yazýlým olduðu gibi verilmektedir. Geliþtirici, bu yazýlýmýn kullanýlmasý sonucunda oluþabilecek herhangi bir hasardan sorumlu deðildir.
