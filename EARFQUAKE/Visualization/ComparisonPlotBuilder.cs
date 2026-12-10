using EARFQUAKE.Analysis;
using ScottPlot;

namespace EARFQUAKE.Visualization
{
    /// <summary>
    /// График «отношение площадка/опорные от частоты»: по линии на событие, цвет по сектору азимута.
    /// </summary>
    public static class ComparisonPlotBuilder
    {
        private static readonly ScottPlot.Color[] Palette =
        {
            Colors.Blue, Colors.Red, Colors.Green, Colors.Orange, Colors.Purple, Colors.Teal
        };

        public static Plot Build(List<EventComparison> events, List<SectorDef> sectors)
        {
            var plt = new Plot();

            plt.Title("DCD / reference stations");
            plt.XLabel("Frequency (Hz)");
            plt.YLabel("Spectral ratio (dB)");

            var legendDone = new HashSet<string>();
            var allCenters = new SortedSet<double>();

            foreach (var ev in events.OrderBy(e => e.AzimuthDeg))
            {
                // Медиана по опорным станциям в каждой полосе
                var points = ev.Pairs
                    .SelectMany(p => p.Bands)
                    .Where(b => b.Valid && double.IsFinite(b.RatioDb))
                    .GroupBy(b => Math.Round(b.Center, 6))
                    .OrderBy(g => g.Key)
                    .Select(g => (Center: g.Key, Value: Median(g.Select(b => b.RatioDb).ToList())))
                    .ToList();

                if (points.Count < 2)
                    continue;

                int sectorIndex = sectors.FindIndex(s => !double.IsNaN(ev.AzimuthDeg) && s.Contains(ev.AzimuthDeg));
                ScottPlot.Color color = sectorIndex >= 0 ? Palette[sectorIndex % Palette.Length] : Colors.Gray;
                string sectorName = sectorIndex >= 0 ? sectors[sectorIndex].Name : "other";

                double[] xs = points.Select(p => Math.Log10(p.Center)).ToArray();
                double[] ys = points.Select(p => p.Value).ToArray();

                foreach (double c in points.Select(p => p.Center))
                    allCenters.Add(c);

                var line = plt.Add.Scatter(xs, ys);
                line.Color = color;
                line.MarkerSize = 3;
                line.LineWidth = 1;

                if (legendDone.Add(sectorName))
                    line.LegendText = sectorName;
            }

            if (allCenters.Count > 0)
            {
                double[] candidates = { 0.5, 1, 2, 4, 8 };
                double lo = Math.Log10(allCenters.Min);
                double hi = Math.Log10(allCenters.Max);

                double[] ticks = candidates.Where(f => Math.Log10(f) >= lo - 0.05 && Math.Log10(f) <= hi + 0.05).ToArray();

                plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(
                    ticks.Select(Math.Log10).ToArray(),
                    ticks.Select(f => f.ToString("0.##")).ToArray());
            }

            plt.ShowLegend();
            plt.Axes.AutoScale();

            return plt;
        }

        private static double Median(List<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            int n = sorted.Count;
            return n % 2 == 1 ? sorted[n / 2] : 0.5 * (sorted[n / 2 - 1] + sorted[n / 2]);
        }
    }
}