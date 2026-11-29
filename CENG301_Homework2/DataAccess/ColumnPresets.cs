using System.Data;

namespace CENG301_Homework2
{
    public static class ColumnPresets
    {
        // Sınıf etiketi sütunlarının adının sonuna eklenir; bu sütunlar X/Y seçiminde çıkmaz
        public const string LabelSuffix = " (etiket)";

        // (dosya adında geçen parça, X sütunu parçası, Y sütunu parçası) hepsi küçük harf
        private static readonly (string File, string X, string Y)[] Presets =
        {
            ("mall",      "annual income",             "spending score"),
            ("wholesale", "milk",                      "grocery"),
            ("facebook",  "lifetime post total reach", "lifetime engaged users"),
            ("banknote",  "variance",                  "skewness"),
        };

        // Başlıksız dosyalar için sütun adları (UCI açıklamasına göre)
        public static string[]? HeadersFor(string fileName, int colCount)
        {
            string f = fileName.ToLowerInvariant();
            if (f.Contains("banknote") && colCount == 5)
                return new[] { "Variance", "Skewness", "Curtosis", "Entropy", "Class" + LabelSuffix };
            if (colCount == 2) return new[] { "X", "Y" };
            if (colCount == 3) return new[] { "X", "Y", "Label" + LabelSuffix };
            return null;
        }

        public static bool IsLabel(DataColumn column) => column.ExtendedProperties.ContainsKey("IsLabel");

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
            return null;   // A grubu dosyaları: ilk iki sayısal sütun (X, Y) yeterli
        }
    }
}
