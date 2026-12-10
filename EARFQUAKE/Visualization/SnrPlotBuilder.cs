using EARFQUAKE.Analysis;
using ScottPlot;

namespace EARFQUAKE.Visualization
{
    /// <summary>
    /// График «спектр сигнала и спектр шума» для одной записи.
    /// Возвращает Plot, показывает его форма.
    /// </summary>
    public static class SnrPlotBuilder
    {
        public static Plot Build(SnrResult r)
        {
            var plt = new Plot();

            plt.XLabel("Frequency (Hz)");
            plt.YLabel("PSD, dB re 1 (m/s)^2/Hz");

            if (!r.IsValid || r.Frequencies.Length < 2)
            {
                plt.Title($"{r.Id}: {r.Status}");
                return plt;
            }

            plt.Title(r.Id);

            // Нулевую частоту и нулевые значения пропускаем (логарифм)
            int[] idx = Enumerable.Range(1, r.Frequencies.Length - 1)
                .Where(i => r.SignalPsd[i] > 0 && r.NoisePsd[i] > 0)
                .ToArray();

            double[] x = idx.Select(i => Math.Log10(r.Frequencies[i])).ToArray();
            double[] signal = idx.Select(i => 10.0 * Math.Log10(r.SignalPsd[i])).ToArray();
            double[] noise = idx.Select(i => 10.0 * Math.Log10(r.NoisePsd[i])).ToArray();

            var signalLine = plt.Add.Scatter(x, signal);
            signalLine.MarkerSize = 0;
            signalLine.LegendText = "Signal (5-95% energy window, mean)";

            var noiseLine = plt.Add.Scatter(x, noise);
            noiseLine.MarkerSize = 0;
            noiseLine.LegendText = "Noise (before P, median)";

            // Границы рабочей полосы 0.5 и 10 Гц
            double yMin = Math.Min(signal.Min(), noise.Min());
            double yMax = Math.Max(signal.Max(), noise.Max());

            AddBandEdge(plt, 0.5, yMin, yMax, "Working band 0.5-10 Hz", Colors.Gray);
            AddBandEdge(plt, 10.0, yMin, yMax, null, Colors.Gray);

            // Пригодная полоса записи (SNR выше порога), если она есть
            if (r.HasBand)
            {
                AddBandEdge(plt, r.BandFromHz, yMin, yMax, "Usable band (SNR >= 10 dB)", Colors.Green);
                AddBandEdge(plt, r.BandToHz, yMin, yMax, null, Colors.Green);
            }

            // Подписи оси X: частоты в герцах на логарифмической шкале
            double[] candidates = { 0.1, 0.2, 0.5, 1, 2, 5, 10, 20, 50 };
            double lo = x.Min();
            double hi = x.Max();

            double[] tickValues = candidates
                .Where(f => Math.Log10(f) >= lo - 1e-9 && Math.Log10(f) <= hi + 1e-9)
                .ToArray();

            plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(
                tickValues.Select(Math.Log10).ToArray(),
                tickValues.Select(f => f.ToString("0.##")).ToArray());

            plt.ShowLegend();
            plt.Axes.AutoScale();

            return plt;
        }

        private static void AddBandEdge(
            Plot plt, double frequency, double yMin, double yMax, string? legend, ScottPlot.Color color)
        {
            double lx = Math.Log10(frequency);

            var edge = plt.Add.Scatter(new[] { lx, lx }, new[] { yMin, yMax });
            edge.MarkerSize = 0;
            edge.Color = color;

            if (legend != null)
                edge.LegendText = legend;
        }
    }
}