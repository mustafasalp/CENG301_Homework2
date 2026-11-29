using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;

namespace CENG301_Homework2
{
    public partial class Form1 : Form
    {
        private DataTable? _table;
        private DataGridView dgvClusterSizes = null!;
        private DataGridView dgvMembers = null!;
        public Form1()
        {
            InitializeComponent();
            BuildClusterTab();
            AddCaption(cmbX, "X özelliği");
            AddCaption(cmbY, "Y özelliği");
            AddCaption(cmbAlgorithm, "Algoritma");
            AddCaption(cmbMetric, "Mesafe metriği");
            AddCaption(nudK, "k (küme sayısı)");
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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshOriginal();     // cmbY değişince
        }

        private void AddCaption(Control target, string text)
        {
            var caption = new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = SystemColors.GrayText,
                Location = new Point(target.Left, target.Top - 16)
            };
            Controls.Add(caption);
            caption.BringToFront();
        }

        private static string DefaultDatasetFolder()
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "Datasets");
            return Directory.Exists(dir) ? dir : AppContext.BaseDirectory;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Veri dosyaları|*.csv;*.txt|Tüm dosyalar|*.*",
                InitialDirectory = DefaultDatasetFolder()
            };
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Tabloyu doldur.
                _table = DataLoader.Load(ofd.FileName);
                dgvData.DataSource = _table;

                var numeric = DataLoader.GetFeatureColumns(_table).ToArray();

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


                var preset = ColumnPresets.Find(Path.GetFileName(ofd.FileName), numeric);
                if (preset != null)
                {
                    cmbX.SelectedItem = preset.Value.X;
                    cmbY.SelectedItem = preset.Value.Y;
                }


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
            dgvClusterSizes.DataSource = null;
            dgvMembers.DataSource = null;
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
            ShowClusterDetails(pts, res);

            lblStats.Text = $"Nokta: {pts.Count}  |  Küme: {k}  |  Seçilen kenar: {res.Edges.Count}  |  " +
                            $"Süre: {res.ElapsedMs:F2} ms  |  {cmbAlgorithm.Text} / {cmbMetric.Text}";

            tabControl1.SelectedTab = tabPage2;
        }


        private void BuildClusterTab()
        {
            var page = new TabPage("Küme Sonuçları");
            dgvClusterSizes = MakeGrid();
            dgvMembers = MakeGrid();

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layout.Controls.Add(dgvClusterSizes, 0, 0);
            layout.Controls.Add(dgvMembers, 1, 0);

            page.Controls.Add(layout);
            tabControl1.TabPages.Add(page);
        }

        private static DataGridView MakeGrid() => new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };

        private void ShowClusterDetails(List<Point2D> pts, ClusterResult res)
        {
            var sizes = new DataTable();
            sizes.Columns.Add("Küme No", typeof(int));
            sizes.Columns.Add("Nokta Sayısı", typeof(int));
            for (int c = 0; c < res.ClusterSizes.Length; c++)
                sizes.Rows.Add(c, res.ClusterSizes[c]);
            dgvClusterSizes.DataSource = sizes;

            var members = new DataTable();
            members.Columns.Add("Satır No", typeof(int));
            members.Columns.Add("X", typeof(double));
            members.Columns.Add("Y", typeof(double));
            members.Columns.Add("Küme No", typeof(int));
            for (int i = 0; i < pts.Count; i++)
                members.Rows.Add(i + 1, pts[i].X, pts[i].Y, res.Labels[i]);
            dgvMembers.DataSource = members;
        }

        private void btnBenchmark_Click(object sender, EventArgs e)
        {
            using var dsDlg = new FolderBrowserDialog
            {
                Description = "1/2: Veri kümelerinin bulunduğu klasörü seçin (Datasets)",
                SelectedPath = DefaultDatasetFolder()
            };
            if (dsDlg.ShowDialog() != DialogResult.OK) return;

            using var outDlg = new FolderBrowserDialog
            {
                Description = "2/2: Sonuçların yazılacağı klasörü seçin (içine Results klasörü açılır)"
            };
            if (outDlg.ShowDialog() != DialogResult.OK) return;

            btnBenchmark.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                string outDir = ExperimentRunner.RunAll(dsDlg.SelectedPath, outDlg.SelectedPath, msg =>
                {
                    lblStats.Text = msg;
                    Application.DoEvents();     // arayüz donmuş görünmesin
                });
                lblStats.Text = "Deneyler bitti: " + outDir;
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(outDir) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Deney hatası: " + ex.Message);
            }
            finally
            {
                btnBenchmark.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void btnSavePng_Click(object sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog { Description = "Grafiklerin kaydedileceği klasör" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            string name = _table?.TableName ?? "grafik";
            using (var b1 = plotOriginal.RenderToBitmap())
                b1.Save(Path.Combine(dlg.SelectedPath, $"{name}_original.png"), ImageFormat.Png);
            using (var b2 = plotClustered.RenderToBitmap())
                b2.Save(Path.Combine(dlg.SelectedPath, $"{name}_clustered.png"), ImageFormat.Png);
            MessageBox.Show("Kaydedildi.");
        }
    }
}
