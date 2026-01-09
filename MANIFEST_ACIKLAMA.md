# Manifest Dosyasý Açýklamasý

## ?? Dosya: `Properties/App.manifest`

Windows uygulamasý manifest dosyasý, uygulamanýn sistem tarafýndan nasýl çalýþtýrýlacaðýný belirtir.

## ?? Ana Amaçlarý

### 1. **UAC (User Account Control) Ýzinleri Yönetimi**

```xml
<requestedExecutionLevel level="asInvoker" uiAccess="false" />
```

**Ne yapar?**
- Uygulamanýn çalýþtýrýldýðý kullanýcýnýn izin düzeyinde çalýþmasýný saðlar
- Administrator haklarý gerektirmez

**Üç seçenek mevcuttur:**
- `asInvoker`: Normal kullanýcý izinleriyle çalýþ (**önerilen, kullanýlan**)
- `highestAvailable`: Mevcut en yüksek izinle çalýþ (Admin ise Admin olarak)
- `requireAdministrator`: Mutlaka Admin haklarý gerekli (istenirse komut satýrýnda UAC uyarýsý gösterilir)

**Neden önemli?**
- ?? Güvenlik: Gereksiz yüksek izin istenmez
- ?? Performans: Admin haklarý gereksiz yere performans kaybýna neden olabilir
- ?? UX: Kullanýcý izni istenmediði için baþlatmak daha kolaydýr

---

### 2. **.NET Framework Uyumluluðu**

```xml
<asmv2:compatibility xmlns:asmv2="urn:schemas-microsoft-com:asm.v2">
  <compatibleFrameworks>
    <framework assemblyVersion="4.0.30319" name=".NETFramework" 
               publicKeyToken="b77a5c561934e089" version="v4.0" />
  </compatibleFrameworks>
</asmv2:compatibility>
```

**Ne yapar?**
- Uygulamanýn .NET Framework 4.0+ ile uyumlu olduðunu bildirir
- Windows, framework versiyonunu kontrol edip uygun runtime'ý yükler

**Neden önemli?**
- ?? Runtime seçimi: Windows hangi .NET sürümünü kullanacaðýný bilir
- ? Performans: Yanlýþ runtime seçilmesi çökmesine neden olabilir
- ?? Uyumluluk: Farklý .NET versiyonlarýyla sorunlarý önler

---

### 3. **DPI Uyumluluðu (High DPI Support)**

```xml
<asmv3:application xmlns:asmv3="urn:schemas-microsoft-com:asm.v3">
  <asmv3:windowsSettings xmlns="http://schemas.microsoft.com/SMI/2005/WindowsSettings">
    <dpiAware>true</dpiAware>
  </asmv3:windowsSettings>
</asmv3:application>
```

**Ne yapar?**
- Uygulamanýn 4K, 2K gibi yüksek çözünürlüklü ekranlara uyumlu olduðunu belirtir

**Neden önemli?**

| DPI Ayarý | 4K Ekranda Görüntü | Açýklama |
|-----------|-------------------|----------|
| `false` (DPI Unaware) | ?? Bulanýk | Windows otomatik ölçekler, keskinlik kaybý |
| `true` (DPI Aware) | ? Keskin | Uygulama kendi ölçeklemesini yapar |

**Örnek**:
- **4K Monitor** (3840x2160): `dpiAware=true` sayesinde yazý keskin görülür
- **2K Monitor** (2560x1440): Butonlar tam boyutlarda kalýr
- **Normal Monitor** (1920x1080): Hiçbir fark olmaz

---

## ?? Manifest Dosyasýnýn Tam Yapýsý

```xml
<?xml version="1.0" encoding="utf-8"?>
<asmv1:assembly 
    manifestVersion="1.0" 
    xmlns="urn:schemas-microsoft-com:asm.v1" 
    xmlns:asmv1="urn:schemas-microsoft-com:asm.v1" 
    xmlns:asmv2="urn:schemas-microsoft-com:asm.v2" 
    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  
  <!-- 1. Uygulama Kimliði -->
  <assemblyIdentity 
      version="1.0.0.0" 
      processorArchitecture="*" 
      name="BDEReadWinForms" 
      type="win32" />
  
  <!-- 2. Açýklama -->
  <description>BDE Log Okuyucu - Excel Dönüþtürücü</description>
  
  <!-- 3. UAC Ýlkeleri -->
  <asmv2:trustInfo>
    <security>
      <requestedPrivileges>
        <requestedExecutionLevel level="asInvoker" uiAccess="false" />
      </requestedPrivileges>
    </security>
  </asmv2:trustInfo>

  <!-- 4. .NET Framework Uyumluluðu -->
  <asmv2:compatibility>
    <compatibleFrameworks>
      <framework assemblyVersion="4.0.30319" name=".NETFramework" 
                 publicKeyToken="b77a5c561934e089" version="v4.0" />
    </compatibleFrameworks>
  </asmv2:compatibility>

  <!-- 5. Windows Tema Desteði -->
  <asmv3:application>
    <asmv3:windowsSettings xmlns="http://schemas.microsoft.com/SMI/2005/WindowsSettings">
      <dpiAware>true</dpiAware>
    </asmv3:windowsSettings>
  </asmv3:application>

</asmv1:assembly>
```

---

## ?? Manifest Öðeleri Tablosu

| Öðe | Amaç | Deðer | Neden |
|-----|------|-------|-------|
| `assemblyIdentity` | App kimliði tanýmla | `version="1.0.0.0"` | Windows sürüm yönetimi |
| `description` | Açýklama | `BDE Log Okuyucu...` | Bilgi amaçlý |
| `requestedExecutionLevel` | Ýzin düzeyi | `asInvoker` | Güvenlik |
| `compatibleFrameworks` | Framework sürümü | `.NET 4.0` | Runtime seçimi |
| `dpiAware` | DPI desteði | `true` | Yüksek çözünürlük |

---

## ?? Manifest Olmadan Ne Olur?

### Sorunlar:
1. ?? **UAC Uyarýsý**: Windows, uygulamayý belirsiz izinlerle çalýþtýrmaya çalýþabilir
2. ?? **DPI Sorunu**: 4K ekranlarda bulanýk görüntü
3. ?? **Framework Sorunu**: Yanlýþ .NET sürümü kullanýlabilir
4. ?? **Tema Sorunu**: Windows XP temalarý doðru uygulanmayabilir

---

## ? Manifest Kontrol Listesi

- ? Dosya mevcut mi? ? `Properties/App.manifest`
- ? `requestedExecutionLevel` ayarlanmýþ mý? ? `asInvoker` kullanýr
- ? `dpiAware` etkin mi? ? `true` olmalý
- ? `.NET Framework` uyumluluðu belirtilmiþ mi? ? v4.0+ belirtilir
- ? Proje dosyasýnda referans geçilmiþ mi? ? `.csproj` içinde `<ApplicationManifest>`

---

## ?? Visual Studio'da Manifest Ayarý

### Project Properties'de kontrol:

```
Right-click Project ? Properties ? Application
?
Manifest settings:
- Embed manifest in exe (? Tikliyse manifest embed edilir)
- If not embedded, manifest dosyasý proje klasöründe olmalý
```

---

## ?? Özet

| Baþlýk | Açýklama | Deðerimiz |
|--------|----------|-----------|
| **Amaç** | Windows uygulamasý davranýþýný kontrol etmek | ? |
| **Güvenlik** | Admin haklarý istememe | ? `asInvoker` |
| **Uyumluluk** | .NET 4.0+ desteði | ? Belirtilmiþ |
| **Görüntü** | 4K ekran desteði | ? DPI Aware |
| **Gerekli** | Zorunlu mu? | ? Ýsteðe baðlý ama önerilen |

---

**Sonuç**: Manifest dosyasý, Windows uygulamasýnýn profesyonel, güvenli ve tüm ekranlarda düzgün çalýþmasýný saðlar.
