# GitHub'a Yükleme Rehberi

## ? Tamamlanan Ýþler

### 1. **Release Build Tamamlandý**
- ? Proje Release modunda derlenmiþtir
- ? Çýktý konumu: `bin\x86\Release\`
- ? Ana dosya: `BDEReadWinForms.exe` (390 KB)

### 2. **Manifest Dosyasý Oluþturuldu**
- ? Dosya: `Properties/App.manifest`
- ? Ýçerik:
  - UAC izinleri ayarý (`asInvoker`)
  - .NET Framework 4.0+ uyumluluðu
  - DPI desteði (4K ekranlar)

### 3. **Dokümantasyon Hazýrlandý**
- ? `README.md` - Tam kullanýcý kýlavuzu (7 dil bölümü)
- ? `MANIFEST_ACIKLAMA.md` - Manifest açýklamasý
- ? `.gitignore` - Git ignore dosyasý

### 4. **Yükleme Aracý Oluþturuldu**
- ? `GITHUB_UPLOAD.bat` - Otomatik GitHub yükleme betiði

---

## ?? GitHub'a Yükleme Adýmlarý

### Seçenek 1: **Otomatik (Kolay)**

```bash
1. GITHUB_UPLOAD.bat dosyasýný çift týklayýn
2. Repository URL'sini girin (örn: https://github.com/kullaniciadi/BDEReadWinForms.git)
3. Commit mesajýný yazýn (örn: v1.0.0 - Ýlk sürüm)
4. Otomatik olarak GitHub'a yüklenecektir
```

### Seçenek 2: **Manuel (Git Komut Satýrý)**

```bash
# Adým 1: Repository oluþtur (GitHub web sitesinde)
# https://github.com/new ? "BDEReadWinForms" adýnda repository oluþtur

# Adým 2: Proje klasöründe aç
cd C:\TOLON_YA\Proje\VS\BDEReadWinForms

# Adým 3: Git initialize et (ilk kez)
git init
git add -A
git commit -m "v1.0.0 - Ýlk sürüm"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADI/BDEReadWinForms.git
git push -u origin main

# Adým 4: Sonraki güncellemelerde
git add -A
git commit -m "Açýklama"
git push
```

---

## ?? GitHub Release Oluþturma

1. **GitHub'da repository açýn**
2. **Sað tarafta "Releases" týklayýn**
3. **"Create a new release" týklayýn**
4. **Aþaðýdaki bilgileri doldurun:**

```
Tag version: v1.0.0
Release title: BDE Log Okuyucu v1.0.0
Description:
- Ýlk sürüm
- GUI ve Terminal modu
- Log birleþtirme desteði
- Excel otomatik formatlamasý
```

5. **Binary dosyalarý yükleyin:**
   - `BDEReadWinForms.exe`
   - `BDEReadWinForms.exe.config`
   - `ClosedXML.dll`
   - `DocumentFormat.OpenXml.dll`

---

## ?? Repository Ýçeriði Kontrolü

```
BDEReadWinForms/
??? README.md                          ? Kullanýcý kýlavuzu
??? MANIFEST_ACIKLAMA.md              ? Manifest açýklamasý
??? GITHUB_UPLOAD.bat                  ? Yükleme betiði
??? .gitignore                         ? Git ignore
??? .git/                              (Git initialize sonrasý)
??? Properties/
?   ??? App.manifest                  ? Manifest dosyasý
?   ??? Resources.resx
??? bin/
?   ??? x86/Release/                  ? Derlenmiþ dosyalar
?       ??? BDEReadWinForms.exe
?       ??? BDEReadWinForms.exe.config
?       ??? ClosedXML.dll
?       ??? DocumentFormat.OpenXml.dll
??? *.cs                               ? Kaynak dosyalarý
??? BDEReadWinForms.csproj            ? Proje dosyasý
```

---

## ?? GitHub Ayarlarý

### Repository Settings'de Yapýlmasý Gereken:

1. **Description**: "BDE Log Okuyucu - Excel Dönüþtürücü"
2. **Topics (Konular)**:
   - `csharp`
   - `winforms`
   - `excel`
   - `log-processing`
   - `automation`
3. **Visibility**: Public (Herkese açýk)
4. **License**: MIT veya Proprietary seçimi

---

## ?? Manifest Dosyasýnýn Önemi

**File**: `Properties/App.manifest`

### Amaçlarý:
? **UAC Haklarý**: Normal kullanýcý izinleriyle çalýþ (`asInvoker`)
? **DPI Uyumluluðu**: 4K ekranlarda keskin görüntü (`dpiAware=true`)
? **.NET Uyumluluðu**: Framework 4.0+ garantisi
? **Güvenlik**: Admin haklarý istemez, malware gibi görünmez

**Detaylý bilgi**: `MANIFEST_ACIKLAMA.md` dosyasýný okuyun

---

## ?? Release Ýçeriði Kontrolü Listesi

- ? README.md (tam ve detaylý)
- ? Manifest açýklamasý (MANIFEST_ACIKLAMA.md)
- ? Kaynak kod (.cs dosyalarý)
- ? Proje dosyasý (.csproj)
- ? App.manifest (Properties klasöründe)
- ? Derlenmiþ Release EXE
- ? Gerekli DLL dosyalarý
- ? Config dosyasý
- ? .gitignore (Visual Studio dosyalarý hariç)

---

## ?? Ýstatistikler

| Metrik | Deðer |
|--------|-------|
| **Ana EXE Boyutu** | 390 KB |
| **Toplam Boyut (DLL dahil)** | ~7 MB |
| **Kaynak Kod Satýrý** | ~3500 satýr |
| **Manifest Boyutu** | ~2 KB |
| **Dokümantasyon Satýrý** | ~500 satýr |

---

## ?? Sonraki Adýmlar

1. **GitHub Token Oluþtur** (2FA varsa)
   - GitHub ? Settings ? Developer settings ? Personal access tokens

2. **Git Credentials Kaydet**
   ```bash
   git config --global user.name "Yetkin AYDIN"
   git config --global user.email "yetkina@gmail.com"
   ```

3. **Repository Yükleme**
   ```bash
   # GITHUB_UPLOAD.bat'ý çalýþtýr veya manuel komutlar kullan
   ```

4. **Release Oluþtur**
   - GitHub web sitesinde v1.0.0 release'ini yayýnla
   - Derlenmiþ dosyalarý ekle

---

## ?? Hakkýnda Bölümü

Uygulamanýn "Hakkýnda" menüsünde gösterilecek bilgi:

```
BDE Log Okuyucu

Sürüm: 1.0.0

Geliþtirici: Yetkin AYDIN
E-posta: yetkina@gmail.com
Telefon: +90 (545) 540 3553

© 2025 Tüm Haklarý Saklýdýr.
Ýzinsiz kullanýlmasý, kopyalanmasý ve daðýtýlmasý yasaktýr.
```

---

## ? Kontrol Listesi

- [ ] README.md yazdýrýldý
- [ ] Manifest dosyasý oluþturuldu
- [ ] Release build derlenmiþtir
- [ ] Hakkýnda menüsü eklenmiþtir
- [ ] .gitignore oluþturulmuþtur
- [ ] Yükleme betiði hazýrlanmýþtýr
- [ ] GitHub hesabý açýlmýþtýr
- [ ] Repository oluþturulmuþtur
- [ ] Proje GitHub'a yüklenmiþtir
- [ ] Release v1.0.0 yayýnlanmýþtýr

---

**Hazýrlanma Tarihi**: 9 Ocak 2026  
**Hazýrlayan**: Yetkin AYDIN  
**Durum**: ? Tamamlandý
