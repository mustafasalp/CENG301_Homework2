# CENG301 Ödev 2: Greedy Algoritmalar ile Graf Tabanlı Kümeleme

**Ad Soyad:** Mustafa Salih ALP  **Numara:** 230401025  
**Ders:** Algoritma Analizi ve Tasarımı (2026)

İki boyutlu noktaları, Prim veya Kruskal tabanlı greedy algoritmayla tam olarak **k** kümeye ayıran C# WinForms masaüstü uygulaması. Yaklaşım **single-linkage** kümelemedir: noktalar tam graf olarak düşünülür, kenar ağırlığı seçilen uzaklık metriğidir, MST'nin en ağır k−1 kenarı atılınca (Kruskal'da bileşen sayısı k olunca durulunca) geriye k bağlı parça kalır.

MST, Prim, Kruskal, Union-Find ve uzaklık metrikleri hazır kütüphane kullanılmadan, bu projenin kendi kaynak kodunda yazılmıştır. Yardımcı kütüphaneler yalnızca dosya okuma, veri tablosu, arayüz ve grafik çizimi için kullanılmıştır.

## Gereksinimler

- Windows 10/11
- .NET 10 SDK (`net10.0-windows`) ve bu sürümü destekleyen bir Visual Studio
- NuGet paketi: `ReaLTaiizor` (arayüz teması). İlk açılışta otomatik geri yüklenir, internet gerekir.

## Kurulum ve çalıştırma

1. `CENG301_Homework2.slnx` dosyasını Visual Studio ile açın.
2. `F5` ile derleyip çalıştırın. Veri kümeleri derleme çıktısına otomatik kopyalanır (`Datasets` klasörü).
3. **Upload File** ile bir veri kümesi seçin. Dosya açma penceresi `Datasets` klasöründe açılır.
4. Sol panelden X ve Y özelliğini, algoritmayı (Prim / Kruskal), mesafe metriğini ve **k** değerini seçin. İsterseniz **Ölçekle** (min-max) kutusunu işaretleyin.
5. **Run** ile kümeleyin.

Komut satırından: `dotnet run --project CENG301_Homework2/CENG301_Homework2.csproj`

## Arayüz

| Alan | Açıklama |
|---|---|
| Sol panel | Dosya yükleme, nokta sayısı, X/Y seçimi, algoritma, metrik, ölçekleme, k, kenarları göster, Run |
| **Görselleştirme** sekmesi | Solda orijinal veri (tek renk), sağda kümeleme sonucu (küme başına bir renk). **Kenarları göster** kutusu, algoritmanın seçtiği kenarları sağdaki grafikte açar ve kapatır. |
| **Veri Tablosu** sekmesi | Yüklenen dosyanın tablo hali |
| **Küme Sonuçları** sekmesi | Her kümedeki nokta sayısı ve her noktanın küme üyeliği |
| Alt çubuk | Nokta sayısı, k, seçilen kenar sayısı, algoritmanın çalışma süresi (dosya yükleme ve çizim dahil değildir) |
| **Grafikleri PNG Kaydet** | Orijinal ve kümeli grafiği resim olarak kaydeder |
| **Deneyleri Çalıştır** | Tüm veri kümelerinde deneyleri otomatik koşturur (aşağıya bakın) |

İkiden fazla sütunu olan dosyalarda yalnızca seçilen iki sayısal özellik kullanılır. Sınıf etiketi sütunları (Banknote `Class`, A grubundaki 3. sütun) seçim listesinde çıkmaz ve algoritmaya girmez.

## Veri kümeleri (10 adet: A grubundan 6, B grubundan 4)

| Küme | Grup | Nokta | Kullanılan özellikler |
|---|---|---|---|
| Aggregation | A | 788 | X, Y |
| asymmetric | A | 1000 | X, Y |
| flame | A | 240 | X, Y |
| overlap | A | 1000 | X, Y |
| skewed | A | 1000 | X, Y |
| spiral | A | 312 | X, Y |
| Mall Customers | B | 200 | Annual Income (k$) / Spending Score (1-100) |
| Wholesale Customers | B | 440 | Milk / Grocery |
| Facebook Metrics | B | 500 | Lifetime Post Total Reach / Lifetime Engaged Users |
| Banknote Authentication | B | 1372 | Variance / Skewness |

Banknote dosyasında başlık satırı yoktur. Sütun adları UCI açıklamasından alınmıştır: Variance, Skewness, Curtosis, Entropy ve sınıf etiketi. Hiçbir veri kümesinde alt küme (subsample) kullanılmamıştır, tüm noktalar işlenir. Nokta sayısına göre süre deneyi için düzgün aralıklı, tekrarlanabilir alt kümeler (100, 250, 500, 1000) otomatik üretilir.

## Klasör yapısı

```
CENG301_Homework2/
├─ README.md
├─ CENG301_Homework2.slnx
├─ Docs/
│  ├─ ceng301_odev2.pdf          Ödev metni
│  └─ Rapor.pdf                  Teknik rapor
├─ Results/                      "Deneyleri Çalıştır" çıktıları
│  ├─ results_k_sweep.csv, results_scalability.csv, results_metric_scaling.csv
│  └─ images/                    10 veri kümesi için orijinal ve k = 2, 3, 5, 7 kümeli grafikler
└─ CENG301_Homework2/            Proje
   ├─ Algorithms/
   │  ├─ PrimClustering.cs       Prim: O(n²) zaman, O(n) bellek, sonra k−1 en ağır kenarı sil
   │  ├─ KruskalClustering.cs    Kruskal: kenarları sırala, bileşen sayısı k olunca dur
   │  ├─ UnionFind.cs            Path halving + union by rank
   │  └─ Distance.cs             Euclidean, Manhattan, Chebyshev, min-max ölçekleme
   ├─ Models/                    Point2D, Edge, ClusterResult
   ├─ DataAccess/
   │  ├─ DataLoader.cs           CSV/TXT okuma, ayraç ve başlık tespiti
   │  └─ ColumnPresets.cs        Başlıksız dosyalar için sütun adları, B grubu X/Y ön seçimi
   ├─ Experiments/
   │  └─ ExperimentRunner.cs     Deney otomasyonu
   ├─ UI/
   │  ├─ Form1.cs, Form1.Designer.cs, Form1.resx
   │  └─ PlotPanel.cs            Kendi yazdığımız grafik çizim kontrolü
   ├─ Datasets/
   │  ├─ GroupA/                 6 adet iki boyutlu benchmark kümesi
   │  └─ GroupB/                 4 adet gerçek dünya veri kümesi
   └─ Program.cs
```

## Algoritmalar

- **Prim tabanlı:** Mesafeler anında hesaplanır, mesafe matrisi saklanmaz. `key[]`, `parent[]` ve `inTree[]` dizileriyle MST kurulur, en ağır k−1 kenar silinir, kalan kenarlarla BFS yapılarak bileşenler (kümeler) etiketlenir.
- **Kruskal tabanlı:** Tam grafın n(n−1)/2 kenarı üretilip ağırlığa göre sıralanır. Union-Find ile döngü yapmayan en ucuz kenar eklenir, bileşen sayısı k olduğunda durulur (n−k kenar seçilir).
- İki algoritma aynı kenar kümesini seçer, aynı küme üyeliklerini verir (eşit uzunlukta kenarlar dışında). Toplam kenar ağırlıkları birebir aynıdır.

| | Zaman | Bellek |
|---|---|---|
| Prim | O(n²) | O(n) |
| Kruskal | O(n² log n) | O(n²) |

Süre ölçümü yalnızca algoritmayı kapsar: Prim için MST, kesme ve etiketleme; Kruskal için kenar üretimi, sıralama, Union-Find ve etiketleme.

## Deneyler

**Deneyleri Çalıştır** düğmesi önce veri kümeleri klasörünü (`Datasets`), sonra sonuçların yazılacağı klasörü sorar ve seçilen klasörün içine `Results` klasörünü oluşturur:

- `results_k_sweep.csv`: her veri kümesi için k = 2, 3, 5, 7 ve iki algoritma: küme büyüklükleri, toplam kenar ağırlığı, süre, ayrılan bellek
- `results_scalability.csv`: 1000 ve üzeri noktalı kümelerde n = 100, 250, 500, 1000 için süre ve bellek (Prim ve Kruskal)
- `results_metric_scaling.csv`: k = 3'te üç mesafe metriğinin ve ölçeklemenin açık/kapalı durumunun küme büyüklüklerine etkisi
- `images/`: her veri kümesi için orijinal ve her k için kümeli (kenarlı) grafik

Her ölçüm bir ısınma turu (JIT) ve 5 tekrarın ortalamasıdır. Ölçekleme kararı: A grubunda iki eksen aynı birimde olduğu için ölçeksiz, B grubunda özelliklerin aralıkları çok farklı olduğu için min-max ölçekli çalıştırılır.

## Sonuçlar (özet)

Ayrıntılar `Docs/Rapor.pdf` içindedir, ham tablolar `Results/` klasöründedir.

- Prim ve Kruskal, 40 (veri kümesi, k) çiftinin tamamında aynı küme büyüklüklerini ve aynı toplam kenar ağırlığını verir.
- Kruskal, Prim'den 1,8 ile 5,8 kat arasında (ortanca 3,4 kat) daha yavaştır. n 100'den 1000'e çıkınca Prim'in süresi yaklaşık 90 kat (O(n²)), Kruskal'ın yaklaşık 142 kat (O(n² log n)) artar. n = 1000'de ayrılan bellek Prim'de yaklaşık 154 KB, Kruskal'da yaklaşık 11,7 MB'dır (O(n) ve O(n²)).
- Başarılı örnek: Spiral, k = 3 → 106, 105, 101 noktalık üç sarmal. Başarısız örnekler: Flame (k = 3 → 238, 1, 1), Overlap ve gerçek veri kümeleri (bir dev küme ve çok küçük kümeler). Sebep, single-linkage'ın aykırı noktalara ve nokta köprülerine (chaining) duyarlı olmasıdır.

## Notlar

- Single-linkage aykırı noktalara duyarlıdır: uçta duran tek bir nokta tek başına küme olabilir (örneğin Flame'de k = 3). Bu davranış teknik raporda yorumlanmıştır.
- Kruskal'ın O(n²) belleği n = 1372 (Banknote) için yaklaşık 1 milyon kenar demektir, bu boyutta sorunsuz çalışır.
- Eşit uzunlukta kenarlar olduğunda küme üyelikleri iki algoritma arasında küçük farklılık gösterebilir. Küme sayısı ve toplam kenar ağırlığı değişmez.
- Yapay zekâ araçlarından tasarım, kod üretimi ve hata ayıklamada yararlanılmıştır. Algoritmanın işleyişi, greedy kararlar, veri yapıları ve karmaşıklık analizi sözlü kontrolde açıklanacaktır.

## Kaynaklar

- Veri kümeleri (A grubu): University of Eastern Finland, Clustering Datasets, https://cs.joensuu.fi/sipu/datasets/
- Banknote Authentication: Lohweg, V. (2012). UCI Machine Learning Repository, https://archive.ics.uci.edu/datasets
- Cormen, Leiserson, Rivest, Stein. *Introduction to Algorithms*: MST (Prim, Kruskal), Union-Find
