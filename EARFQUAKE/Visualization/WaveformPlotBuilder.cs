using EARFQUAKE.Analysis;
using ScottPlot;

namespace EARFQUAKE.Visualization
{
    /// <summary>
    /// Осциллограмма записи с отметками вступлений P и S и окон шума и сигнала.
    /// Нужна, чтобы случаи вроде «в записи нет землетрясения» были видны сразу.
    /// </summary>
    public static class WaveformPlotBuilder
    {
        public static Plot Build(SnrResult r)
        {
            var plt = new Plot();

            plt.XLabel("Time from record start (s)");
            plt.YLabel("Velocity (m/s)");

            var rec = r.Record;

            if (rec.DataSample == null || rec.DataSample.Length < 2 ||
                double.IsNaN(rec.SamplingRate) || rec.SamplingRate <= 0)
            {
                plt.Title($"{r.Id}: no data");
                return plt;
            }

            plt.Title(r.Id);

            double[] y = new double[rec.DataSample.Length];
            for (int i = 0; i < y.Length; i++)
                y[i] = rec.DataSample[i];

            // Signal: быстрый график для длинных рядов (шаг по времени = 1/частота)
            plt.Add.Signal(y, 1.0 / rec.SamplingRate);

            double yMin = y.Min();
            double yMax = y.Max();

            if (yMin == yMax)
            {
                yMin -= 1e-12;
                yMax += 1e-12;
            }

            if (!double.IsNaN(rec.PArrivalSeconds))
                AddLine(plt, rec.PArrivalSeconds, yMin, yMax, Colors.Red, "P arrival");

            if (!double.IsNaN(rec.SArrivalSeconds))
                AddLine(plt, rec.SArrivalSeconds, yMin, yMax, Colors.Orange, "S arrival");

            if (r.NoiseEndSeconds > r.NoiseStartSeconds)
            {
                AddLine(plt, r.NoiseStartSeconds, yMin, yMax, Colors.Green, "Noise window");
                AddLine(plt, r.NoiseEndSeconds, yMin, yMax, Colors.Green, null);
            }

            if (r.SignalEndSeconds > r.SignalStartSeconds)
            {
                AddLine(plt, r.SignalStartSeconds, yMin, yMax, Colors.Blue, "Signal window");
                AddLine(plt, r.SignalEndSeconds, yMin, yMax, Colors.Blue, null);
            }

            plt.ShowLegend();
            plt.Axes.AutoScale();

            return plt;
        }

        private static void AddLine(
            Plot plt, double x, double yMin, double yMax, ScottPlot.Color color, string? legend)
        {
            var line = plt.Add.Scatter(new[] { x, x }, new[] { yMin, yMax });
            line.MarkerSize = 0;
            line.Color = color;

            if (legend != null)
                line.LegendText = legend;
        }
    }
}