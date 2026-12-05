using System.Globalization;
using System.Text;
using Novolis.Astro.Abstractions;

namespace Novolis.Astro.Plotting;

/// <summary>Exports a path as a simple SVG polyline.</summary>
public static class PathSvgExporter
{
    /// <summary>Builds an SVG document for the given waypoint coordinates.</summary>
    public static string Export(IReadOnlyList<StarCoords> waypoints, int width = 800, int height = 600, int margin = 40)
    {
        ArgumentNullException.ThrowIfNull(waypoints);
        if (waypoints.Count == 0)
            return """<svg xmlns="http://www.w3.org/2000/svg"></svg>""";

        var pts = waypoints.Select(OrthographicProjector.Project).ToList();
        var projection = SvgProjection.Create(pts, width, height, margin);
        var sb = new StringBuilder();
        sb.Append(CultureInfo.InvariantCulture, $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" viewBox=\"0 0 {width} {height}\">");
        sb.Append("<rect width=\"100%\" height=\"100%\" fill=\"#0b1020\"/>");
        projection.AppendPolyline(sb, pts);
        projection.AppendCircles(sb, pts);
        sb.Append("</svg>");
        return sb.ToString();
    }

    private readonly struct SvgProjection
    {
        private readonly double _minU;
        private readonly double _spanU;
        private readonly double _minV;
        private readonly double _spanV;
        private readonly double _margin;
        private readonly double _innerW;
        private readonly double _innerH;

        private SvgProjection(double minU, double spanU, double minV, double spanV, double margin, double innerW, double innerH)
        {
            _minU = minU;
            _spanU = spanU;
            _minV = minV;
            _spanV = spanV;
            _margin = margin;
            _innerW = innerW;
            _innerH = innerH;
        }

        public static SvgProjection Create(IReadOnlyList<(double U, double V)> points, int width, int height, int margin)
        {
            var minU = points.Min(p => p.U);
            var maxU = points.Max(p => p.U);
            var minV = points.Min(p => p.V);
            var maxV = points.Max(p => p.V);
            return new SvgProjection(
                minU,
                Math.Max(maxU - minU, 1e-9),
                minV,
                Math.Max(maxV - minV, 1e-9),
                margin,
                width - 2.0 * margin,
                height - 2.0 * margin);
        }

        public void AppendPolyline(StringBuilder sb, IReadOnlyList<(double U, double V)> points)
        {
            sb.Append("<polyline fill=\"none\" stroke=\"#6ec1ff\" stroke-width=\"2\" points=\"");
            foreach (var point in points)
            {
                var mapped = Map(point);
                sb.Append(CultureInfo.InvariantCulture, $"{mapped.X:0.##},{mapped.Y:0.##} ");
            }

            sb.Append("\"/>");
        }

        public void AppendCircles(StringBuilder sb, IReadOnlyList<(double U, double V)> points)
        {
            foreach (var point in points)
            {
                var mapped = Map(point);
                sb.Append(CultureInfo.InvariantCulture, $"<circle cx=\"{mapped.X:0.##}\" cy=\"{mapped.Y:0.##}\" r=\"4\" fill=\"#ffd166\"/>");
            }
        }

        private (double X, double Y) Map((double U, double V) point)
        {
            var x = _margin + (point.U - _minU) / _spanU * _innerW;
            var y = _margin + (1.0 - (point.V - _minV) / _spanV) * _innerH;
            return (x, y);
        }
    }
}
