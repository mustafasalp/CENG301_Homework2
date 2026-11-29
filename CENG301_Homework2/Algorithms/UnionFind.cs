namespace CENG301_Homework2
{
    public class UnionFind
    {
        private readonly int[] parent;
        private readonly int[] rank;
        public int Components { get; private set; }

        public UnionFind(int n)
        {
            parent = new int[n];
            rank = new int[n];
            for (int i = 0; i < n; i++) parent[i] = i;   // başta herkes kendi kümesinin başkanı
            Components = n;
        }

        public int Find(int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];   // path halving: yolu kısaltır
                x = parent[x];
            }
            return x;
        }

        public bool Union(int a, int b)
        {
            int ra = Find(a), rb = Find(b);
            if (ra == rb) return false;          // zaten aynı bileşen: kenar döngü yapar

            if (rank[ra] < rank[rb]) (ra, rb) = (rb, ra);
            parent[rb] = ra;                     // alçak ağacı yükseğin altına bağla
            if (rank[ra] == rank[rb]) rank[ra]++;
            Components--;
            return true;
        }
    }
}