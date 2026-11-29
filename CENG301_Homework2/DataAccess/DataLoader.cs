using System.Data;
using System.Globalization;

namespace CENG301_Homework2
{
    public static class DataLoader
    {
        public static DataTable Load(string path)
        {
            var lines = File.ReadAllLines(path)
                            .Where(l => !string.IsNullOrWhiteSpace(l))
                            .ToList();
            if (lines.Count == 0)
                throw new Exception("Dosya boş.");

            char delimiter = DetectDelimiter(lines);
            var rows = lines.Select(l => Split(l, delimiter)).ToList();

            // İlk satırda hiç sayı yoksa başlık satırıdır
            bool hasHeader = rows[0].All(c => !TryParse(c, out _));

            int colCount = rows[0].Length;
            string[] headers = new string[colCount];
            string[]? known = hasHeader ? null : ColumnPresets.HeadersFor(Path.GetFileName(path), colCount);
            for (int j = 0; j < colCount; j++)
                headers[j] = hasHeader ? rows[0][j] : (known?[j] ?? $"Col{j + 1}");

            var dataRows = hasHeader ? rows.Skip(1).ToList() : rows;

            var table = new DataTable(Path.GetFileNameWithoutExtension(path));
            var used = new HashSet<string>();

            for (int j = 0; j < colCount; j++)
            {
                bool isNumeric = dataRows.All(r => j < r.Length && TryParse(r[j], out _));

                // Aynı isimli iki sütun DataTable'da hata verir, ismi benzersiz yap
                string name = string.IsNullOrWhiteSpace(headers[j]) ? $"Col{j + 1}" : headers[j];
                while (!used.Add(name)) name += "_";

                var column = table.Columns.Add(name, isNumeric ? typeof(double) : typeof(string));
                if (name.EndsWith(ColumnPresets.LabelSuffix))
                    column.ExtendedProperties["IsLabel"] = true;   // sınıf etiketi: algoritmaya girmez
            }

            foreach (var r in dataRows)
            {
                var values = new object[colCount];
                for (int j = 0; j < colCount; j++)
                {
                    string cell = j < r.Length ? r[j] : "";
                    if (table.Columns[j].DataType == typeof(double))
                    {
                        TryParse(cell, out double v);
                        values[j] = v;
                    }
                    else values[j] = cell;
                }
                table.Rows.Add(values);
            }
            return table;
        }

        // X/Y olarak seçilebilecek sütunlar: sayısal olanlar, sınıf etiketi hariç
        public static List<string> GetFeatureColumns(DataTable table) =>
            table.Columns.Cast<DataColumn>()
                 .Where(c => c.DataType == typeof(double) && !ColumnPresets.IsLabel(c))
                 .Select(c => c.ColumnName)
                 .ToList();

        // Seçilen iki sütundan nokta listesi üretir
        public static List<Point2D> GetPoints(DataTable table, string xCol, string yCol)
        {
            var points = new List<Point2D>(table.Rows.Count);
            foreach (DataRow row in table.Rows)
                points.Add(new Point2D((double)row[xCol], (double)row[yCol]));
            return points;
        }

        // Dosyanın ayırıcısını (; sekme , boşluk) ilk 20 satırdan otomatik bulur
        private static char DetectDelimiter(List<string> lines)
        {
            char[] candidates = { ';', '\t', ',', ' ' };
            foreach (char c in candidates)
            {
                var counts = lines.Take(20).Select(l => Split(l, c).Length).ToList();
                if (counts[0] > 1 && counts.Distinct().Count() == 1)
                    return c;
            }
            throw new Exception("Ayraç tespit edilemedi.");
        }

        private static string[] Split(string line, char delimiter)
        {
            string[] parts = delimiter == ' '
                ? line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                : line.Split(delimiter);
            return parts.Select(p => p.Trim().Trim('"')).ToArray();
        }

        private static bool TryParse(string s, out double v) =>
            double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
    }
}
