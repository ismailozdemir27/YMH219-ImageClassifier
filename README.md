# YMH219 - ML.NET ile Görüntü Sınıflandırma (Image Classifier)
> **Kocaeli Üniversitesi — Bilgisayar / Yazılım Mühendisliği**  
> **Ders:** YMH 219 - Nesne Tabanlı Programlama  
> **Ödev:** 7. Ek Uygulama Ödevi — ML.NET Image Classifier  
> **Öğrenci Adı Soyadı:** İsmail Özdemir  
> **Öğrenci Numarası:** 250541109  
> **GitHub Deposu:** [ismailozdemir27/YMH219-ImageClassifier](https://github.com/ismailozdemir27/YMH219-ImageClassifier)  
> **Son Teslim Tarihi:** 06.12.2026  

---

## 1. Proje Amacı

Bu proje; **Microsoft ML.NET (`Microsoft.ML.Vision`)** ve **Windows Forms (.NET 8.0)** kullanılarak geliştirilen masaüstü bir **Görüntü Sınıflandırma (Image Classification)** uygulamasıdır.

Uygulamanın temel odak noktası; hazır ve etiketli bir görüntü veri seti üzerinde **Transfer Learning (MobileNetV2)** mimarisiyle bir makine öğrenmesi modeli eğitmek, eğitilen modeli `.zip` dosyası olarak kalıcı hâle getirmek ve kullanıcı tarafından seçilen veya sürüklenip bırakılan tekil/toplu görsellerin hangi kategoriye ait olduğunu güven skorlarıyla (olasılık değerleriyle) birlikte tahmin etmektir.

---

## 2. Ekran Görüntüleri

### Açık Mod (Light Mode — Tekil Görüntü & Güven Skorları)
![Açık Mod Ekran Görüntüsü](screenshots/main_light.png)

### Koyu Mod (Dark Mode — Tekil Görüntü Analizi)
![Koyu Mod Ekran Görüntüsü](screenshots/main_dark.png)

### Toplu Klasör Tahmini & Rapor Dışa Aktarma
![Toplu Tahmin Ekran Görüntüsü](screenshots/batch_results.png)

---

## 3. Veri Seti ve Eğitim Ortamı

Föy gereksinimleri doğrultusunda veri seti ve eğitim ortamı detayları aşağıdadır:

* **Veri Seti:** TensorFlow `flower_photos` açık veri setinden derlenmiş **4 kategorili** kompakt çiçek fotoğrafı veri seti (`Dataset/`).
* **Kategori Sayısı:** 4 Kategori (`Papatya`, `Gul`, `Aycicegi`, `Lale`)
* **Görüntü Sayısı:** Her kategoriden 25 adet olmak üzere toplam **100 etiketli gerçek JPEG fotoğraf** (`%80` Eğitim / `%20` Doğrulama bölünmesi).
* **Model Mimarisi:** `MobileNetV2` (ML.NET `ImageClassificationTrainer` ile Transfer Learning).
* **Eğitim Ortamı:** CPU üzerinde (oneDNN + AVX2 hızlandırmalı TensorFlow arka ucu), 30 Epoch, Batch Size = 10, Learning Rate = 0.01.
* **Eğitim Performansı:** Yaklaşık **18.0 saniye** eğitim süresi, **%86.67 MicroAccuracy** ve **%85.42 MacroAccuracy** doğrulama başarısı.
* **Tüm Veri Seti Üzerinde Test (Kayıtlı Model):** 100 görüntünün **98'i doğru (%98)** sınıflandırılmıştır — Lale 25/25, Papatya 25/25, Ayçiçeği 24/25, Gül 24/25 (hatalı tahminler: `Aycicegi_13` → Papatya, `Gul_14` → Ayçiçeği). `--verify-services` testi de başarıyla geçmektedir. Görüntü başına ortalama çıkarım süresi **~19 ms**'dir (ilk tahmin, modelin ısınması nedeniyle ~0,5 sn sürer). *Not: Görüntülerin ~%80'i eğitimde kullanıldığından bu değer, yalnızca doğrulama setine ait %86,67 değerinden daha iyimserdir.*
* **Kayıtlı Model:** Eğitilmiş model `Models/image_classifier_model.zip` (~21.8 MB) olarak proje ile birlikte sunulmaktadır; kullanıcılar ayrıca arayüzdeki **"Model Eğit"** sekmesinden kendi seçtikleri herhangi bir etiketli klasör ile yeniden model eğitebilirler.

---

## 4. Kullanılan Teknolojiler ve NuGet Paketleri

| Teknoloji / NuGet Paketi | Sürüm | Kullanım Alanı |
| :--- | :--- | :--- |
| **C# / .NET** | `8.0` (`net8.0-windows`, `x64`) | Temel programlama dili ve masaüstü çalışma zamanı |
| **Windows Forms (WinForms)** | `.NET 8.0` | Grafik kullanıcı arayüzü (`PictureBox`, `DataGridView`, `OwnerDraw` barlar) |
| **Microsoft.ML** | `3.0.1` | ML.NET çekirdek veri boru hattı (`MLContext`, `TrainTestSplit`, `PredictionEngine`) |
| **Microsoft.ML.Vision** | `3.0.1` | Derin öğrenme tabanlı `ImageClassificationTrainer` (Transfer Learning) |
| **SciSharp.TensorFlow.Redist** | `2.3.1` | Windows x64 TensorFlow çalışma zamanı kütüphanesi |
| **System.Text.Json / System.IO** | Dahili | Model kayıt/yükleme, CSV/JSON/TXT raporlama ve dosya hata yönetimi |

---

## 5. Proje Mimarisi

```text
YMH219-ImageClassifier/
├── Dataset/                         # 4 kategorili çiçek veri seti (100 görüntü)
│   ├── Aycicegi/
│   ├── Gul/
│   ├── Lale/
│   └── Papatya/
├── Models/
│   ├── ImageData.cs                 # ML.NET giriş modelleri (ImageData, InMemoryImageData)
│   ├── ImagePrediction.cs           # Tahmin çıktısı, ClassConfidence ve ClassificationResult
│   ├── DatasetSummary.cs            # Veri seti ve eğitim doğruluk metrik modelleri
│   └── image_classifier_model.zip   # Eğitilmiş ML.NET sınıflandırma modeli
├── Services/
│   ├── DatasetLoader.cs             # Etiketli klasör tarama ve geçerli görüntü doğrulama
│   ├── ImageClassifierService.cs    # MobileNetV2 Transfer Learning, tekil & toplu tahmin
│   └── ReportExportService.cs       # CSV, JSON ve TXT tahmin raporu dışa aktarma
├── Forms/
│   ├── MainForm.cs                  # UI olay yönetimi, sürükle-bırak, tema, grafik bar çizimi
│   ├── MainForm.Designer.cs         # Responsive WinForms form yerleşim tanımı
│   └── ModernButton.cs              # Yuvarlak köşeli, ikonlu, durum renkli özel buton kontrolü
├── screenshots/                     # Gerçek uygulama ekran görüntüleri
├── Program.cs                       # Giriş noktası ve CLI test/ekran görüntüsü komutları
└── ImageClassifier.csproj           # .NET 8 x64 proje dosyası
```

---

## 6. Uygulamanın Temel ve Bonus Özellikleri

### Asgari Gereksinimler (40 Puan)
- [x] **Çok Sınıflı Model Eğitimi:** 4 kategorili gerçek fotoğraf veri seti üzerinde ML.NET Transfer Learning eğitimi.
- [x] **Görüntü Seçimi & Önizleme:** Dosya seçme diyaloğu veya sürükle-bırak ile seçilen görselin `PictureBox` üzerinde oran bozulmadan (`Zoom`) gösterilmesi.
- [x] **Tahmin ve Güven Skoru Gösterimi:** Tahmin edilen kategori, olasılık yüzdesi ve çıkarım süresi (ms) gösterimi.
- [x] **Hata Yönetimi:** Eksik dosya, bozuk/geçersiz görüntü, model bulunamama veya yetersiz veri seti durumlarında kontrollü uyarılar.

### İsteğe Bağlı Geliştirmeler (Bonus)
- [x] **3 veya Daha Fazla Kategori:** 4 farklı çiçek kategorisi (`Ayçiçeği`, `Gül`, `Lale`, `Papatya`) + özel klasörle sınırsız kategori eğitimi.
- [x] **Tüm Sınıfların Güven Skorları:** Tüm kategorilerin olasılıklarını azalan sırada gösteren özel `OwnerDraw` görsel progress bar listesi.
- [x] **Klasördeki Tüm Görüntüleri Toplu Tahmin Etme (Batch Prediction):** Seçilen klasördeki tüm görüntüleri tarayıp `DataGridView` tablosunda listeleme; satıra çift tıklayarak görseli inceleme.
- [x] **Tahmin Sonuçlarını Dosyaya Kaydetme:** Toplu tahmin veya tekil tahmin geçmişini **CSV** (Excel uyumlu UTF-8 BOM), **JSON** ve **TXT** rapor formatlarında dışa aktarma.
- [x] **Ek Kullanılabilirlik Özellikleri:** Rastgele örnek test butonu, Açık/Koyu tema (`Dark Mode`) geçişi, uygulama içi model eğitim sekmesi ve canlı eğitim günlüğü.
- [x] **Donmayan Toplu Tahmin:** Klasör taraması arka plan iş parçacığında (`Task.Run`) çalışır; durum çubuğunda ilerleme çubuğu ve `x/y` sayacı gösterilir, tarama sırasında **"Taramayı Durdur"** ile iptal edilebilir (`CancellationToken`).
- [x] **Modern Buton Tasarımı:** Özel `ModernButton` kontrolü ile yuvarlak köşeli, Segoe MDL2 ikonlu butonlar; üzerine gelme / basılma / pasif durum renkleri, birincil (mavi), ikincil ve tehlike (kırmızı "Temizle") türleri. Açık ve koyu temada otomatik renklendirilir.

---

## 7. Kurulum ve Çalıştırma Adımları

### Gereksinimler
* Windows 10 / 11 (x64)
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) veya daha yeni bir SDK + .NET 8 Desktop Runtime (.NET 10 SDK ile test edilmiştir)

### Adım 1: Depoyu Klonlayın
```bash
git clone https://github.com/ismailozdemir27/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
```

### Adım 2: Derleyin ve Çalıştırın
```bash
dotnet build
dotnet run
```

### Alternatif: Komut Satırı Doğrulama Komutları
```bash
# Modeli sıfırdan eğitmek ve örnek tahminler almak için:
dotnet run -- --train-test

# Kayıtlı model yükleme, toplu tahmin ve CSV/JSON/TXT dışa aktarmayı doğrulamak için:
dotnet run -- --verify-services

# Ekran görüntülerini otomatik yenilemek için:
dotnet run -- --generate-screenshots
```

---

## 8. Bilinen Sınırlamalar ve Geliştirme Notları

* **Platform Mimarisi:** `SciSharp.TensorFlow.Redist` yerel bağımlılığı nedeniyle hedef platform `x64` (`win-x64`) olarak yapılandırılmıştır.
* **Eğitim Süresi & İlk Kurulum:** İlk kez `MobileNetV2` eğitimi başlatıldığında ML.NET yaklaşık ~24 MB boyutundaki temel ağırlık dosyasını (`mobilenet_v2.meta`) önbelleğe alır; `ImageClassifierService` bunu kilitlenmesiz (`HttpCompletionOption.ResponseHeadersRead`) atomik indirme ile güvence altına alır.
* **Veri Seti Dengesi:** Özel bir veri setiyle eğitim yaparken her kategori klasöründe en az 5-10 adet net görsel bulunması sınıflandırma doğruluğunu artırır.

---

## 9. Öğrenci Bilgileri

* **Öğrenci Adı Soyadı:** İsmail Özdemir
* **Öğrenci Numarası:** 250541109
* **Ders:** YMH 219 — Nesne Tabanlı Programlama (Kocaeli Üniversitesi)
* **Depo Adı:** `YMH219-ImageClassifier`
