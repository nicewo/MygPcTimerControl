# MyG PC Timer Control ekran görüntülerini demo veriyle docs\screenshots klasörüne alır.
# Geliştirici aracı: tools\ klasörü CI'da derlenmez, kurulum paketine ve release'e girmez.
# Uygulamanın gerçek penceresi/tepsi ikonu/ağ erişimi kullanılmaz; yalnızca arayüz demo veriyle çizilir.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root 'docs\screenshots'
$bin = Join-Path $env:TEMP 'myg-screenshots\PcTimerControl'

dotnet build (Join-Path $PSScriptRoot 'Screenshots\Screenshots.csproj') -c Release -o $bin --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Derleme başarısız' }
& (Join-Path $bin 'MyG.PcTimerControl.Screenshots.exe') $out
if ($LASTEXITCODE -ne 0) { throw 'Ekran görüntüsü alınamadı' }
Write-Host "Ekran görüntüleri: $out"
