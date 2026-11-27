using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace CENG301_Homework2
{
    public class PlotPanel : Panel
    {
        private List<Point2D> _points = new();
        private int[]? _labels;
        private List<Edge>? _edges;
        private bool _showEdges = true;

        [DefaultValue("")]
        public string Title { get; set; } = "";
        private string _xLabel = "", _yLabel = "";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowEdges
        {
            get => _showEdges;
            set { _showEdges = value; Invalidate(); }
        }

        public PlotPanel()
        {
            DoubleBuffered = true;   // titremeyi önler
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void SetData(List<Point2D> points, int[]? labels, List<Edge>? edges,
                            string xLabel, string yLabel)
        {
            _points = points; _labels = labels; _edges = edges;
            _xLabel = xLabel; _yLabel = yLabel;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int left = 50, right = 15, top = 30, bottom = 50;
            var plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
            if (plot.Width < 50 || plot.Height < 50) return;

            using var titleFont = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var font = new Font("Segoe UI", 8f);
            g.DrawString(Title, titleFont, Brushes.Black, 8, 6);

            using var borderPen = new Pen(Color.Silver);
            g.DrawRectangle(borderPen, plot);
            if (_points.Count == 0) return;

            // 1) Veri aralığı + %5 boşluk
            double minX = _points.Min(p => p.X), maxX = _points.Max(p => p.X);
            double minY = _points.Min(p => p.Y), maxY = _points.Max(p => p.Y);
            double padX = (maxX - minX) * 0.05; if (padX == 0) padX = 1;
            double padY = (maxY - minY) * 0.05; if (padY == 0) padY = 1;
            minX -= padX; maxX += padX; minY -= padY; maxY += padY;

            // 2) Veri koordinatı -> ekran koordinatı
            float ToX(double x) => (float)(plot.Left + (x - minX) / (maxX - minX) * plot.Width);
            float ToY(double y) => (float)(plot.Bottom - (y - minY) / (maxY - minY) * plot.Height);

            // 3) Izgara ve eksen değerleri
            using var gridPen = new Pen(Color.FromArgb(230, 230, 230));
            for (int i = 0; i <= 4; i++)
            {
                double vx = minX + (maxX - minX) * i / 4;
                float px = ToX(vx);
                g.DrawLine(gridPen, px, plot.Top, px, plot.Bottom);
                string sx = vx.ToString("G4");
                g.DrawString(sx, font, Brushes.DimGray, px - g.MeasureString(sx, font).Width / 2, plot.Bottom + 3);

                double vy = minY + (maxY - minY) * i / 4;
                float py = ToY(vy);
                g.DrawLine(gridPen, plot.Left, py, plot.Right, py);
                string sy = vy.ToString("G4");
                g.DrawString(sy, font, Brushes.DimGray, plot.Left - g.MeasureString(sy, font).Width - 2, py - 7);
            }
            g.DrawString($"X: {_xLabel}    Y: {_yLabel}", font, Brushes.Black, plot.Left, plot.Bottom + 24);

            g.SetClip(plot);

            // 4) Kenarlar (açılıp kapanabilir)
            if (_showEdges && _edges != null)
            {
                using var edgePen = new Pen(Color.FromArgb(130, 80, 80, 80), 1f);
                foreach (var ed in _edges)
                    g.DrawLine(edgePen,
                        ToX(_points[ed.U].X), ToY(_points[ed.U].Y),
                        ToX(_points[ed.V].X), ToY(_points[ed.V].Y));
            }

            // 5) Noktalar: etiket yoksa tek renk, varsa küme rengi
            int clusterCount = _labels == null ? 1 : _labels.Max() + 1;
            var brushes = new SolidBrush[clusterCount];
            for (int c = 0; c < clusterCount; c++)
                brushes[c] = new SolidBrush(_labels == null ? Color.SlateGray : ColorFromIndex(c));

            const float r = 3f;
            for (int i = 0; i < _points.Count; i++)
            {
                var b = brushes[_labels == null ? 0 : _labels[i]];
                g.FillEllipse(b, ToX(_points[i].X) - r, ToY(_points[i].Y) - r, 2 * r, 2 * r);
            }
            foreach (var b in brushes) b.Dispose();

            g.ResetClip();
        }

        // Altın açı ile birbirinden ayırt edilebilir renkler üretir (HSV -> RGB)
        private static Color ColorFromIndex(int i)
        {
            double h = (i * 137.508) % 360, s = 0.75, v = 0.85;
            double c = v * s, x = c * (1 - Math.Abs((h / 60) % 2 - 1)), m = v - c;
            (double rr, double gg, double bb) = h switch
            {
                < 60 => (c, x, 0.0),
                < 120 => (x, c, 0.0),
                < 180 => (0.0, c, x),
                < 240 => (0.0, x, c),
                < 300 => (x, 0.0, c),
                _ => (c, 0.0, x)
            };
            return Color.FromArgb((int)((rr + m) * 255), (int)((gg + m) * 255), (int)((bb + m) * 255));
        }
    }
}