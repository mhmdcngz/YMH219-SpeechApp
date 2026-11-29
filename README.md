# YMH219-SpeechApp

Windows Forms ile yazılmış Türkçe bir **konuşma uygulaması**. Yazılan metni sesli okur (Okut, Duraklat/Devam, Temizle) ve mikrofondan söylenenleri metne çevirir. Ses tanıma internet bağlantısı gerektirmeden, bilgisayarın üzerinde çalışır.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi.

## Ekran Görüntüleri

**Metinden sese:** Metin Türkçe sesle okunurken

![Metinden sese](docs/screenshots/metinden-sese.png)

**Sesten metne:** Mikrofondan söylenenler metne çevrilmiş hâlde

![Sesten metne](docs/screenshots/sesten-metne.png)

## Özellikler

### Metinden Sese
- **Okut:** Metin kutusundaki yazıyı Türkçe sesle (Microsoft Tolga) okur.
- **Duraklat / Devam:** Tek buton. Okurken duraklatır, duraklatılmışken kaldığı yerden devam ettirir.
- **Temizle:** Okumayı durdurur ve metin kutusunu boşaltır.
- Butonlar o anki duruma göre açılıp kapanır. Örneğin okuma yokken Duraklat kullanılamaz.

### Sesten Metne
- **Dinlemeye Başla / Dinlemeyi Durdur:** Mikrofonu açar ve kapatır.
- Konuşurken anlık tahmin, metin kutusunun altında gri yazıyla görünür.
- Cümle kesinleşince metin kutusunun sonuna eklenir.
- **Temizle:** Tanınan metni siler.

### Hata Yönetimi
Aşağıdaki durumlarda uygulama kapanmaz, kullanıcıya anlaşılır bir mesaj gösterir:

| Durum | Mesaj |
|---|---|
| Okunacak metin boş | "Okunacak metin boş. Lütfen önce bir metin yazın." |
| Bilgisayarda mikrofon yok | "Bilgisayarda kullanılabilir bir mikrofon bulunamadı…" |
| Mikrofon açılamıyor (başka uygulama kullanıyor, gizlilik izni kapalı) | Gizlilik ayarını tarif eden mesaj |
| Ses tanınamadı (dinleme sırasında anlaşılır konuşma yok) | "Ses tanınamadı. Lütfen mikrofona yakın ve net konuşup tekrar deneyin." |
| Dinlerken mikrofonun bağlantısı kesildi | "Mikrofondan ses alınırken bir hata oluştu…" |
| Konuşma tanıma modeli yok ya da bozuk | Modelin aranan yolunu ve README'ye yönlendirmeyi gösteren mesaj; sadece Sesten Metne bölümü kapanır |
| Bilgisayarda hiç okuma sesi yok | Ses ekleme yolunu gösteren mesaj; sadece Metinden Sese bölümü kapanır |

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows10.0.19041.0`, x64)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Metinden sese:** `Windows.Media.SpeechSynthesis` (Windows'un yerleşik Türkçe sesi "Microsoft Tolga") ve oynatma/duraklatma için `Windows.Media.Playback.MediaPlayer`
- **Sesten metne:** Vosk çevrimdışı konuşma tanıma motoru ve Türkçe model `vosk-model-small-tr-0.3`

### NuGet Paketleri

| Paket | Sürüm | Ne için |
|---|---|---|
| [Vosk](https://www.nuget.org/packages/Vosk) | 0.3.38 | Çevrimdışı konuşma tanıma |
| [NAudio](https://www.nuget.org/packages/NAudio) | 2.2.1 | Mikrofondan 16 kHz mono ses kaydı |

### Neden System.Speech kullanılmadı?
İlk olarak `System.Speech` denendi. Ancak geliştirme bilgisayarında kurulu hiçbir konuşma tanıyıcı yoktu (`InstalledRecognizers` boş). Windows'un yeni konuşma tanıma API'si (`Windows.Media.SpeechRecognition`) de bu makinede hiçbir dili desteklemiyordu. Bu yollar ancak sisteme dil paketi kurularak açılabiliyordu. Kurulum gerektirmeyen ve Türkçe destekleyen bir çözüm olduğu için sesten metne kısmında Vosk kullanıldı. Türkçe ses "Tolga" da yalnızca `Windows.Media` API'sinde göründüğü için metinden sese bu API ile yapıldı.

## Proje Yapısı

```
YMH219-SpeechApp/
├── Program.cs                        Uygulamanın giriş noktası
├── MainForm.cs                       Arayüz mantığı: servisleri kullanır, hataları gösterir
├── MainForm.Designer.cs              Kontrollerin yerleşimi
├── Services/
│   ├── ITextToSpeechService.cs       Metinden sese arayüzü + SpeechState enum'u
│   ├── TextToSpeechService.cs        Tolga sesiyle okuma, duraklatma, devam, durdurma
│   ├── ISpeechToTextService.cs       Sesten metne arayüzü
│   └── SpeechToTextService.cs        Vosk modeli + NAudio mikrofon kaydı
├── Exceptions/
│   ├── SpeechAppException.cs         Tüm özel hataların atası
│   ├── MicrophoneNotFoundException.cs
│   ├── ModelNotFoundException.cs
│   └── VoiceNotFoundException.cs
└── Models/                           Vosk modeli buraya indirilir (git'e eklenmez)
```

**Nesne yönelimli tasarım:**
- **Soyutlama:** Form, servisleri somut sınıf olarak değil `ITextToSpeechService` ve `ISpeechToTextService` arayüzleri üzerinden kullanır.
- **Kapsülleme:** Servislerin durumu (`State`, `IsListening`) dışarıdan sadece okunabilir.
- **Kalıtım:** Tüm özel hatalar `SpeechAppException` sınıfından türer. Form tek bir `catch (SpeechAppException)` ile hepsini yakalar.
- **Olaylar:** Servisler durum değişikliklerini ve sonuçları olaylarla bildirir. Arka plan thread'inden gelen olaylar arayüz thread'ine aktarılır, böylece formda `Invoke` gerekmez.

## Çalıştırma Adımları

### Gereksinimler
- Windows 10 (sürüm 2004 / 19041) veya üstü, 64 bit
- .NET 10 SDK, ya da .NET masaüstü geliştirme iş yükü kurulu Visual Studio 2026
- Mikrofon
- Türkçe okuma için "Microsoft Tolga" sesi: Windows Ayarları > Saat ve dil > Konuşma > Ses ekle > Türkçe. Bu ses yoksa uygulama Windows'un varsayılan sesiyle okur.

### 1. Projeyi indir
```powershell
git clone https://github.com/mhmdcngz/YMH219-SpeechApp.git
cd YMH219-SpeechApp
```

### 2. Türkçe konuşma modelini indir (~37 MB)
Model boyutu büyük olduğu için repoya eklenmedi. Proje klasöründe şu komutları çalıştır:
```powershell
Invoke-WebRequest https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip -OutFile model.zip
Expand-Archive model.zip -DestinationPath Models
Remove-Item model.zip
```
Sonuçta `Models\vosk-model-small-tr-0.3\` klasörü oluşmalı. Elle indirmek istersen modeli https://alphacephei.com/vosk/models adresinden alıp aynı yere çıkarabilirsin.

### 3. Çalıştır
Visual Studio'da `YMH219-SpeechApp.slnx` dosyasını açıp **F5**'e bas, ya da komut satırından çalıştır:
```powershell
dotnet run
```
Derleme sırasında model, exe'nin yanındaki `Models` klasörüne kendiliğinden kopyalanır.

## Sınırlamalar

- **Tanıma doğruluğu orta seviyede.** Kullanılan küçük Türkçe model (2020) hızlı ve hafif, ama özel isimlerde, nadir kelimelerde ve gürültülü ortamda hata yapabilir. Çıktıda noktalama ve büyük harf yoktur.
- **Sadece Windows ve x64.** Vosk'un yerel kütüphanesi 64 bit olduğu için uygulama x64 derlenir.
- **Mikrofon seçimi yok.** Uygulama Windows'un listelediği ilk ses giriş cihazını kullanır. Birden fazla mikrofon varsa istenen mikrofon bu olmayabilir.
- **Türkçe okuma Tolga sesine bağlı.** Bilgisayarda Türkçe ses yoksa metin varsayılan sesle, büyük olasılıkla İngilizce aksanla okunur.
- **Duraklat/Devam bütün metin için çalışır.** Okuma sırasında metin değiştirilirse değişiklik ancak bir sonraki Okut'ta dikkate alınır.
- **Dinleme elle durdurulur.** Sessizlik algılanınca dinleme kendiliğinden kapanmaz; kullanıcının "Dinlemeyi Durdur" butonuna basması gerekir.
- Uygulamanın tamamı tek bir geliştirme bilgisayarında test edildi.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
