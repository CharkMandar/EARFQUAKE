using EARFQUAKE.Models;
using MathNet.Numerics.IntegralTransforms;
using System.Globalization;
using System.Numerics;

namespace EARFQUAKE.Analysis
{
    /// <summary>Отношение спектров в одной третьоктавной полосе.</summary>
    public record BandRatio(
        double Center, double RatioDb, double SiteDb, double RefDb, bool Valid, int Bins);

    /// <summary>Отношение «площадочная станция / опорная» по полосам для одной компоненты (E, N или GM).</summary>
    public class PairRatio
    {
        public string Reference { get; set; } = "";
        public string Component { get; set; } = "";
        public List<BandRatio> Bands { get; set; } = new();
    }

    /// <summary>
    /// Отношение амплитудных спектров Фурье двух записей одного события:
    /// общее окно по времени (объединение окон сигнала), тейпер Тьюки 10%,
    /// среднеквадратичная амплитуда по третьоктавным полосам; полоса считается
    /// пригодной, только если у обеих записей SNR выше порога.
    /// </summary>
    public class SpectralRatioAnalyzer
    {
        public int MinBins { get; set; } = 3;

        public List<BandRatio>? Compute(
            SacFile site, SnrResult siteSnr, SacFile reference, SnrResult refSnr)
        {
            if (!siteSnr.IsValid || !refSnr.IsValid)
                return null;

            double fs = site.SamplingRate;

            if (Math.Abs(reference.SamplingRate - fs) > 1e-9)
                return null;

            // Смещение начала опорной записи относительно площадочной, секунды
            double shift = (ParseTime(reference.StartTime) - ParseTime(site.StartTime)).TotalSeconds;

            double start = Math.Min(siteSnr.SignalStartSeconds, refSnr.SignalStartSeconds + shift);
            double stop = Math.Max(siteSnr.SignalEndSeconds, refSnr.SignalEndSeconds + shift);

            int siteStart = (int)Math.Round(start * fs);
            int refStart = (int)Math.Round((start - shift) * fs);
            int n = (int)Math.Round((stop - start) * fs);

            if (siteStart < 0 || refStart < 0 || n < 16 ||
                siteStart + n > site.DataSample.Length ||
                refStart + n > reference.DataSample.Length)
            {
                return null;
            }

            double[] sitePower = PowerSpectrum(site.DataSample, siteStart, n, fs);
            double[] refPower = PowerSpectrum(reference.DataSample, refStart, n, fs);

            var result = new List<BandRatio>();
            int count = Math.Min(siteSnr.Bands.Count, refSnr.Bands.Count);

            for (int k = 0; k < count; k++)
            {
                double lo = siteSnr.Bands[k].Lo;
                double hi = siteSnr.Bands[k].Hi;
                double center = Math.Sqrt(lo * hi);

                double sumSite = 0, sumRef = 0;
                int bins = 0;

                for (int i = 0; i < sitePower.Length; i++)
                {
                    double f = i * fs / n;

                    if (f >= lo && f < hi)
                    {
                        sumSite += sitePower[i];
                        sumRef += refPower[i];
                        bins++;
                    }
                }

                if (bins < MinBins)
                {
                    result.Add(new BandRatio(center, double.NaN, double.NaN, double.NaN, false, bins));
                    continue;
                }

                double aSite = Math.Sqrt(sumSite / bins);
                double aRef = Math.Sqrt(sumRef / bins);

                bool ok = aSite > 0 && aRef > 0;

                result.Add(new BandRatio(
                    center,
                    ok ? 20.0 * Math.Log10(aSite / aRef) : double.NaN,
                    aSite > 0 ? 20.0 * Math.Log10(aSite) : double.NaN,
                    aRef > 0 ? 20.0 * Math.Log10(aRef) : double.NaN,
                    ok && siteSnr.Bands[k].Pass && refSnr.Bands[k].Pass,
                    bins));
            }

            return result;
        }

        /// <summary>
        /// Среднее геометрическое двух горизонталей. Для отношения это среднее дБ
        /// компонент E и N; не зависит от ориентации датчиков.
        /// </summary>
        public PairRatio CombineGeometricMean(PairRatio e, PairRatio n)
        {
            var bands = new List<BandRatio>();
            int count = Math.Min(e.Bands.Count, n.Bands.Count);

            for (int k = 0; k < count; k++)
            {
                var a = e.Bands[k];
                var b = n.Bands[k];

                bands.Add(new BandRatio(
                    a.Center,
                    (a.RatioDb + b.RatioDb) / 2.0,
                    (a.SiteDb + b.SiteDb) / 2.0,
                    (a.RefDb + b.RefDb) / 2.0,
                    a.Valid && b.Valid,
                    Math.Min(a.Bins, b.Bins)));
            }

            return new PairRatio { Reference = e.Reference, Component = "GM", Bands = bands };
        }

        /// <summary>
        /// Полная горизонтальная амплитуда sqrt(A_E² + A_N²) для площадки и опорной станции
        /// по отдельности, затем их отношение. Не зависит от поворота горизонтальных датчиков
        /// (в отличие от среднего геометрического отношений E и N).
        /// Уровни SiteDb/RefDb это 20·lg(A), поэтому квадрат амплитуды равен 10^(дБ/10).
        /// </summary>
        public PairRatio CombineTotalHorizontal(PairRatio e, PairRatio n)
        {
            var bands = new List<BandRatio>();
            int count = Math.Min(e.Bands.Count, n.Bands.Count);

            for (int k = 0; k < count; k++)
            {
                var a = e.Bands[k];
                var b = n.Bands[k];

                double site = SumPowerDb(a.SiteDb, b.SiteDb);
                double refDb = SumPowerDb(a.RefDb, b.RefDb);

                double ratio = double.IsFinite(site) && double.IsFinite(refDb)
                    ? site - refDb
                    : double.NaN;

                bands.Add(new BandRatio(
                    a.Center,
                    ratio,
                    site,
                    refDb,
                    a.Valid && b.Valid && double.IsFinite(ratio),
                    Math.Min(a.Bins, b.Bins)));
            }

            return new PairRatio { Reference = e.Reference, Component = "TH", Bands = bands };
        }

        // 10·lg( 10^(a/10) + 10^(b/10) ): сумма квадратов амплитуд, заданных в дБ (20·lg A)
        private static double SumPowerDb(double a, double b)
        {
            if (!double.IsFinite(a) || !double.IsFinite(b))
                return double.NaN;

            return 10.0 * Math.Log10(Math.Pow(10.0, a / 10.0) + Math.Pow(10.0, b / 10.0));
        }

        // ====================================================================

        // |X(f)|^2, где X = FFT(сигнал * тейпер) / fs; частоты k * fs / n, k = 0..n/2
        private static double[] PowerSpectrum(float[] x, int start, int n, double fs)
        {
            double mean = 0;
            for (int i = 0; i < n; i++)
                mean += x[start + i];
            mean /= n;

            double[] taper = Tukey(n, 0.1);
            var buffer = new Complex[n];

            for (int i = 0; i < n; i++)
                buffer[i] = new Complex((x[start + i] - mean) * taper[i], 0.0);

            Fourier.Forward(buffer, FourierOptions.Matlab);

            var power = new double[n / 2 + 1];
            for (int k = 0; k < power.Length; k++)
            {
                double re = buffer[k].Real / fs;
                double im = buffer[k].Imaginary / fs;
                power[k] = re * re + im * im;
            }

            return power;
        }

        // Окно Тьюки как в scipy.signal.windows.tukey
        private static double[] Tukey(int n, double alpha)
        {
            var w = new double[n];

            if (n == 1)
            {
                w[0] = 1.0;
                return w;
            }

            double width = alpha * (n - 1) / 2.0;
            double upper = (n - 1) * (1.0 - alpha / 2.0);

            for (int i = 0; i < n; i++)
            {
                if (i < width)
                    w[i] = 0.5 * (1.0 + Math.Cos(Math.PI * (2.0 * i / (alpha * (n - 1)) - 1.0)));
                else if (i <= upper)
                    w[i] = 1.0;
                else
                    w[i] = 0.5 * (1.0 + Math.Cos(Math.PI * (2.0 * i / (alpha * (n - 1)) - 2.0 / alpha + 1.0)));
            }

            return w;
        }

        private static DateTime ParseTime(string text) =>
            DateTime.Parse(
                text,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
    }
}