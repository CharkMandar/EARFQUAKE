using EARFQUAKE.Interop;
using EARFQUAKE.Models;
using EARFQUAKE.Processing;
using EARFQUAKE.Analysis;
using System.Globalization;

namespace EARFQUAKE.Services
{
    public record AnalysisRequest(
    DateTime TimeUtc,
    int DurationSeconds,
    string OutputDir,
    string? DataSource = null,
    string Networks = "*",
    string Channels = "BH?",
    string? LocalPath = null,
    string? SavedJsonPath = null);   // готовый .json.z: Python не запускается

    public record AnalysisOutput(
    List<SacFile> Records,
    List<StationSpectralResult> Results,
    List<SnrResult> Snr);

    /// <summary>
    /// Создаёт PythonRunner: sacfetch.exe рядом с программой у пользователя,
    /// Python из .venv при разработке (только Debug).
    /// </summary>
    public static class RunnerFactory
    {
        public static PythonRunner Create()
        {
            string exe = Path.Combine(AppContext.BaseDirectory, "sacfetch", "sacfetch.exe");
            if (File.Exists(exe))
                return new PythonRunner(exe);

#if DEBUG
            return new PythonRunner(
                @"C:\Users\mihas\PycharmProjects\FullSacShit\.venv\Scripts\python.exe",
                @"C:\Users\mihas\source\repos\EARFQUAKE\python\SacProcessor.py");
#else
            throw new FileNotFoundException(
                "Не найден sacfetch\\sacfetch.exe рядом с программой. " +
                "Распакуйте архив целиком и запустите EARFQUAKE.exe из распакованной папки.",
                exe);
#endif
        }
    }

    /// <summary>
    /// Полный цикл: Python (скачивание) → загрузка JSON → очистка → спектральный анализ.
    /// Форма только вызывает RunAsync и показывает результат.
    /// </summary>
    public class AnalysisService
    {
        private readonly PythonRunner _runner;

        public AnalysisService(PythonRunner runner) => _runner = runner;

        public async Task<AnalysisOutput> RunAsync(
            AnalysisRequest request,
            IProgress<string>? progress = null,
            CancellationToken ct = default)
        {
            Directory.CreateDirectory(request.OutputDir);
            string json;

            if (request.SavedJsonPath != null)
            {
                // Готовый результат: Python не запускаем
                progress?.Report("Открытие сохранённого результата...");
                json = request.SavedJsonPath;
            }
            else
            {
                string[] args;

                if (request.LocalPath != null)
                {
                    progress?.Report("Чтение локальных файлов...");
                    args = new[] { "sac-dir", "--dir", request.LocalPath, "--out", request.OutputDir };
                }
                else
                {
                    progress?.Report("Скачивание данных, это может занять несколько минут...");
                    args = new[]
                    {
                        "download",
                        "--time", request.TimeUtc.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture),
                        "--duration", request.DurationSeconds.ToString(CultureInfo.InvariantCulture),
                        "--client", request.DataSource ?? "IRIS",
                        "--network", string.IsNullOrWhiteSpace(request.Networks) ? "*" : request.Networks.Trim(),
                        "--channels", string.IsNullOrWhiteSpace(request.Channels) ? "BH?" : request.Channels.Trim(),
                        "--out", request.OutputDir
                    };
                }

                json = await _runner.RunAsync(args, progress, ct);
            }

            // Всё тяжёлое дальше уходит в пул потоков, чтобы окно не зависало
            return await Task.Run(() =>
            {
                progress?.Report("Загрузка записей...");
                var loaded = new SacLoader().LoadFromJson(json);
                var records = new SeismicDataCleaner().RemoveDuplicates(loaded).ToList();
                progress?.Report($"Записей после очистки: {records.Count}");

                var analyzer = new SeismicSpectralAnalyzer();
                var results = new List<StationSpectralResult>();

                for (int i = 0; i < records.Count; i++)
                {
                    ct.ThrowIfCancellationRequested();

                    var r = analyzer.AnalyzeSacFile(records[i]);
                    if (r != null)
                        results.Add(r);

                    if ((i + 1) % 10 == 0 || i + 1 == records.Count)
                        progress?.Report($"Спектральный анализ: {i + 1}/{records.Count}");
                }

                progress?.Report("Оценка отношения сигнал/шум...");
                var snr = new NoiseSignalAnalyzer().AnalyzeAll(records, ct);

                progress?.Report($"Готово. Проанализировано записей: {results.Count}");
                return new AnalysisOutput(records, results, snr);

            }, ct);
        }
    }
}
