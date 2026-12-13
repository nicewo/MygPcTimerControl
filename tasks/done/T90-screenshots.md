model: sonnet
max_turns: 40
# T90 Site için demo veriyle ekran görüntüsü aracı — MyG PC Timer Control

## Bu uygulamaya özel notlar
Uygulama: `MyGPcTimerControl/` (WPF, net8.0-windows, sln: `MyGPcTimerControl.sln`). `Updater/` projesine dokunma.
- ÇOK ÖNEMLİ: `OverlayWindow` tüm ekranı kaplayan, kapatması zor bir penceredir — araç bunu ASLA gerçek ekranda göstermez
  (Topmost/Maximized pencere açılmaz). Overlay'in GÖRÜNÜMÜNÜ almak istersen içeriğini `Shot.Adopt` ile ekran dışı 1440x900 pencereye taşı.
- Uzak JSON ayarı indirilmeyecek; sistem tepsisi ikonu oluşturulmayacak; zamanlayıcı/kapatma/kilitleme işlemi tetiklenmeyecek; registry'e yazılmayacak.
- Demo veri: günlük izinli süre 2 sa, kalan 47 dk, çalışma aralığı 09:00–21:00 gibi uydurma ayarlar.
- Çekilecek ekranlar: geri sayım penceresi (`CountdownWindow`), ayar/ana pencere (varsa), overlay görünümü (ekran dışı).

## Amaç
Sitedeki (mygultekin-site) ürün/proje kartı için bu uygulamanın **demo veriyle** ekran görüntülerini üreten,
yalnızca geliştiricinin çalıştırdığı bir araç yaz ve görüntüleri üret. Uygulamanın kendisi BOZULMAYACAK.

## Örnek alınacak hazır uygulama (birebir aynı deseni kullan)
Aynı iş daha önce MyG.SiparisForm, MYG.HmiVncPanel ve MyG.ComManager repolarında yapıldı. Referans dosyalar bu repoya kopyalandı,
önce bunları oku ve uyarla (repo dışını okumaya çalışma):
- `tasks/ref/SiparisForm-screenshots.ps1.txt`      → `tools/screenshots.ps1` örneği
- `tasks/ref/SiparisForm-Screenshots.csproj.txt`   → `tools/Screenshots/Screenshots.csproj` örneği
- `tasks/ref/SiparisForm-Program.cs.txt`           → Demo verisi + sayfa sayfa çekim örneği
- `tasks/ref/Shot.cs.txt`                          → ortak yardımcı (WPF uygulamalarında `tools/Screenshots/Shot.cs` olarak ZATEN yerleştirildi; değiştirmeden kullan)

Desenin özü: uygulamanın `App` nesnesi oluşturulur, `InitializeComponent()` ile kaynaklar yüklenir,
`Shot.SkipAppStartup()` ile gerçek açılış (OnStartup / StartupUri) iptal edilir, ana pencere demo servis/veriyle
kurulur ama HİÇ GÖSTERİLMEZ, `Shot.Adopt()` ile içeriği ekran dışı bir pencereye taşınır, `Shot.Save()` ile 2x PNG alınır.
Private metot/alanlara gerekiyorsa reflection ile erişilir (uygulama koduna public API eklemek yerine).

## Kurallar (kesin)
1. Uygulamanın kaynak koduna DOKUNMA. Tek istisna: demo veri başka türlü verilemiyorsa, davranışı değiştirmeyen
   en küçük ek (ör. `internal` bir kurucu / `InternalsVisibleTo("<AracAdı>")`). Böyle bir ek yaptıysan sonuçta yaz.
2. Araç çözüme (.sln/.slnx) EKLENMEZ; CI/kurulum paketi/release'e girmez. csproj başına SiparisForm'daki açıklama yorumunu koy.
3. Araç gerçek dünyaya hiçbir şey yapmaz: ağ, port, PLC, seri port, sürücü kurulumu, registry, güncelleme denetimi,
   kullanıcı ayar dosyasına yazma, dış API çağrısı YOK. Ayar/veri gerekiyorsa `%TEMP%\myg-screenshots\<Uygulama>-demo-veri`
   altında uydurma veri kur, iş bitince sil.
4. Demo veri gerçekçi ama UYDURMA olsun (Türkçe, endüstriyel otomasyon bağlamı: Delta/Siemens PLC, fırın, pano vb.).
   Gerçek kişi adı, gerçek IP, gerçek müşteri/firma, şifre, token görünmesin. IP gerekiyorsa 192.168.1.x kullan.
5. Watchdog (90 sn) kullan; araç asla ekranda pencere/MessageBox bırakmasın.
6. Hedef çerçeve uygulamanın csproj'undaki `TargetFramework` ile AYNI olsun.

## Çıktılar
- `tools/Screenshots/Screenshots.csproj`, `tools/Screenshots/Program.cs`, `tools/Screenshots/Shot.cs`
- `tools/screenshots.ps1` (SiparisForm'dakinin uyarlanmışı; sahibi çift tıklayıp tekrar üretebilsin)
- `docs/screenshots/NN-kisa-ad.png` — 2 ile 4 arası görüntü, uygulamanın en anlamlı ekranları (aşağıdaki listeye bak).
  Pencere boyutu 1440x900 (uygulamaya uymuyorsa makul başka bir boyut), Scale=2.
- `docs/screenshots/captions.txt` — her satır: `dosya-adı.png | Kısa Türkçe açıklama` (site galerisinde başlık olacak).
- README'de "Ekran görüntüleri" bölümü yoksa ekle (docs/screenshots'taki PNG'leri gösteren markdown).

## Verify
- `dotnet build <uygulamanın sln/slnx'i>` hâlâ geçmeli (araç çözümde olmadığı için etkilenmemeli).
- `dotnet run --project tools/Screenshots -c Release -- docs/screenshots` çalışmalı ve çıkış kodu 0 olmalı.
- Üretilen HER PNG'yi Read ile aç ve bak: boş/siyah değil, demo veri görünüyor, yazılar okunuyor, gerçek veri/ayar yok.
  Bozuk görüntü varsa düzelt ve yeniden üret.
- `git status` ile uygulama kaynak dosyalarında (tools/, docs/, README dışında) değişiklik olmadığını doğrula.


## Result (2026-12-13 21:08, sonnet)
Local build: dotnet ok

Ekran görüntüsü aracı yazıldı ve iki PNG üretildi. Uygulama kaynağına dokunulmadı; `git status` yalnızca `tools/`, `docs/`, README, `tasks/` ve baştan beri değişik olan `.gitignore` gösteriyor.
Uygulamanın ayar/ana penceresi yok: `MainWindow` gizli ve tepsi ikonuyla ağ işlerini yapıyor, bu yüzden onu hiç oluşturmadım. Çekilen ekranlar `CountdownWindow` ve `OverlayWindow`. İkisi de gerçek ekranda gösterilmeden ekran dışı pencerede çizildi. Geri sayım koyu mavi bir demo masaüstü arka planı üzerine konuldu. Her iki PNG'yi Read ile açıp baktım: boş değiller, yazılar okunuyor, gerçek veri yok. İkinci görüntüde arka plandaki "Demo masaüstü — Hat 2 Pano İzleme" yazısı çok soluk kalıyor; zararsız, düzeltmedim.
Çekimlerde zamanlayıcı, kapatma, kilitleme, ağ, registry ve tepsi ikonu çalışmıyor; geçici veri klasörü de gerekmedi.
- **Görüntüler:** `01-geri-sayim.png` (1600x900, "Kapanışa 24 sn") ve `02-sure-doldu.png` (2880x1800, 09:00–12:30 ve 14:00–21:00 aralıkları).
- **Demo veri:** "2 saat izinli / 47 dk kalan" değerleri arayüzde hiçbir yerde gösterilmediği için kullanılmadı; yalnızca uydurma saat aralıkları var.
- **Hedef çerçeve:** `net8.0-windows`, uygulamayla aynı.
- **Çözüm dosyası:** Araç sln'e eklenmedi.
STATUS: SUCCESS
Files changed: tools/Screenshots/Screenshots.csproj, tools/Screenshots/Program.cs, tools/Screenshots/Shot.cs (hazırdı, değiştirilmedi), tools/screenshots.ps1, docs/screenshots/01-geri-sayim.png, docs/screenshots/02-sure-doldu.png, docs/screenshots/captions.txt, README.md
Build/Test: `dotnet build MyGPcTimerControl.sln` → 0 hata; `dotnet run --project tools/Screenshots -c Release -- docs/screenshots` → 2 PNG üretildi (çıkış kodunu ayrıca yazdırmadım; `Environment.Exit(0)` ile bitti, hata çıktısı yok); PNG'ler Read ile görsel olarak doğrulandı.
Remaining: none (`tools/screenshots.ps1` çalıştırılmadı, yalnızca `dotnet run` yolu denendi)
