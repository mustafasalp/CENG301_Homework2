using System.Diagnostics;

namespace CENG301_Homework2
{
    public static class KruskalClustering
    {
        public static ClusterResult Run(List<Point2D> pts, int k, DistanceMetric metric)
        {
            int n = pts.Count;
            if (k < 1 || k > n) throw new ArgumentException("k, 1 ile n arasında olmalı.");

            var sw = Stopwatch.StartNew();

            // 1) Tam grafın tüm kenarlarını üret: n(n-1)/2 adet
            int m = n * (n - 1) / 2;
            var edges = new Edge[m];
            var weights = new double[m];
            int idx = 0;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    double w = Distance.Compute(pts[i], pts[j], metric);
                    edges[idx] = new Edge(i, j, w);
                    weights[idx] = w;
                    idx++;
                }

            // 2) Kenarları ağırlığa göre küçükten büyüğe sırala: O(E log E)
            Array.Sort(weights, edges);

            // 3) Greedy: bileşen sayısı k olana kadar döngü yapmayan en ucuz kenarı ekle
            var uf = new UnionFind(n);
            var chosen = new List<Edge>(n - k);
            foreach (var e in edges)
            {
                if (uf.Components == k) break;       // n-k birleştirme yapıldı, dur
                if (uf.Union(e.U, e.V)) chosen.Add(e);
            }

            // 4) Her bileşenin başkanını 0..k-1 küme numarasına çevir
            var labels = new int[n];
            var map = new Dictionary<int, int>();
            for (int i = 0; i < n; i++)
            {
                int root = uf.Find(i);
                if (!map.TryGetValue(root, out int c)) { c = map.Count; map[root] = c; }
                labels[i] = c;
            }

            sw.Stop();

            var sizes = new int[k];
            foreach (int l in labels) sizes[l]++;

            return new ClusterResult
            {
                K = k,
                Labels = labels,
                ClusterSizes = sizes,
                Edges = chosen,
                ElapsedMs = sw.Elapsed.TotalMilliseconds
            };
        }
    }
}