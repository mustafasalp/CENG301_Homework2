using System.Diagnostics;

namespace CENG301_Homework2
{
    public readonly record struct Edge(int U, int V, double Weight);

    public class ClusterResult
    {
        public int K;
        public int[] Labels = Array.Empty<int>();       // Labels[i] = i. noktanın küme numarası
        public int[] ClusterSizes = Array.Empty<int>(); // her kümedeki nokta sayısı
        public List<Edge> Edges = new();                // seçilen kenarlar (n - k adet)
        public double ElapsedMs;                        // sadece algoritma süresi

        public double TotalWeight => Edges.Sum(e => e.Weight); // Karşılaştırma için toplam kenar ağırlığı
    }

    public static class PrimClustering
    {
        public static ClusterResult Run(List<Point2D> pts, int k, DistanceMetric metric)
        {
            int n = pts.Count;
            if (k < 1 || k > n) throw new ArgumentException("k, 1 ile n arasında olmalı.");

            var sw = Stopwatch.StartNew();

            // 1) Prim ile MST (O(n²), mesafeler anında hesaplanır, matris tutulmaz)
            var key = new double[n];      // key[v]: v'yi ağaca bağlayan şu anki en ucuz kenar
            var parent = new int[n];      // parent[v]: o kenarın ağaçtaki ucu
            var inTree = new bool[n];
            Array.Fill(key, double.PositiveInfinity);
            Array.Fill(parent, -1);
            key[0] = 0;

            var mst = new List<Edge>(n - 1);

            for (int iter = 0; iter < n; iter++)
            {
                // Greedy seçim: ağaç dışındaki en küçük key'li nokta
                int u = -1;
                double best = double.PositiveInfinity;
                for (int i = 0; i < n; i++)
                    if (!inTree[i] && key[i] < best) { best = key[i]; u = i; }

                inTree[u] = true;
                if (parent[u] != -1) mst.Add(new Edge(parent[u], u, key[u]));

                // u'nun eklenmesiyle diğer noktaların key'lerini güncelle
                for (int v = 0; v < n; v++)
                {
                    if (inTree[v]) continue;
                    double w = Distance.Compute(pts[u], pts[v], metric);
                    if (w < key[v]) { key[v] = w; parent[v] = u; }
                }
            }

            // 2) En ağır k-1 kenarı sil, kalan n-k kenar seçilmiş kenarlardır
            var kept = mst.OrderByDescending(e => e.Weight).Skip(k - 1).ToList();

            // 3) Kalan kenarlarla bağlı bileşenleri bul (BFS), her bileşen bir küme
            var labels = LabelComponents(n, kept);

            sw.Stop();

            var sizes = new int[k];
            foreach (int l in labels) sizes[l]++;

            return new ClusterResult
            {
                K = k,
                Labels = labels,
                ClusterSizes = sizes,
                Edges = kept,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }

        private static int[] LabelComponents(int n, List<Edge> edges)
        {
            var adj = new List<int>[n];
            for (int i = 0; i < n; i++) adj[i] = new List<int>();
            foreach (var e in edges) { adj[e.U].Add(e.V); adj[e.V].Add(e.U); }

            var labels = new int[n];
            Array.Fill(labels, -1);
            int cluster = 0;
            var queue = new Queue<int>();

            for (int s = 0; s < n; s++)
            {
                if (labels[s] != -1) continue;
                labels[s] = cluster;
                queue.Enqueue(s);
                while (queue.Count > 0)
                {
                    int x = queue.Dequeue();
                    foreach (int y in adj[x])
                        if (labels[y] == -1) { labels[y] = cluster; queue.Enqueue(y); }
                }
                cluster++;
            }
            return labels;
        }
    }
}