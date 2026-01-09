@echo off
REM BDE Log Okuyucu - GitHub Yükleme Betiði
REM Bu betik projeyi GitHub'a yüklemek için gerekli git komutlarýný çalýþtýrýr

setlocal enabledelayedexpansion

echo.
echo =====================================
echo BDE Log Okuyucu - GitHub Yükleme
echo =====================================
echo.

REM Git kurulumu kontrol et
git --version >nul 2>&1
if errorlevel 1 (
    echo HATA: Git yüklü deðil!
    echo Lütfen https://git-scm.com adresinden Git'i indirin ve kurun
    pause
    exit /b 1
)

REM Repository kontrol et
if not exist .git (
    echo.
    echo GitHub Repository URL'sini girin:
    echo Örnek: https://github.com/kullaniciadi/BDEReadWinForms.git
    echo.
    set /p REPO_URL="Repository URL: "
    
    if "!REPO_URL!"=="" (
        echo HATA: Repository URL boþ olamaz!
        pause
        exit /b 1
    )
    
    echo.
    echo Repository klonlanýyor...
    git clone !REPO_URL! .
)

echo.
echo Deðiþiklikler ekleniyor...
git add -A

echo.
echo Commit mesajýný girin (örn: v1.0.0 - Ýlk sürüm):
set /p COMMIT_MSG="Commit mesajý: "

if "!COMMIT_MSG!"=="" (
    set COMMIT_MSG=Otomatik güncelleme
)

echo.
echo Deðiþiklikler kaydediliyor: !COMMIT_MSG!
git commit -m "!COMMIT_MSG!"

echo.
echo GitHub'a gönderiliyor...
git push -u origin main

echo.
echo =====================================
echo BAÞARILI!
echo Proje GitHub'a yüklendi.
echo =====================================
echo.
pause
