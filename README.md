# YMH219 - ML.NET ile Görüntü Sınıflandırma (Image Classifier)
> **Kocaeli Üniversitesi — Bilgisayar / Yazılım Mühendisliği**  
> **Ders:** YMH 219 - Nesne Tabanlı Programlama  
> **Ödev:** 7. Ek Uygulama Ödevi — ML.NET Image Classifier  
> **Öğrenci Adı Soyadı:** İsmail Özdemir  
> **Öğrenci Numarası:** 250541109  
> **Son Teslim Tarihi:** 06.12.2026  

---

## 1. Proje Amacı

Bu proje, **Microsoft ML.NET** ve **Windows Forms (.NET 8)** kullanılarak geliştirilen bir görüntü sınıflandırma (Image Classification) masaüstü uygulamasıdır. Eğitimli derin öğrenme modeli (Transfer Learning — ResNetV250) aracılığıyla seçilen görsellerin hangi kategoriye ait olduğunu tahmin eder ve güven skorlarını (olasılık değerlerini) görsel olarak sunar.

---

## 2. Kullanılan Teknolojiler ve Paketler

* **Dil / Çatı:** C# / .NET 8.0 (`net8.0-windows`)
* **Arayüz:** Windows Forms (WinForms)
* **Makine Öğrenmesi:** `Microsoft.ML`, `Microsoft.ML.Vision`, `SciSharp.TensorFlow.Redist`

---

## 3. Geliştirme Süreci (Aşamalı Plan)

* [x] **1. Gün:** Proje iskeleti, `.gitignore`, ML.NET NuGet paket yapılandırması, veri modelleri (`ImageData`, `ImagePrediction`, `DatasetSummary`) ve 4 kategorili çiçek veri setinin (`Papatya`, `Gul`, `Aycicegi`, `Lale`) hazırlanması.
* [x] **2. Gün:** ML.NET (`MobilenetV2`) Transfer Learning model eğitim/tahmin servisi (`ImageClassifierService`), eğitilmiş model (`image_classifier_model.zip`), toplu klasör tahmin ve CSV/JSON/TXT rapor dışa aktarma servislerinin (`ReportExportService`) geliştirilmesi.
* [ ] **3. Gün:** WinForms kullanıcı arayüzü, skor grafikleri, ekran görüntüleri, final dokümantasyon ve sürüm paketi.

---

## 4. Öğrenci Bilgileri

* **Adı Soyadı:** İsmail Özdemir
* **Öğrenci No:** 250541109
* **Depo:** `YMH219-ImageClassifier`
