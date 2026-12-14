using EARFQUAKE.Analysis;
using EARFQUAKE.Models;
using System.Globalization;
using System.Text;

namespace EARFQUAKE.Services
{
    public class ComparisonSettings
    {
        public string Site { get; set; } = "DCD";
        public List<string> References { get; set; } = new();
        public string ChannelPrefix { get; set; } = "HN";

        /// <summary>
        /// false: среднее геометрическое отношений E и N (по умолчанию);
        /// true: отношение полных горизонтальных амплитуд sqrt(E² + N²), не зависящее от ориентации датчиков.
        /// </summary>
        public bool UseTotalHorizontal { get; set; }
    }

    /// <summary>
    /// Загружает несколько сохранённых событий (seismic_event.json.z) и для каждого считает
    /// отношения спектров площадочной станции к опорным (горизонтали).
    /// </summary>
    public class ComparisonService
    {
        public async Task<List<EventComparison>> RunAsync(
            IReadOnlyList<string> files,
            ComparisonSettings settings,
            IProgress<string>? progress = null,
            CancellationToken ct = default)
        {
            return await Task.Run(() =>
            {
                var events = new List<EventComparison>();
                var noise = new NoiseSignalAnalyzer();
                var ratio = new SpectralRatioAnalyzer();

                for (int i = 0; i < files.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();

                    string label = Path.GetFileName(Path.GetDirectoryName(files[i])) ?? files[i];
                    progress?.Report($"Событие {i + 1}/{files.Count}: {label}");

                    var ev = new EventComparison { Label = label };

                    try
                    {
                        var all = new SacLoader().LoadFromJson(files[i]);
                        ProcessEvent(ev, all, settings, noise, ratio);
                    }
                    catch (Exception ex)
                    {
                        ev.Note = "ошибка: " + ex.Message;
                    }

                    events.Add(ev);
                }

                return events;
            }, ct);
        }

        private static void ProcessEvent(
            EventComparison ev,
            List<SacFile> all,
            ComparisonSettings settings,
            NoiseSignalAnalyzer noise,
            SpectralRatioAnalyzer ratio)
        {
            var wanted = new HashSet<string>(settings.References) { settings.Site };

            // Для каждой (станция, компонента) берём самую длинную запись (фрагменты триггерных станций короче)
            var pool = new Dictionary<(string Station, char Comp), SacFile>();

            foreach (var rec in all)
            {
                if (!wanted.Contains(rec.Station) ||
                    !rec.Channel.StartsWith(settings.ChannelPrefix, StringComparison.Ordinal) ||
                    rec.Channel.Length < 3)
                {
                    continue;
                }

                char comp = rec.Channel[^1];

                if (comp != 'E' && comp != 'N')
                    continue;

                var key = (rec.Station, comp);

                if (!pool.TryGetValue(key, out var existing) || rec.DataSample.Length > existing.DataSample.Length)
                    pool[key] = rec;
            }

            var snr = pool.ToDictionary(kv => kv.Key, kv => noise.Analyze(kv.Value));

            if (!pool.TryGetValue((settings.Site, 'E'), out var siteE) &&
                !pool.TryGetValue((settings.Site, 'N'), out siteE))
            {
                ev.Note = $"нет записей станции {settings.Site}";
                return;
            }

            ev.Magnitude = siteE.EventMagnitude;
            ev.DepthKm = siteE.EventDepth;
            ev.DistanceKm = siteE.DistanceKm;
            ev.AzimuthDeg = Azimuth(siteE.Latitude, siteE.Longitude, siteE.EventLatitude, siteE.EventLongitude);

            foreach (string reference in settings.References)
            {
                var byComponent = new Dictionary<char, PairRatio>();

                foreach (char comp in new[] { 'E', 'N' })
                {
                    if (!pool.TryGetValue((settings.Site, comp), out var site) ||
                        !pool.TryGetValue((reference, comp), out var refRecord))
                    {
                        continue;
                    }

                    var bands = ratio.Compute(site, snr[(settings.Site, comp)], refRecord, snr[(reference, comp)]);

                    if (bands != null)
                        byComponent[comp] = new PairRatio { Reference = reference, Component = comp.ToString(), Bands = bands };
                }

                if (byComponent.TryGetValue('E', out var e) && byComponent.TryGetValue('N', out var n))
                {
                    ev.Pairs.Add(settings.UseTotalHorizontal
                        ? ratio.CombineTotalHorizontal(e, n)
                        : ratio.CombineGeometricMean(e, n));
                }
            }

            if (ev.Pairs.Count == 0)
                ev.Note = "нет пар станций с валидными записями";
        }

        /// <summary>Сохраняет строки в том же формате, что compare.csv у compare_events.py (для сверки).</summary>
        public static void ExportCsv(string path, List<EventComparison> events)
        {
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();

            sb.AppendLine("event;azimuth_deg;distance_km;magnitude;component;reference;band_center_hz;valid;bins;ratio_db;abs_site_db;abs_ref_db");

            foreach (var ev in events)
            {
                foreach (var pair in ev.Pairs)
                {
                    foreach (var b in pair.Bands)
                    {
                        sb.AppendLine(string.Join(";",
                            ev.Label,
                            ev.AzimuthDeg.ToString("0.0", inv),
                            ev.DistanceKm.ToString("0", inv),
                            ev.Magnitude.ToString("R", inv),
                            pair.Component,
                            pair.Reference,
                            b.Center.ToString("0.000", inv),
                            b.Valid ? "1" : "0",
                            b.Bins.ToString(inv),
                            b.RatioDb.ToString("R", inv),
                            b.SiteDb.ToString("R", inv),
                            b.RefDb.ToString("R", inv)));
                    }
                }
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        // Начальный азимут от точки 1 к точке 2, градусы по часовой стрелке от севера
        private static double Azimuth(double lat1, double lon1, double lat2, double lon2)
        {
            double p1 = lat1 * Math.PI / 180.0;
            double p2 = lat2 * Math.PI / 180.0;
            double dl = (lon2 - lon1) * Math.PI / 180.0;

            double y = Math.Sin(dl) * Math.Cos(p2);
            double x = Math.Cos(p1) * Math.Sin(p2) - Math.Sin(p1) * Math.Cos(p2) * Math.Cos(dl);

            return (Math.Atan2(y, x) * 180.0 / Math.PI + 360.0) % 360.0;
        }
    }
}