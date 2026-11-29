using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.Text;

namespace CENG301_Homework2
{
    public static class ExperimentRunner
    {
        private const int Warmup = 1;    // JIT ısınma turu, ölçülmez
        private const int Repeats = 5;   // ölçülen tekrar, ortalaması alınır
        private static readonly int[] KValues = { 2, 3, 5, 7 };
        private static readonly int[] SizeSteps = { 100, 250, 500, 1000 };

        public static string RunAll(string rootFolder, Action<string> log)
        {
            string outDir = Path.Combine(rootFolder, "Results");
            string imgDir = Path.Combine(outDir, "images");
            Directory.CreateDirectory(imgDir);

            var main = new StringBuilder();
            main.AppendLine("Veri Kümesi;Grup;Nokta Sayısı;X Özelliği;Y Özelliği;Algoritma;Metrik;Ölçekleme;k;Küme Büyüklükleri;Toplam Kenar Ağırlığı;Süre (ms);Ayrılan Bellek (KB)");
            var scale = new StringBuilder();
            scale.AppendLine("Veri Kümesi;n;Tam Graf Kenar Sayısı;Algoritma;Süre (ms);Ayrılan Bellek (KB)");
            var ablation = new StringBuilder();
            ablation.AppendLine("Veri Kümesi;Metrik;Ölçekleme;k;Küme Büyüklükleri");

            var plot = new PlotPanel();

            foreach (var file in FindDatasetFiles(rootFolder))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                string safe = Safe(name);

                DataTable table;
                try { table = DataLoader.Load(file); }
                catch { log($"Atlandı (okunamadı): {name}"); continue; }

                var numeric = table.Columns.Cast<DataColumn>()
                                   .Where(c => c.DataType == typeof(double))
                                   .Select(c => c.ColumnName).ToList();
                if (numeric.Count < 2) { log($"Atlandı (sayısal sütun yok): {name}"); continue; }

                // B grubu (gerçek veri): ölçekle. A grubu: iki eksen aynı birimde, ölçekleme yok.
                var preset = ColumnPresets.Find(Path.GetFileName(file), numeric);
                bool isB = preset != null;
                string xc = isB ? preset!.Value.X : numeric[0];
                string yc = isB ? preset!.Value.Y : numeric[1];

                var pts = DataLoader.GetPoints(table, xc, yc);
                var algoPts = isB ? Distance.MinMaxScale(pts) : pts;
                string scaledText = isB ? "Evet" : "Hayır";
                int n = pts.Count;

                SaveImage(plot, pts, null, null, xc, yc,
                          $"{name} - Orijinal (n={n})", Path.Combine(imgDir, $"{safe}_original.png"));

                // Deney 1: farklı k değerleri, iki algoritma
                foreach (int k in KValues)
                {
                    if (k > n) continue;
                    foreach (string alg in new[] { "Prim", "Kruskal" })
                    {
                        var (res, ms, kb) = Measure(() => Run(alg, algoPts, k, DistanceMetric.Euclidean));
                        main.AppendLine(string.Join(";", name, isB ? "B" : "A", n, xc, yc, alg,
                            "Euclidean", scaledText, k, Sizes(res), F(res.TotalWeight, "F6"), F(ms, "F2"), F(kb, "F0")));

                        if (alg == "Prim")
                            SaveImage(plot, pts, res.Labels, res.Edges, xc, yc,
                                      $"{name} - Prim, k={k}", Path.Combine(imgDir, $"{safe}_k{k}.png"));
                    }
                    log($"{name}: k={k} tamam");
                }

                // Deney 2: metrik ve ölçekleme etkisi (k=3, Prim)
                foreach (var metric in Enum.GetValues<DistanceMetric>())
                    foreach (bool useScale in new[] { false, true })
                    {
                        var input = useScale ? Distance.MinMaxScale(pts) : pts;
                        var r = PrimClustering.Run(input, 3, metric);
                        ablation.AppendLine(string.Join(";", name, metric, useScale ? "Evet" : "Hayır", 3, Sizes(r)));
                    }

                // Deney 3: nokta sayısına göre süre ve bellek (1000+ noktalı setlerde)
                if (n >= 1000)
                {
                    foreach (int size in SizeSteps)
                    {
                        var sub = Subsample(algoPts, size);
                        foreach (string alg in new[] { "Prim", "Kruskal" })
                        {
                            var (_, ms, kb) = Measure(() => Run(alg, sub, 3, DistanceMetric.Euclidean));
                            scale.AppendLine(string.Join(";", name, size, (long)size * (size - 1) / 2,
                                alg, F(ms, "F2"), F(kb, "F0")));
                        }
                        log($"{name}: n={size} ölçekleme tamam");
                    }
                }
            }

            var utf8 = new UTF8Encoding(true);   // Excel Türkçe karakterleri doğru göstersin
            File.WriteAllText(Path.Combine(outDir, "results_k_sweep.csv"), main.ToString(), utf8);
            File.WriteAllText(Path.Combine(outDir, "results_scalability.csv"), scale.ToString(), utf8);
            File.WriteAllText(Path.Combine(outDir, "results_metric_scaling.csv"), ablation.ToString(), utf8);
            return outDir;
        }

        private static ClusterResult Run(string alg, List<Point2D> pts, int k, DistanceMetric metric) =>
            alg == "Prim" ? PrimClustering.Run(pts, k, metric) : KruskalClustering.Run(pts, k, metric);

        // Isınma turu + Repeats tekrar; ortalama süre ve son çalışmanın ayrılan belleği
        private static (ClusterResult Result, double Ms, double Kb) Measure(Func<ClusterResult> run)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            for (int i = 0; i < Warmup; i++) run();

            double totalMs = 0;
            long bytes = 0;
            ClusterResult last = null!;
            for (int i = 0; i < Repeats; i++)
            {
                long before = GC.GetAllocatedBytesForCurrentThread();
                last = run();
                bytes = GC.GetAllocatedBytesForCurrentThread() - before;
                totalMs += last.ElapsedMs;   // yalnızca algoritma süresi
            }
            return (last, totalMs / Repeats, bytes / 1024.0);
        }

        // Düzgün aralıklı, tekrarlanabilir alt küme
        private static List<Point2D> Subsample(List<Point2D> pts, int size)
        {
            if (size >= pts.Count) return pts;
            var result = new List<Point2D>(size);
            for (int i = 0; i < size; i++)
                result.Add(pts[(int)((long)i * pts.Count / size)]);
            return result;
        }

        private static void SaveImage(PlotPanel plot, List<Point2D> pts, int[]? labels, List<Edge>? edges,
                                      string xc, string yc, string title, string path)
        {
            plot.Title = title;
            plot.SetData(pts, labels, edges, xc, yc);
            using var bmp = plot.RenderToBitmap();
            bmp.Save(path, ImageFormat.Png);
        }

        private static List<string> FindDatasetFiles(string root)
        {
            string sep = Path.DirectorySeparatorChar.ToString();
            return Directory.GetFiles(root, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                .Where(f => !f.Contains(sep + "bin" + sep) && !f.Contains(sep + "obj" + sep)
                         && !f.Contains(sep + ".vs" + sep) && !f.Contains(sep + "Results" + sep))
                .OrderBy(f => f)
                .ToList();
        }

        private static string Sizes(ClusterResult r) =>
            string.Join("|", r.ClusterSizes.OrderByDescending(s => s));

        private static string Safe(string s) =>
            string.Concat(s.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_'));

        private static string F(double v, string fmt) => v.ToString(fmt, CultureInfo.CurrentCulture);
    }
}