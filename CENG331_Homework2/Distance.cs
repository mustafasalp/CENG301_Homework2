using System;
using System.Collections.Generic;
using System.Text;

namespace CENG301_Homework2
{
    public enum DistanceMetric { Euclidean, Manhattan, Chebyshev }

    public static class Distance
    {
        public static double Compute(Point2D a, Point2D b, DistanceMetric metric)
        {
            double dx = Math.Abs(a.X - b.X);
            double dy = Math.Abs(a.Y - b.Y);
            return metric switch
            {
                DistanceMetric.Euclidean => Math.Sqrt(dx * dx + dy * dy),
                DistanceMetric.Manhattan => dx + dy,
                DistanceMetric.Chebyshev => Math.Max(dx, dy),
                _ => throw new ArgumentException("Bilinmeyen metrik")
            };
        }

        // Min-max ölçekleme: her özelliği [0,1] aralığına çeker
        public static List<Point2D> MinMaxScale(List<Point2D> pts)
        {
            double minX = pts.Min(p => p.X), maxX = pts.Max(p => p.X);
            double minY = pts.Min(p => p.Y), maxY = pts.Max(p => p.Y);
            double rx = maxX - minX == 0 ? 1 : maxX - minX;
            double ry = maxY - minY == 0 ? 1 : maxY - minY;
            return pts.Select(p => new Point2D((p.X - minX) / rx, (p.Y - minY) / ry)).ToList();
        }
    }
}
