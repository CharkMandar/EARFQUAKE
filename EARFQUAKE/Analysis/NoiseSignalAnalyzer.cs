using EARFQUAKE.Models;
using EARFQUAKE.Processing;
using MathNet.Numerics.IntegralTransforms;
using System.Numerics;

namespace EARFQUAKE.Analysis
{
    /// <summary>Третьоктавная полоса и признак «SNR выше порога».</summary>
    public record BandFlag(double Lo, double Hi, bool Pass);

    /// <summary>
    /// Результат сравнения шума и сигнала для одной записи.
    /// </summary>
    public class SnrResult
    {
        public SacFile Record { get; set; } = new SacFile();

        public bool IsValid { get; set; }

        /// <summary>Причина, если запись не удалось оценить, иначе OK.</summary>
        public string Status { get; set; } = "";

        // Окна в секундах от начала записи
        public double NoiseStartSeconds { get; set; }
        public double NoiseEndSeconds { get; set; }
        public double SignalStartSeconds { get; set; }
        public double SignalEndSeconds { get; set; }

        public double[] Frequencies { get; set; } = Array.Empty<double>();

        /// <summary>Спектральная плотность мощности сигнала (среднее по сегментам), (м/с)^2/Гц.</summary>
        public double[] SignalPsd { get; set; } = Array.Empty<double>();

        /// <summary>Спектральная плотность мощности шума (медиана по сегментам), (м/с)^2/Гц.</summary>
        public double[] NoisePsd { get; set; } = Array.Empty<double>();

        /// <summary>Отношение сигнал/шум в полосе 0.5–2 Гц, дБ.</summary>
        public double SnrLowDb { get; set; } = double.NaN;

        /// <summary>Отношение сигнал/шум в полосе 2–10 Гц, дБ.</summary>
        public double SnrHighDb { get; set; } = double.NaN;

        /// <summary>Доля частот в полосе 0.5–10 Гц, где сигнал превышает шум на порог.</summary>
        public double UsableFraction { get; set; } = double.NaN;

        /// <summary>
        /// Самый длинный непрерывный участок рабочей полосы (по третьоктавным полосам),
        /// где SNR не ниже порога. NaN, если такого участка нет.
        /// </summary>
        public double BandFromHz { get; set; } = double.NaN;
        public double BandToHz { get; set; } = double.NaN;

        /// <summary>Флаги пригодности по третьоктавным полосам (от 0.5 Гц вверх).</summary>
        public List<BandFlag> Bands { get; set; } = new();

        public bool HasBand => !double.IsNaN(BandFromHz) && !double.IsNaN(BandToHz);

        public string BandText => HasBand ? $"{BandFromHz:0.##}–{BandToHz:0.##}" : "нет";

        public string Id =>
            $"{Record.Network}.{Record.Station}.{Record.Location}.{Record.Channel}";
    }

    /// <summary>
    /// Сравнивает спектр шума (участок до вступления P) со спектром сигнала.
    ///
    /// Шум: метод Уэлча с медианой по сегментам (с поправкой на смещение медианы),
    /// поэтому короткие помехи не раздувают оценку.
    /// Сигнал: метод Уэлча со средним по сегментам в окне от 5% до 95% накопленной
    /// энергии записи после вступления P (энергия считается в рабочей полосе).
    /// Оба спектра имеют одинаковую частотную сетку и единицы (плотность мощности),
    /// поэтому окна разной длины сравнимы.
    /// </summary>
    public class NoiseSignalAnalyzer
    {
        // Длина сегмента Уэлча, секунды (потолок; для коротких окон сегмент уменьшается)
        public double SegmentSeconds { get; set; } = 20.0;
        public double MinSegmentSeconds { get; set; } = 2.0;

        // Отступ от краёв записи (тейпер и краевые эффекты снятия отклика), секунды
        public double EdgeGuardSeconds { get; set; } = 40.0;

        // Запас перед вступлением P, чтобы шум не включал само вступление, секунды
        public double NoiseMarginSeconds { get; set; } = 10.0;

        // Минимальная длина участка шума и окна сигнала, секунды
        public double MinNoiseSeconds { get; set; } = 60.0;
        public double MinSignalSeconds { get; set; } = 8.0;

        // Границы поиска окна сигнала: до S + max(MinTailSeconds, 2 (S-P)),
        // а если S неизвестно, P + FallbackSpanSeconds
        public double MinTailSeconds { get; set; } = 120.0;
        public double FallbackSpanSeconds { get; set; } = 600.0;

        // Доли накопленной энергии, задающие окно сигнала
        public double EnergyStartFraction { get; set; } = 0.05;
        public double EnergyEndFraction { get; set; } = 0.95;

        // Порог «частота пригодна»: сигнал выше шума по мощности на столько дБ
        public double ThresholdDb { get; set; } = 10.0;

        // Запись считается «без сигнала», если даже 90-й процентиль SNR
        // в полосе 0.1–10 Гц ниже этого значения, дБ
        public double NoSignalPercentileDb { get; set; } = 6.0;

        // Рабочие полосы, Гц
        public double LowBandFrom { get; set; } = 0.5;
        public double LowBandTo { get; set; } = 2.0;
        public double HighBandTo { get; set; } = 10.0;

        public List<SnrResult> AnalyzeAll(
            IEnumerable<SacFile> records,
            CancellationToken ct = default)
        {
            var list = new List<SnrResult>();

            foreach (var record in records)
            {
                ct.ThrowIfCancellationRequested();

                try
                {
                    list.Add(Analyze(record));
                }
                catch (Exception ex)
                {
                    list.Add(new SnrResult
                    {
                        Record = record,
                        Status = "ошибка: " + ex.Message
                    });
                }
            }

            return list;
        }

        public SnrResult Analyze(SacFile record)
        {
            var result = new SnrResult { Record = record };

            float[] x = record.DataSample;
            double fs = record.SamplingRate;

            if (x == null || x.Length < 2 || double.IsNaN(fs) || fs <= 0)
            {
                result.Status = "нет данных";
                return result;
            }

            double p = record.PArrivalSeconds;

            if (double.IsNaN(p))
            {
                result.Status = "нет времени вступления P";
                return result;
            }

            double length = x.Length / fs;

            if (p <= 0 || p >= length)
            {
                result.Status = "вступление P вне записи";
                return result;
            }

            // ------------------------------------------------------------
            // Окно шума: от начала записи (с отступом) до P минус запас
            // ------------------------------------------------------------

            result.NoiseStartSeconds = EdgeGuardSeconds;
            result.NoiseEndSeconds = p - NoiseMarginSeconds;

            double noiseLength = result.NoiseEndSeconds - result.NoiseStartSeconds;

            if (noiseLength < MinNoiseSeconds)
            {
                result.Status = $"мало шума до P ({Math.Max(noiseLength, 0):F0} с)";
                return result;
            }

            // ------------------------------------------------------------
            // Окно сигнала по накопленной энергии
            // ------------------------------------------------------------

            var (signalStart, signalEnd) = FindEnergyWindow(
                x, fs, p, record.SArrivalSeconds, length);

            result.SignalStartSeconds = signalStart;
            result.SignalEndSeconds = signalEnd;

            if (signalEnd - signalStart < MinSignalSeconds)
            {
                result.Status = "слишком короткое окно сигнала";
                return result;
            }

            // ------------------------------------------------------------
            // Спектры: одинаковый сегмент для шума и сигнала
            // ------------------------------------------------------------

            int noiseStartIndex = (int)Math.Round(result.NoiseStartSeconds * fs);
            int noiseCount = (int)Math.Round(noiseLength * fs);

            int signalStartIndex = (int)Math.Round(signalStart * fs);
            int signalCount = (int)Math.Round((signalEnd - signalStart) * fs);

            int target = NextPowerOfTwo((int)Math.Round(fs * SegmentSeconds));
            int byWindow = PreviousPowerOfTwo(Math.Min(noiseCount, signalCount) / 2);
            int nperseg = Math.Min(target, byWindow);

            if (nperseg < fs * MinSegmentSeconds)
            {
                result.Status = "слишком короткое окно сигнала";
                return result;
            }

            double[][] noiseSegments = PeriodogramSegments(x, noiseStartIndex, noiseCount, fs, nperseg);
            double[][] signalSegments = PeriodogramSegments(x, signalStartIndex, signalCount, fs, nperseg);

            double[] noisePsd = MedianPsd(noiseSegments);
            double[] signalPsd = MeanPsd(signalSegments);

            double[] freq = new double[nperseg / 2 + 1];
            for (int k = 0; k < freq.Length; k++)
                freq[k] = k * fs / nperseg;

            result.Frequencies = freq;
            result.NoisePsd = noisePsd;
            result.SignalPsd = signalPsd;

            // ------------------------------------------------------------
            // Запись без сигнала (как PG.NPD у Эль-Майор-Кукапа): SNR около 0 дБ везде
            // ------------------------------------------------------------

            var wideSnr = new List<double>();

            for (int k = 1; k < freq.Length; k++)
            {
                if (freq[k] < 0.1 || freq[k] > Math.Min(HighBandTo, fs / 2.0))
                    continue;

                if (noisePsd[k] > 0 && signalPsd[k] > 0)
                    wideSnr.Add(10.0 * Math.Log10(signalPsd[k] / noisePsd[k]));
            }

            if (wideSnr.Count == 0)
            {
                result.Status = "нулевой шум или нет частот в рабочей полосе";
                return result;
            }

            wideSnr.Sort();
            double p90 = wideSnr[(int)(0.9 * (wideSnr.Count - 1))];

            if (p90 < NoSignalPercentileDb)
            {
                result.Status = "нет сигнала (SNR около 0 дБ)";
                return result;
            }

            // ------------------------------------------------------------
            // SNR по полосам и доля пригодных частот
            // ------------------------------------------------------------

            double nyquist = fs / 2.0;
            double highTo = Math.Min(HighBandTo, nyquist);

            double sigLow = 0, noiLow = 0, sigHigh = 0, noiHigh = 0;
            int bins = 0, good = 0;

            for (int k = 1; k < freq.Length; k++)
            {
                double f = freq[k];

                if (f < LowBandFrom || f > highTo)
                    continue;

                bins++;

                if (noisePsd[k] > 0 &&
                    10.0 * Math.Log10(signalPsd[k] / noisePsd[k]) >= ThresholdDb)
                {
                    good++;
                }

                if (f <= LowBandTo)
                {
                    sigLow += signalPsd[k];
                    noiLow += noisePsd[k];
                }
                else
                {
                    sigHigh += signalPsd[k];
                    noiHigh += noisePsd[k];
                }
            }

            if (bins == 0 || noiLow <= 0)
            {
                result.Status = "нулевой шум или нет частот в рабочей полосе";
                return result;
            }

            result.SnrLowDb = 10.0 * Math.Log10(sigLow / noiLow);

            if (noiHigh > 0)
                result.SnrHighDb = 10.0 * Math.Log10(sigHigh / noiHigh);

            result.UsableFraction = (double)good / bins;

            FindUsableBand(result, freq, signalPsd, noisePsd, highTo);

            result.IsValid = true;
            result.Status = "OK";

            return result;
        }

        // ====================================================================
        // Окно сигнала: от 5% до 95% накопленной энергии после P
        // (энергия считается в рабочей полосе, чтобы низкочастотный шум
        // не определял границы окна)
        // ====================================================================

        private (double Start, double End) FindEnergyWindow(
            float[] x, double fs, double p, double s, double length)
        {
            double spanStart = Math.Max(p - 2.0, EdgeGuardSeconds);

            double spanEnd = (!double.IsNaN(s) && s > p)
                ? s + Math.Max(MinTailSeconds, 2.0 * (s - p))
                : p + FallbackSpanSeconds;

            spanEnd = Math.Min(spanEnd, length - EdgeGuardSeconds);

            int i0 = (int)Math.Round(spanStart * fs);
            int i1 = (int)Math.Round(spanEnd * fs);

            if (i1 - i0 < 16)
                return (p, p);

            double[] span = new double[i1 - i0];
            for (int i = 0; i < span.Length; i++)
                span[i] = x[i0 + i];

            double[] filtered;

            try
            {
                double high = Math.Min(HighBandTo, 0.9 * fs / 2.0);
                filtered = ButterworthFilter.Bandpass(span, fs, LowBandFrom, high, 4);
            }
            catch
            {
                filtered = span;
            }

            double total = 0.0;
            foreach (double v in filtered)
                total += v * v;

            if (total <= 0.0)
                return (p, p);

            double start = spanStart;
            double end = spanEnd;
            bool startFound = false;
            double cumulative = 0.0;

            for (int i = 0; i < filtered.Length; i++)
            {
                cumulative += filtered[i] * filtered[i];
                double fraction = cumulative / total;

                if (!startFound && fraction >= EnergyStartFraction)
                {
                    start = spanStart + i / fs;
                    startFound = true;
                }

                if (fraction >= EnergyEndFraction)
                {
                    end = spanStart + i / fs;
                    break;
                }
            }

            return (start, end);
        }

        // ====================================================================
        // Самый длинный непрерывный участок третьоктавных полос с SNR >= порога
        // ====================================================================

        private void FindUsableBand(
            SnrResult result, double[] freq, double[] signalPsd, double[] noisePsd, double highTo)
        {
            double sixth = Math.Pow(2.0, 1.0 / 6.0);

            var bands = new List<(double Lo, double Hi, bool Pass)>();

            for (int b = 0; ; b++)
            {
                double center = LowBandFrom * Math.Pow(2.0, b / 3.0);

                if (center > highTo)
                    break;

                double lo = center / sixth;
                double hi = Math.Min(center * sixth, highTo);

                double sig = 0, noi = 0;
                int count = 0;

                for (int k = 1; k < freq.Length; k++)
                {
                    if (freq[k] >= lo && freq[k] < hi)
                    {
                        sig += signalPsd[k];
                        noi += noisePsd[k];
                        count++;
                    }
                }

                // Грубая сетка: в полосу не попал ни один отсчёт, берём ближайший к центру
                if (count == 0)
                {
                    int nearest = 1;
                    for (int k = 2; k < freq.Length; k++)
                    {
                        if (Math.Abs(freq[k] - center) < Math.Abs(freq[nearest] - center))
                            nearest = k;
                    }

                    sig = signalPsd[nearest];
                    noi = noisePsd[nearest];
                }

                bool pass = noi > 0 && sig > 0 &&
                            10.0 * Math.Log10(sig / noi) >= ThresholdDb;

                bands.Add((lo, hi, pass));
            }

            result.Bands = bands.Select(b => new BandFlag(b.Lo, b.Hi, b.Pass)).ToList();

            int bestStart = -1, bestLength = 0;
            int runStart = -1, runLength = 0;

            for (int i = 0; i < bands.Count; i++)
            {
                if (bands[i].Pass)
                {
                    if (runLength == 0)
                        runStart = i;

                    runLength++;

                    if (runLength > bestLength)
                    {
                        bestLength = runLength;
                        bestStart = runStart;
                    }
                }
                else
                {
                    runLength = 0;
                }
            }

            if (bestLength > 0)
            {
                result.BandFromHz = Math.Max(bands[bestStart].Lo, LowBandFrom);
                result.BandToHz = bands[bestStart + bestLength - 1].Hi;
            }
        }

        // ====================================================================
        // Периодограммы сегментов (окно Ханна, перекрытие 50%, вычитание среднего,
        // односторонняя плотность мощности в (единица)^2/Гц)
        // ====================================================================

        private static double[][] PeriodogramSegments(
            float[] x, int start, int count, double fs, int nperseg)
        {
            int step = nperseg / 2;
            int segments = (count - nperseg) / step + 1;

            var window = new double[nperseg];
            double windowPower = 0.0;

            for (int i = 0; i < nperseg; i++)
            {
                window[i] = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / nperseg);
                windowPower += window[i] * window[i];
            }

            int half = nperseg / 2 + 1;
            double scale = 1.0 / (fs * windowPower);
            var buffer = new Complex[nperseg];
            var result = new double[segments][];

            for (int s = 0; s < segments; s++)
            {
                int offset = start + s * step;

                double mean = 0.0;
                for (int i = 0; i < nperseg; i++)
                    mean += x[offset + i];
                mean /= nperseg;

                for (int i = 0; i < nperseg; i++)
                    buffer[i] = new Complex((x[offset + i] - mean) * window[i], 0.0);

                Fourier.Forward(buffer, FourierOptions.Matlab);

                var psd = new double[half];

                for (int k = 0; k < half; k++)
                {
                    double power = buffer[k].Real * buffer[k].Real
                                 + buffer[k].Imaginary * buffer[k].Imaginary;

                    psd[k] = power * scale;

                    // Односторонний спектр: удваиваем все, кроме нулевой частоты и Найквиста
                    if (k != 0 && k != nperseg / 2)
                        psd[k] *= 2.0;
                }

                result[s] = psd;
            }

            return result;
        }

        private static double[] MeanPsd(double[][] segments)
        {
            int half = segments[0].Length;
            var mean = new double[half];

            foreach (var seg in segments)
                for (int k = 0; k < half; k++)
                    mean[k] += seg[k];

            for (int k = 0; k < half; k++)
                mean[k] /= segments.Length;

            return mean;
        }

        /// <summary>
        /// Медиана по сегментам с поправкой на смещение медианы хи-квадрат
        /// (как average="median" в scipy.signal.welch): тогда для стационарного
        /// шума медиана и среднее дают одну и ту же оценку, а короткие помехи
        /// на неё не влияют.
        /// </summary>
        private static double[] MedianPsd(double[][] segments)
        {
            int n = segments.Length;
            int half = segments[0].Length;
            var median = new double[half];
            var column = new double[n];

            double bias = 1.0;
            for (int i = 1; i <= (n - 1) / 2; i++)
                bias += 1.0 / (2 * i + 1) - 1.0 / (2 * i);

            for (int k = 0; k < half; k++)
            {
                for (int s = 0; s < n; s++)
                    column[s] = segments[s][k];

                Array.Sort(column);

                double m = (n % 2 == 1)
                    ? column[n / 2]
                    : 0.5 * (column[n / 2 - 1] + column[n / 2]);

                median[k] = m / bias;
            }

            return median;
        }

        private static int NextPowerOfTwo(int n)
        {
            int p = 1;
            while (p < n)
                p <<= 1;
            return Math.Max(p, 16);
        }

        private static int PreviousPowerOfTwo(int n)
        {
            if (n < 16)
                return 0;

            int p = 1;
            while (p * 2 <= n)
                p <<= 1;
            return p;
        }
    }
}