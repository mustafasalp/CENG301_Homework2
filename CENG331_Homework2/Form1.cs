using System.Data;
using System.Diagnostics;

namespace CENG301_Homework2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnLoad.Click += btnLoad_Click;
            btnRun.Click += btnRun_Click;

            cmbAlgorithm.Items.AddRange(new object[] { "Prim", "Kruskal" });
            cmbAlgorithm.SelectedIndex = 0;
            cmbMetric.Items.AddRange(Enum.GetNames(typeof(DistanceMetric)));
            cmbMetric.SelectedIndex = 0;
            chkShowEdges.Checked = true;

            chkShowEdges.CheckedChanged += (s, e) => plotClustered.ShowEdges = chkShowEdges.Checked;
            cmbX.SelectedIndexChanged += (s, e) => RefreshOriginal();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshOriginal();     // cmbY değişince
        }
        private DataTable? _table;

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Veri dosyaları|*.csv;*.txt|Tüm dosyalar|*.*"
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Tabloyu doldur.
                _table = DataLoader.Load(ofd.FileName);
                dgvData.DataSource = _table;

                var numeric = _table.Columns.Cast<DataColumn>()
                                    .Where(c => c.DataType == typeof(double))
                                    .Select(c => c.ColumnName)
                                    .ToArray();

                if (numeric.Length < 2)
                {
                    MessageBox.Show("En az iki sayısal sütun gerekli.");
                    return;
                }

                cmbX.Items.Clear(); cmbY.Items.Clear(); // Boşalt.
                cmbX.Items.AddRange(numeric);
                cmbY.Items.AddRange(numeric);
                cmbX.SelectedIndex = 0;
                cmbY.SelectedIndex = 1;


                // nudK oluşmasını istediğin cluster sayısı, minimum 1 maximum nokta sayısı kadar olur.
                lblCount.Text = $"n: {_table.Rows.Count}";
                lblFileName.Text = $"{ofd.SafeFileName}";
                nudK.Minimum = 1;
                nudK.Maximum = _table.Rows.Count; // txt'ler için ilk 2, csv'ler için raporda verilen değerler alınıyor.
                nudK.Value = Math.Min(3, _table.Rows.Count);
                RefreshOriginal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya yüklenemedi: " + ex.Message);
            }
        }
        private void RefreshOriginal()
        {
            if (_table == null || cmbX.SelectedItem == null || cmbY.SelectedItem == null) return;
            string xn = cmbX.SelectedItem.ToString()!, yn = cmbY.SelectedItem.ToString()!;
            var pts = DataLoader.GetPoints(_table, xn, yn);

            plotOriginal.SetData(pts, null, null, xn, yn);
            plotClustered.SetData(new List<Point2D>(), null, null, xn, yn);   // yeni veri: sonucu temizle
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (_table == null) return;
            string xn = cmbX.SelectedItem!.ToString()!, yn = cmbY.SelectedItem!.ToString()!;

            var pts = DataLoader.GetPoints(_table, xn, yn);                       // çizim: orijinal koordinatlar
            var algoPts = chkScale.Checked ? Distance.MinMaxScale(pts) : pts;     // algoritma: ölçekli koordinatlar
            int k = (int)nudK.Value;
            var metric = (DistanceMetric)cmbMetric.SelectedIndex;

            ClusterResult res = cmbAlgorithm.SelectedIndex == 0
                ? PrimClustering.Run(algoPts, k, metric)
                : KruskalClustering.Run(algoPts, k, metric);

            plotClustered.SetData(pts, res.Labels, res.Edges, xn, yn);

            lblStats.Text = $"Nokta: {pts.Count}  |  Küme: {k}  |  Seçilen kenar: {res.Edges.Count}  |  " +
                            $"Süre: {res.ElapsedMs:F2} ms  |  {cmbAlgorithm.Text} / {cmbMetric.Text}";

            tabControl1.SelectedTab = tabPage2;
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
