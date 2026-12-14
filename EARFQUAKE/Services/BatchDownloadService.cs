using EARFQUAKE.Interop;
using System.Globalization;

namespace EARFQUAKE.Services
{
    /// <summary>Параметры пакетной загрузки событий вокруг площадки.</summary>
    public record BatchRequest(
        double Latitude,
        double Longitude,
        string Rings,          // "100-300:4.5,300-500:5.5": кольца расстояния (км) и минимальная магнитуда
        int YearFrom,
        int YearTo,
        string DataSource,     // FDSN-центр данных, например NCEDC
        string Networks,       // например PG
        string Stations,       // площадочная и опорные станции через запятую
        string Channels,       // например HN?
        string OutputDir,
        bool DryRun);          // true: только показать список событий, ничего не скачивать

    /// <summary>
    /// Запускает команду batch Python-части: поиск независимых событий вокруг площадки
    /// и загрузка записей нужных станций в подпапки (по одной на событие).
    /// Прерванную загрузку можно запустить снова: готовые события пропускаются.
    /// </summary>
    public class BatchDownloadService
    {
        private readonly PythonRunner _runner;

        public BatchDownloadService(PythonRunner runner) => _runner = runner;

        /// <returns>Путь к папке с событиями.</returns>
        public Task<string> RunAsync(
            BatchRequest request,
            IProgress<string>? progress = null,
            CancellationToken ct = default)
        {
            var inv = CultureInfo.InvariantCulture;

            var args = new List<string>
            {
                "batch",
                "--lat", request.Latitude.ToString("0.#####", inv),
                "--lon", request.Longitude.ToString("0.#####", inv),
                "--rings", request.Rings,
                "--year-from", request.YearFrom.ToString(inv),
                "--year-to", request.YearTo.ToString(inv),
                "--client", request.DataSource,
                "--network", request.Networks,
                "--stations", request.Stations,
                "--channels", request.Channels,
                "--out", request.OutputDir
            };

            if (request.DryRun)
                args.Add("--dry-run");

            return _runner.RunAsync(args, progress, ct);
        }
    }
}