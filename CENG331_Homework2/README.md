# CENG301 Ödev 2: Greedy Algoritmalar ile Graf Tabanlı Kümeleme

Ad Soyad: Mustafa Salih ALP   Numara: 230401025

## Proje
2B noktaları Prim veya Kruskal tabanlı greedy algoritmayla k kümeye ayıran
C# WinForms masaüstü uygulaması (single-linkage kümeleme).
Algoritmalar (Prim, Kruskal, Union-Find, mesafe metrikleri) hazır kütüphane
kullanılmadan, kendi kaynak kodumuzda yazılmıştır.

## Gereksinimler
- Windows, Visual Studio 2022 ([csproj'daki TargetFramework]) 
- NuGet paketi: ReaLTaiizor (ilk açılışta otomatik geri yüklenir, internet gerekir)

## Çalıştırma
1. Çözümü Visual Studio ile aç, F5 ile çalıştır.
2. "Upload File" ile bir veri seti seç (Data A / Data B klasörleri).
3. X ve Y özelliklerini, algoritmayı (Prim/Kruskal), mesafe metriğini ve k değerini seç.
   B grubu veri setlerinde sütunlar otomatik seçilir.
4. "Run" ile kümele. Sekmeler: Görselleştirme (orijinal + sonuç, kenarlar
   açılıp kapanır), Veri Tablosu, Küme Sonuçları (boyutlar ve üyelikler).
5. "Deneyleri Çalıştır": veri setlerinin bulunduğu ana klasörü seç; `Results`
   klasörüne CSV tabloları ve PNG grafikleri yazılır.

## Dosyalar
- DataLoader.cs: dosya okuma, ayraç/başlık tespiti
- Distance.cs: Euclidean, Manhattan, Chebyshev, min-max ölçekleme
- PrimClustering.cs / KruskalClustering.cs / UnionFind.cs: greedy kümeleme
- PlotPanel.cs: grafik çizimi
- ExperimentRunner.cs: deney otomasyonu
- ColumnPresets.cs: B grubu için X/Y sütun ön seçimi

## Notlar
- Süre ölçümü yalnızca algoritmayı kapsar (dosya yükleme ve çizim hariç).
- Teknik rapor: Rapor.pdf