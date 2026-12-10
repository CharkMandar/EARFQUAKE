using MathNet.Numerics.Distributions;
using System.Globalization;
using System.Text;

namespace EARFQUAKE.Analysis
{
    public class EventComparison
    {
        public string Label { get; set; } = "";
        public double Magnitude { get; set; } = double.NaN;
        public double DepthKm { get; set; } = double.NaN;
        public double AzimuthDeg { get; set; } = double.NaN;
        public double DistanceKm { get; set; } = double.NaN;

        /// <summary>Отношения по опорным станциям (среднее геометрическое горизонталей).</summary>
        public List<PairRatio> Pairs { get; set; } = new();

        /// <summary>Причина, если событие не удалось обработать.</summary>
        public string Note { get; set; } = "";
    }

    public record SectorDef(string Name, double From, double To)
    {
        public bool Contains(double az) =>
            From <= To ? az >= From && az <= To : az >= From || az <= To;
    }

    public record SectorStat(string Sector, string Span, int N, double Mean, double Lo, double Hi, double Sd);

    public record SectorDiff(string A, string B, string Span, double Diff, double Lo, double Hi)
    {
        public bool Significant => Lo > 0 || Hi < 0;
    }

    /// <summary>Проверка устойчивости одной разности секторов (A минус B в полосе Span).</summary>
    public record SectorConclusion(
        string A, string B, string Span, int Na, int Nb,
        double Diff, double WelchLo, double WelchHi,
        double BootLo, double BootHi, double PermP,
        double LooMin, double LooMax, int LooExcl, int LooTotal,
        string Level);

    public class ComparisonResult
    {
        public List<double> Centers { get; } = new();

        /// <summary>Отклонение события от среднего по событиям (дБ): медиана по парам и число пар.</summary>
        public Dictionary<(string Event, double Center), (double Median, int Count)> Deviations { get; } = new();

        /// <summary>Сколько пар станций и полос валидно ровно в N событиях.</summary>
        public SortedDictionary<int, int> Coverage { get; } = new();

        public List<SectorStat> Stats { get; } = new();
        public List<SectorDiff> Diffs { get; } = new();
        public List<string> Correlations { get; } = new();

        /// <summary>Разности секторов с бутстрепом, перестановками, leave-one-out и меткой надёжности.</summary>
        public List<SectorConclusion> Conclusions { get; } = new();

        /// <summary>Сектора, в которых нет ни одного события с данными.</summary>
        public List<string> EmptySectors { get; } = new();
    }

    /// <summary>
    /// Отклонения от среднего по событиям (пара за парой) и сводка по секторам азимута.
    /// Те же формулы, что в compare_events.py; проверка устойчивости как в robustness.py.
    /// </summary>
    public static class ComparisonStatistics
    {
        private const int BootCount = 10000;
        private const int PermCount = 20000;
        private const int Seed = 12345;

        public static List<SectorDef> ParseSectors(string text)
        {
            var list = new List<SectorDef>();

            foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string[] nameAndSpan = part.Split(':');
                string[] bounds = nameAndSpan[1].Split('-');

                list.Add(new SectorDef(
                    nameAndSpan[0].Trim(),
                    double.Parse(bounds[0], CultureInfo.InvariantCulture),
                    double.Parse(bounds[1], CultureInfo.InvariantCulture)));
            }

            return list;
        }

        public static List<(double Lo, double Hi)> ParseSpans(string text)
        {
            var list = new List<(double, double)>();

            foreach (string part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string[] bounds = part.Split('-');

                list.Add((
                    double.Parse(bounds[0], CultureInfo.InvariantCulture),
                    double.Parse(bounds[1], CultureInfo.InvariantCulture)));
            }

            return list;
        }

        // ====================================================================
        // Ядро: отклонения событий от базы и одно число на событие и широкую полосу
        // ====================================================================

        private sealed class Core
        {
            public SortedSet<double> Centers { get; } = new();
            public Dictionary<(string Event, double Center), (double Median, int Count)> Deviations { get; } = new();
            public SortedDictionary<int, int> Coverage { get; } = new();
            public Dictionary<(string Event, int Span), double> EventMeans { get; } = new();
        }

        private static Core ComputeCore(
            List<EventComparison> events,
            List<(double Lo, double Hi)> spans,
            int minEvents)
        {
            var core = new Core();

            // ---- отношения по паре (опорная станция, полоса) и событиям -------------
            var table = new Dictionary<(string Ref, double Center), Dictionary<string, double>>();

            foreach (var ev in events)
            {
                foreach (var pair in ev.Pairs)
                {
                    foreach (var band in pair.Bands)
                    {
                        double c = Math.Round(band.Center, 6);
                        core.Centers.Add(c);

                        if (!band.Valid || !double.IsFinite(band.RatioDb))
                            continue;

                        var key = (pair.Reference, c);

                        if (!table.TryGetValue(key, out var byEvent))
                            table[key] = byEvent = new Dictionary<string, double>();

                        byEvent[ev.Label] = band.RatioDb;
                    }
                }
            }

            // ---- отклонение от среднего по событиям для той же пары и полосы -----------
            var lists = new Dictionary<(string Event, double Center), List<double>>();

            foreach (var kv in table)
            {
                int n = kv.Value.Count;
                core.Coverage[n] = core.Coverage.GetValueOrDefault(n) + 1;

                if (n < minEvents)
                    continue;

                double baseline = kv.Value.Values.Average();

                foreach (var ev in kv.Value)
                {
                    var key = (ev.Key, kv.Key.Center);

                    if (!lists.TryGetValue(key, out var list))
                        lists[key] = list = new List<double>();

                    list.Add(ev.Value - baseline);
                }
            }

            foreach (var kv in lists)
                core.Deviations[kv.Key] = (Median(kv.Value), kv.Value.Count);

            // ---- одно число на событие и широкую полосу ----------------------------------
            foreach (var ev in events)
            {
                for (int s = 0; s < spans.Count; s++)
                {
                    var values = core.Centers
                        .Where(c => c >= spans[s].Lo - 1e-6 && c <= spans[s].Hi + 1e-6)
                        .Where(c => core.Deviations.ContainsKey((ev.Label, c)))
                        .Select(c => core.Deviations[(ev.Label, c)].Median)
                        .ToList();

                    if (values.Count >= 2)
                        core.EventMeans[(ev.Label, s)] = values.Average();
                }
            }

            return core;
        }

        private static double[] GroupValues(
            List<EventComparison> events,
            SectorDef sector,
            Dictionary<(string Event, int Span), double> eventMeans,
            int span)
        {
            return events
                .Where(e => !double.IsNaN(e.AzimuthDeg) && sector.Contains(e.AzimuthDeg))
                .Where(e => eventMeans.ContainsKey((e.Label, span)))
                .Select(e => eventMeans[(e.Label, span)])
                .ToArray();
        }

        // ====================================================================
        // Анализ
        // ====================================================================

        public static ComparisonResult Analyze(
            List<EventComparison> events,
            List<SectorDef> sectors,
            List<(double Lo, double Hi)> spans,
            int minEvents = 3)
        {
            var result = new ComparisonResult();
            var core = ComputeCore(events, spans, minEvents);

            result.Centers.AddRange(core.Centers);
            foreach (var kv in core.Deviations) result.Deviations[kv.Key] = kv.Value;
            foreach (var kv in core.Coverage) result.Coverage[kv.Key] = kv.Value;

            // ---- leave-one-out: пересчёт базы без одного события -------------------------
            var eventsInSectors = events
                .Where(e => !double.IsNaN(e.AzimuthDeg) && sectors.Any(sc => sc.Contains(e.AzimuthDeg)))
                .Where(e => Enumerable.Range(0, spans.Count).Any(s => core.EventMeans.ContainsKey((e.Label, s))))
                .ToList();

            var looMeans = new List<Dictionary<(string Event, int Span), double>>();
            var looEvents = new List<List<EventComparison>>();

            foreach (var removed in eventsInSectors)
            {
                var rest = events.Where(e => !ReferenceEquals(e, removed)).ToList();
                looMeans.Add(ComputeCore(rest, spans, minEvents).EventMeans);
                looEvents.Add(rest);
            }

            // ---- сектора: среднее, интервал, разности, устойчивость -----------------------
            var emptySet = new HashSet<string>();

            for (int s = 0; s < spans.Count; s++)
            {
                string span = $"{spans[s].Lo:g}-{spans[s].Hi:g}";
                var groups = new Dictionary<string, double[]>();

                foreach (var sector in sectors)
                {
                    double[] vals = GroupValues(events, sector, core.EventMeans, s);
                    groups[sector.Name] = vals;

                    if (vals.Length == 0)
                    {
                        emptySet.Add(sector.Name);
                        continue;
                    }

                    double mean = vals.Average();

                    if (vals.Length >= 2)
                    {
                        double sd = StdDev(vals);
                        double half = StudentT.InvCDF(0, 1, vals.Length - 1, 0.95) * sd / Math.Sqrt(vals.Length);
                        result.Stats.Add(new SectorStat(sector.Name, span, vals.Length, mean, mean - half, mean + half, sd));
                    }
                    else
                    {
                        result.Stats.Add(new SectorStat(sector.Name, span, 1, mean, double.NaN, double.NaN, double.NaN));
                    }
                }

                for (int i = 0; i < sectors.Count; i++)
                {
                    for (int j = i + 1; j < sectors.Count; j++)
                    {
                        double[] a = groups[sectors[i].Name];
                        double[] b = groups[sectors[j].Name];

                        if (!Welch(a, b, out double diff, out double lo, out double hi))
                            continue;

                        result.Diffs.Add(new SectorDiff(sectors[i].Name, sectors[j].Name, span, diff, lo, hi));

                        // бутстрап и перестановки (фиксированное зерно: результат повторяем)
                        var rng = new Random(Seed + 100 * s + 10 * i + j);
                        var (bLo, bHi) = Bootstrap(a, b, rng);
                        double permP = Permutation(a, b, rng);

                        // leave-one-out с пересчётом базы
                        double looMin = double.PositiveInfinity, looMax = double.NegativeInfinity;
                        int looExcl = 0, looTotal = 0;

                        for (int k = 0; k < looMeans.Count; k++)
                        {
                            double[] la = GroupValues(looEvents[k], sectors[i], looMeans[k], s);
                            double[] lb = GroupValues(looEvents[k], sectors[j], looMeans[k], s);

                            if (!Welch(la, lb, out double ld, out double llo, out double lhi))
                                continue;

                            looTotal++;
                            looMin = Math.Min(looMin, ld);
                            looMax = Math.Max(looMax, ld);
                            if (llo > 0 || lhi < 0) looExcl++;
                        }

                        if (looTotal == 0)
                        {
                            looMin = looMax = double.NaN;
                        }

                        string level = Classify(a.Length, b.Length, bLo, bHi, permP, looExcl, looTotal);

                        result.Conclusions.Add(new SectorConclusion(
                            sectors[i].Name, sectors[j].Name, span, a.Length, b.Length,
                            diff, lo, hi, bLo, bHi, permP, looMin, looMax, looExcl, looTotal, level));
                    }
                }
            }

            result.EmptySectors.AddRange(emptySet);

            // ---- зависимость от магнитуды и расстояния (ранговая корреляция) ----------------
            for (int s = 0; s < spans.Count; s++)
            {
                var rows = events
                    .Where(e => !double.IsNaN(e.Magnitude) && core.EventMeans.ContainsKey((e.Label, s)))
                    .Select(e => (e.Magnitude, e.DistanceKm, Value: core.EventMeans[(e.Label, s)]))
                    .ToList();

                if (rows.Count < 5)
                    continue;

                var (rm, pm) = Spearman(rows.Select(r => r.Magnitude).ToArray(), rows.Select(r => r.Value).ToArray());
                var (rd, pd) = Spearman(rows.Select(r => r.DistanceKm).ToArray(), rows.Select(r => r.Value).ToArray());

                result.Correlations.Add(
                    $"{spans[s].Lo:g}-{spans[s].Hi:g} Гц: с магнитудой rho={rm:+0.00;-0.00} (p={pm:0.00}), " +
                    $"с расстоянием rho={rd:+0.00;-0.00} (p={pd:0.00}), событий {rows.Count}");
            }

            return result;
        }

        /// <summary>
        /// Метка надёжности. УСТОЙЧИВО: бутстреп-интервал не включает 0, перестановки p &lt; 0.01,
        /// при удалении любого одного события интервал не включает 0, в каждом секторе не меньше 4 событий.
        /// ПРЕДВАРИТЕЛЬНО: бутстреп-интервал не включает 0 и перестановки p &lt; 0.05.
        /// МАЛО ДАННЫХ: в одном из секторов меньше 4 событий. Иначе НЕ ОБНАРУЖЕНО.
        /// </summary>
        private static string Classify(int na, int nb, double bLo, double bHi, double permP, int looExcl, int looTotal)
        {
            bool bootExcl = bLo > 0 || bHi < 0;
            bool allLoo = looTotal > 0 && looExcl == looTotal;

            // в одном из секторов меньше 4 событий: интервалы ненадёжны, вывод не делаем
            if (Math.Min(na, nb) < 4)
                return "МАЛО ДАННЫХ";

            if (bootExcl && permP < 0.01 && allLoo)
                return "УСТОЙЧИВО";

            if (bootExcl && permP < 0.05)
                return "ПРЕДВАРИТЕЛЬНО";

            return "НЕ ОБНАРУЖЕНО";
        }

        // ====================================================================
        // Отчёт
        // ====================================================================

        /// <summary>Текстовый отчёт: таблица отклонений, сводка по секторам, устойчивость и итоговые формулировки.</summary>
        public static string BuildReport(
            List<EventComparison> events, ComparisonResult result, int minEvents)
        {
            var sb = new StringBuilder();
            var inv = CultureInfo.InvariantCulture;

            sb.AppendLine($"ОТКЛОНЕНИЕ ОТ СРЕДНЕГО ПО СОБЫТИЯМ, дБ (медиана по парам, в скобках число пар; пары валидны минимум в {minEvents} событиях)");
            sb.Append("Событие (азимут)".PadRight(28));
            foreach (double c in result.Centers)
                sb.Append(c.ToString("0.00", inv).PadLeft(10));
            sb.AppendLine("  Гц");

            foreach (var ev in events.OrderBy(e => e.AzimuthDeg))
            {
                sb.Append($"{ev.Label} {ev.AzimuthDeg:0}°".PadRight(28));

                foreach (double c in result.Centers)
                {
                    sb.Append(result.Deviations.TryGetValue((ev.Label, c), out var d)
                        ? $"{d.Median.ToString("+0.0;-0.0;0.0", inv)}({d.Count})".PadLeft(10)
                        : "-".PadLeft(10));
                }

                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine("Сколько пар станций и полос валидно в N событиях: " +
                          string.Join(", ", result.Coverage.Select(kv => $"{kv.Key}: {kv.Value}")));

            sb.AppendLine();
            sb.AppendLine("СВОДКА ПО НАПРАВЛЕНИЯМ: среднее отклонение по событиям, дБ (проценты по амплитуде), 90% интервал, n событий");

            string lastSpan = "";
            foreach (var st in result.Stats)
            {
                if (st.Span != lastSpan)
                {
                    sb.AppendLine($"Полоса {st.Span} Гц");
                    lastSpan = st.Span;
                }

                string percent = Pct(st.Mean).ToString("+0;-0;0", inv);
                string interval = double.IsNaN(st.Lo)
                    ? "[ - ]"
                    : $"[{F(st.Lo)}; {F(st.Hi)}]  SD {st.Sd:0.00}";

                sb.AppendLine($"   {st.Sector,-4} n={st.N,-2} {F(st.Mean),6} дБ ({percent}%)  {interval}");
            }

            sb.AppendLine();
            foreach (var d in result.Diffs)
            {
                sb.AppendLine(
                    $"   {d.Span} Гц: {d.A} минус {d.B}: {F(d.Diff)} дБ [{F(d.Lo)}; {F(d.Hi)}]" +
                    (d.Significant ? "  <- интервал не включает 0" : ""));
            }

            if (result.Correlations.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Зависимость отклонения от магнитуды и расстояния (ранговая корреляция):");
                foreach (string line in result.Correlations)
                    sb.AppendLine("   " + line);
            }

            // ---- устойчивость ------------------------------------------------------------
            if (result.Conclusions.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("ПРОВЕРКА УСТОЙЧИВОСТИ РАЗНОСТЕЙ (разность = первый сектор минус второй, интервалы 90%)");

                foreach (var c in result.Conclusions)
                {
                    sb.AppendLine($"   {c.Span} Гц, {c.A} - {c.B} (n={c.Na}/{c.Nb}): {F(c.Diff)} дБ");
                    sb.AppendLine($"      Welch [{F(c.WelchLo)}; {F(c.WelchHi)}], бутстреп [{F(c.BootLo)}; {F(c.BootHi)}], перестановки p={c.PermP.ToString("0.000", inv)}");

                    if (c.LooTotal > 0)
                    {
                        sb.AppendLine($"      без одного события: от {F(c.LooMin)} до {F(c.LooMax)}, ноль вне интервала в {c.LooExcl} из {c.LooTotal} случаев");
                    }

                    sb.AppendLine($"      вывод: {c.Level}");
                }

                // ---- итоговые формулировки -------------------------------------------------
                sb.AppendLine();
                sb.AppendLine("ИТОГ (отношение спектров площадка/опорные станции; проценты по амплитуде; интервал 90% бутстреп по событиям)");

                var found = result.Conclusions
                    .Where(c => c.Level == "УСТОЙЧИВО" || c.Level == "ПРЕДВАРИТЕЛЬНО")
                    .ToList();

                foreach (var c in found)
                    sb.AppendLine("   " + Sentence(c));

                var none = result.Conclusions.Where(c => c.Level == "НЕ ОБНАРУЖЕНО").ToList();
                if (none.Count > 0)
                {
                    sb.AppendLine("   Различий не обнаружено: " +
                        string.Join("; ", none.Select(c => $"{c.Span} Гц {c.A}/{c.B}")) + ".");
                }

                var few = result.Conclusions.Where(c => c.Level == "МАЛО ДАННЫХ").ToList();
                if (few.Count > 0)
                {
                    sb.AppendLine("   Мало данных (в секторе меньше 4 событий), вывод не делается: " +
                        string.Join("; ", few.Select(c => $"{c.Span} Гц {c.A}/{c.B} (n={c.Na}/{c.Nb})")) + ".");
                }

                sb.AppendLine();
                sb.AppendLine("ОГОВОРКИ");
                sb.AppendLine($"   - Выполнено {result.Conclusions.Count} сравнений секторов: часть «значимых» результатов может быть случайной. Надёжным считать только УСТОЙЧИВО.");
                sb.AppendLine("   - Сектора выбраны по просмотру этой же выборки; независимая проверка на новых событиях не выполнена.");
                sb.AppendLine("   - Все события дают слабые движения; перенос на сильные землетрясения не обоснован.");
                sb.AppendLine("   - Базовая линия «без изменений» это среднее по набору событий; значения зависят от состава выборки.");
                sb.AppendLine("   - Малые выборки в секторах (n < 4) дают ненадёжные интервалы.");

                if (result.EmptySectors.Count > 0)
                    sb.AppendLine("   - Нет данных для секторов: " + string.Join(", ", result.EmptySectors) + ".");
            }

            return sb.ToString();
        }

        private static string Sentence(SectorConclusion c)
        {
            var inv = CultureInfo.InvariantCulture;

            int sign = c.Diff >= 0 ? 1 : -1;
            string strong = sign > 0 ? c.A : c.B;
            string weak = sign > 0 ? c.B : c.A;

            double lo = sign > 0 ? c.BootLo : -c.BootHi;
            double hi = sign > 0 ? c.BootHi : -c.BootLo;

            string main = Pct(sign * c.Diff).ToString("+0;-0;0", inv);
            string pLo = Pct(lo).ToString("+0;-0;0", inv);
            string pHi = Pct(hi).ToString("+0;-0;0", inv);

            return $"{c.Span} Гц: с направления {strong} на площадке сильнее, чем с {weak}, на {main}% " +
                   $"[{pLo}%; {pHi}%], n={c.Na}/{c.Nb} — {c.Level}";
        }

        // ====================================================================
        // Статистика
        // ====================================================================

        private static string F(double v) =>
            double.IsNaN(v) ? "-" : v.ToString("+0.00;-0.00;0.00", CultureInfo.InvariantCulture);

        private static double Pct(double db) => (Math.Pow(10, db / 20.0) - 1.0) * 100.0;

        private static bool Welch(double[] a, double[] b, out double diff, out double lo, out double hi)
        {
            diff = lo = hi = double.NaN;

            if (a.Length < 2 || b.Length < 2)
                return false;

            double va = Variance(a) / a.Length;
            double vb = Variance(b) / b.Length;
            double se = Math.Sqrt(va + vb);

            if (se <= 0)
                return false;

            double df = (va + vb) * (va + vb) /
                        (va * va / (a.Length - 1) + vb * vb / (b.Length - 1));

            double half = StudentT.InvCDF(0, 1, df, 0.95) * se;

            diff = a.Average() - b.Average();
            lo = diff - half;
            hi = diff + half;
            return true;
        }

        /// <summary>Бутстреп по событиям внутри секторов (база фиксирована), 90% процентильный интервал.</summary>
        private static (double Lo, double Hi) Bootstrap(double[] a, double[] b, Random rng)
        {
            var d = new double[BootCount];

            for (int k = 0; k < BootCount; k++)
            {
                double sa = 0, sb = 0;
                for (int i = 0; i < a.Length; i++) sa += a[rng.Next(a.Length)];
                for (int i = 0; i < b.Length; i++) sb += b[rng.Next(b.Length)];
                d[k] = sa / a.Length - sb / b.Length;
            }

            Array.Sort(d);
            return (d[(int)Math.Round(0.05 * (BootCount - 1))], d[(int)Math.Round(0.95 * (BootCount - 1))]);
        }

        /// <summary>Двусторонний тест перестановок меток секторов.</summary>
        private static double Permutation(double[] a, double[] b, Random rng)
        {
            var pool = a.Concat(b).ToArray();
            double observed = Math.Abs(a.Average() - b.Average());
            int count = 0;

            for (int k = 0; k < PermCount; k++)
            {
                for (int i = pool.Length - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (pool[i], pool[j]) = (pool[j], pool[i]);
                }

                double ma = 0, mb = 0;
                for (int i = 0; i < a.Length; i++) ma += pool[i];
                for (int i = a.Length; i < pool.Length; i++) mb += pool[i];

                if (Math.Abs(ma / a.Length - mb / b.Length) >= observed - 1e-12)
                    count++;
            }

            return (count + 1.0) / (PermCount + 1.0);
        }

        private static double Median(List<double> values)
        {
            var sorted = values.OrderBy(v => v).ToList();
            int n = sorted.Count;
            return n % 2 == 1 ? sorted[n / 2] : 0.5 * (sorted[n / 2 - 1] + sorted[n / 2]);
        }

        private static double Variance(double[] v)
        {
            double mean = v.Average();
            return v.Sum(x => (x - mean) * (x - mean)) / (v.Length - 1);
        }

        private static double StdDev(double[] v) => Math.Sqrt(Variance(v));

        private static (double Rho, double P) Spearman(double[] x, double[] y)
        {
            double[] rx = Ranks(x);
            double[] ry = Ranks(y);

            double mx = rx.Average(), my = ry.Average();
            double sxy = 0, sxx = 0, syy = 0;

            for (int i = 0; i < rx.Length; i++)
            {
                sxy += (rx[i] - mx) * (ry[i] - my);
                sxx += (rx[i] - mx) * (rx[i] - mx);
                syy += (ry[i] - my) * (ry[i] - my);
            }

            if (sxx <= 0 || syy <= 0)
                return (double.NaN, double.NaN);

            double rho = sxy / Math.Sqrt(sxx * syy);
            int n = x.Length;

            if (Math.Abs(rho) >= 1.0)
                return (rho, 0.0);

            double t = rho * Math.Sqrt((n - 2) / (1.0 - rho * rho));
            double p = 2.0 * (1.0 - StudentT.CDF(0, 1, n - 2, Math.Abs(t)));

            return (rho, p);
        }

        private static double[] Ranks(double[] values)
        {
            int n = values.Length;
            int[] order = Enumerable.Range(0, n).OrderBy(i => values[i]).ToArray();
            double[] ranks = new double[n];

            int pos = 0;
            while (pos < n)
            {
                int end = pos;
                while (end + 1 < n && values[order[end + 1]] == values[order[pos]])
                    end++;

                double rank = (pos + end) / 2.0 + 1.0;
                for (int k = pos; k <= end; k++)
                    ranks[order[k]] = rank;

                pos = end + 1;
            }

            return ranks;
        }
    }
}