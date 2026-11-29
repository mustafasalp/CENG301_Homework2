namespace CENG301_Homework2
{
    public static class ColumnPresets
    {
        // (dosya adında geçen parça, X sütunu parçası, Y sütunu parçası) hepsi küçük harf
        private static readonly (string File, string X, string Y)[] Presets =
        {
            ("mall",      "annual income",             "spending score"),
            ("wholesale", "milk",                      "grocery"),
            ("facebook",  "lifetime post total reach", "lifetime engaged users"),
            ("banknote",  "col1",                      "col2"),   // başlıksız dosya: Variance, Skewness
        };

        public static (string X, string Y)? Find(string fileName, IEnumerable<string> numericColumns)
        {
            string f = fileName.ToLowerInvariant();
            var cols = numericColumns.ToList();
            foreach (var p in Presets)
            {
                if (!f.Contains(p.File)) continue;
                string? x = cols.FirstOrDefault(c => c.ToLowerInvariant().Contains(p.X));
                string? y = cols.FirstOrDefault(c => c.ToLowerInvariant().Contains(p.Y));
                if (x != null && y != null) return (x, y);
            }
            return null;   // A grubu dosyaları: ilk iki sayısal sütun yeterli
        }
    }
}