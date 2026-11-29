namespace CENG301_Homework2
{
    // Prim ve Kruskal'ın ortak çıktısı
    public class ClusterResult
    {
        public int K;
        public int[] Labels = Array.Empty<int>();       // Labels[i] = i. noktanın küme numarası
        public int[] ClusterSizes = Array.Empty<int>(); // her kümedeki nokta sayısı
        public List<Edge> Edges = new();                // seçilen kenarlar (n - k adet)
        public double ElapsedMs;                        // yalnızca algoritma süresi

        public double TotalWeight => Edges.Sum(e => e.Weight); // iki algoritmayı karşılaştırmak için
    }
}
