using EARFQUAKE.Analysis;
using EARFQUAKE.Models;
using EARFQUAKE.Services;
using EARFQUAKE.Visualization;

namespace EARFQUAKE
{
    /// <summary>
    /// Главное окно: здесь только логика. Внешний вид правится в Конструкторе
    /// (MainForm.Designer.cs). Три вкладки:
    ///   1. Загрузка по площадке: BatchDownloadService (Python-команда batch);
    ///   2. Сравнение событий: ComparisonService и ComparisonStatistics;
    ///   3. Просмотр записей одного события: AnalysisService (шум и сигнал).
    /// </summary>
    public partial class MainForm : Form
    {
        private const string LocalItem = "Локальные файлы…";
        private const string SavedItem = "Сохранённый результат (.json.z)…";

        // Подсказки для выбранного центра данных: сети и каналы по умолчанию
        private static readonly Dictionary<string, (string Networks, string Channels)> SourceHints = new()
        {
            ["IRIS"] = ("IU,II", "BH?"),
            ["NCEDC"] = ("PG", "HH?,HN?"),
            ["SCEDC"] = ("PG", "HH?,HN?"),
        };

        // Вкладка «Сравнение событий»
        private List<string> _compareFiles = new();
        private List<EventComparison> _compareEvents = new();
        private string _compareChannelPrefix = "HN";

        private CancellationTokenSource? _cts;
        private List<SnrResult> _snrRows = new();

        private string? _localPath;        // папка или zip с SAC
        private string? _savedPath;        // сохранённый .json.z
        private int _previousSourceIndex;
        private bool _changingSource;

        public MainForm()
        {
            InitializeComponent();

            sourceBox.Items.AddRange(new object[]
            {
                "IRIS", "NCEDC", "SCEDC", "GFZ", "ORFEUS", "ETH", "INGV", "KOERI", "NOA", "EPOSFR",
                LocalItem, SavedItem
            });
            sourceBox.SelectedIndex = 0;   // сработает обработчик и подставит сети для IRIS

            snrGrid.CellFormatting += snrGrid_CellFormatting;

            // Вкладка загрузки: Диабло-Каньон по умолчанию
            batchSourceBox.Items.AddRange(new object[]
            {
                "NCEDC", "SCEDC", "IRIS", "GFZ", "ORFEUS", "ETH", "INGV", "KOERI", "NOA", "EPOSFR"
            });
            batchSourceBox.SelectedIndex = 0;
            batchLatBox.Value = 35.21m;
            batchLonBox.Value = -120.85m;
            batchOutBox.Text = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EARFQUAKE", "events");
        }

        // ====================================================================
        // Обработчики событий (подключаются в Конструкторе)
        // ====================================================================

        private async void runButton_Click(object? sender, EventArgs e) => await RunAsync();

        private void cancelButton_Click(object? sender, EventArgs e) => _cts?.Cancel();

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) => _cts?.Cancel();

        // Цвет строки по доле пригодных частот: зелёный, жёлтый, красный; серый для неоценённых.
        // Задаётся при отрисовке, поэтому не теряется, если вкладка в момент загрузки была скрыта.
        private void snrGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _snrRows.Count || e.CellStyle == null)
                return;

            var r = _snrRows[e.RowIndex];

            e.CellStyle.BackColor =
                !r.IsValid ? Color.LightGray
                : r.UsableFraction >= 0.8 ? Color.FromArgb(200, 235, 200)
                : r.UsableFraction >= 0.4 ? Color.FromArgb(250, 240, 190)
                : Color.FromArgb(245, 205, 205);
        }

        private void snrGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (snrGrid.CurrentRow == null)
                return;

            int index = snrGrid.CurrentRow.Index;

            if (index >= 0 && index < _snrRows.Count)
                ShowSnr(_snrRows[index]);
        }

        private void sourceBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_changingSource)
                return;

            string? selected = sourceBox.SelectedItem as string;

            if (selected == LocalItem)
            {
                string? path = AskLocalPath();

                if (path == null)
                {
                    RevertSourceSelection();
                    return;
                }

                _localPath = path;
                _savedPath = null;
                localPathLabel.Text = path;
            }
            else if (selected == SavedItem)
            {
                string? path = AskSavedPath();

                if (path == null)
                {
                    RevertSourceSelection();
                    return;
                }

                _savedPath = path;
                _localPath = null;
                localPathLabel.Text = path;
            }
            else
            {
                _localPath = null;
                _savedPath = null;

                // Для крупных центров без ограничения сетей запрос получается огромным,
                // поэтому подставляем разумные значения
                var hint = selected != null && SourceHints.TryGetValue(selected, out var h)
                    ? h
                    : ("", "BH?");

                networkBox.Text = hint.Item1;
                channelsBox.Text = hint.Item2;
            }

            _previousSourceIndex = sourceBox.SelectedIndex;
            UpdateSourceControls();
        }

        private void RevertSourceSelection()
        {
            _changingSource = true;
            sourceBox.SelectedIndex = _previousSourceIndex;
            _changingSource = false;
        }

        private string? AskLocalPath()
        {
            var answer = MessageBox.Show(
                this,
                "Выбрать zip-архив с SAC-файлами?\n\nДа: архив. Нет: папка.",
                "Локальные файлы",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                using var dlg = new OpenFileDialog
                {
                    Title = "Архив с SAC-файлами",
                    Filter = "Архив ZIP (*.zip)|*.zip"
                };
                return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
            }

            if (answer == DialogResult.No)
            {
                using var dlg = new FolderBrowserDialog
                {
                    Description = "Папка с SAC-файлами",
                    UseDescriptionForTitle = true
                };
                return dlg.ShowDialog(this) == DialogResult.OK ? dlg.SelectedPath : null;
            }

            return null;
        }

        private string? AskSavedPath()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Сохранённый результат (seismic_event.json.z)",
                Filter = "Результат (*.json.z;*.z;*.json)|*.json.z;*.z;*.json|Все файлы|*.*"
            };
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
        }

        private void UpdateSourceControls(bool busy = false)
        {
            bool offline = _localPath != null || _savedPath != null;
            bool online = !offline && !busy;

            // Для готовых данных время, длительность, сети и каналы не нужны
            timePicker.Enabled = online;
            durationBox.Enabled = online;
            networkBox.Enabled = online;
            channelsBox.Enabled = online;
            localPathLabel.Visible = offline;
        }

        // ====================================================================
        // Основная логика
        // ====================================================================

        private async Task RunAsync()
        {
            _cts = new CancellationTokenSource();
            SetBusy(true);
            logBox.Clear();

            string outDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EARFQUAKE", "output");

            // Progress создан в UI-потоке, поэтому Report сам возвращается в UI-поток
            var progress = new Progress<string>(AppendLog);

            try
            {
                var service = new AnalysisService(RunnerFactory.Create());

                var request = new AnalysisRequest(
                    timePicker.Value, (int)durationBox.Value, outDir,
                    DataSource: sourceBox.SelectedItem as string,
                    Networks: networkBox.Text,
                    Channels: channelsBox.Text,
                    LocalPath: _localPath,
                    SavedJsonPath: _savedPath);

                var output = await service.RunAsync(request, progress, _cts.Token);

                _snrRows = output.Snr
                    .OrderBy(r => r.Record.DistanceKm)
                    .ThenBy(r => r.Id)
                    .ToList();

                FillSnrGrid();
            }
            catch (OperationCanceledException)
            {
                AppendLog("Отменено.");
            }
            catch (Exception ex)
            {
                AppendLog("Ошибка: " + ex.Message);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void SetBusy(bool busy)
        {
            runButton.Enabled = !busy;
            batchFindButton.Enabled = !busy;
            batchRunButton.Enabled = !busy;
            batchBrowseButton.Enabled = !busy;
            compareFolderButton.Enabled = !busy;
            compareRunButton.Enabled = !busy && _compareFiles.Count > 0;
            cancelButton.Enabled = busy;
            sourceBox.Enabled = !busy;
            progressBar.Visible = busy;
            UpdateSourceControls(busy);
        }

        private void AppendLog(string line) => logBox.AppendText(line + Environment.NewLine);

        private static List<string> SplitList(string text) =>
            text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        // ====================================================================
        // Вкладка «Загрузка по площадке»
        // ====================================================================

        private void batchBrowseButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Папка для скачанных событий (в ней создаются подпапки событий)",
                UseDescriptionForTitle = true,
                SelectedPath = batchOutBox.Text
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
                batchOutBox.Text = dlg.SelectedPath;
        }

        private async void batchFindButton_Click(object? sender, EventArgs e) => await RunBatchAsync(dryRun: true);

        private async void batchRunButton_Click(object? sender, EventArgs e) => await RunBatchAsync(dryRun: false);

        private async Task RunBatchAsync(bool dryRun)
        {
            string outDir = batchOutBox.Text.Trim();
            string stations = string.Join(",", SplitList(batchStationsBox.Text));

            if (outDir.Length == 0 || stations.Length == 0)
            {
                MessageBox.Show(this, "Укажите папку и список станций.", "Загрузка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cts = new CancellationTokenSource();
            SetBusy(true);
            logBox.Clear();

            var progress = new Progress<string>(AppendLog);

            try
            {
                var request = new BatchRequest(
                    (double)batchLatBox.Value,
                    (double)batchLonBox.Value,
                    batchRingsBox.Text.Trim(),
                    (int)batchYearFromBox.Value,
                    (int)batchYearToBox.Value,
                    batchSourceBox.SelectedItem as string ?? "NCEDC",
                    batchNetworkBox.Text.Trim(),
                    stations,
                    batchChannelsBox.Text.Trim(),
                    outDir,
                    dryRun);

                var service = new BatchDownloadService(RunnerFactory.Create());
                string folder = await service.RunAsync(request, progress, _cts.Token);

                if (dryRun)
                {
                    AppendLog("Это только список. Для загрузки нажмите «Скачать».");
                }
                else
                {
                    LoadCompareFolder(folder);
                    ApplyBatchSettingsToCompare(stations);
                    AppendLog($"Загрузка завершена. Событий в папке: {_compareFiles.Count}.");

                    if (_compareFiles.Count > 0)
                        tabs.SelectedTab = comparePage;
                }
            }
            catch (OperationCanceledException)
            {
                AppendLog("Отменено. Уже скачанные события сохранены, повторный запуск продолжит с того же места.");
            }
            catch (Exception ex)
            {
                AppendLog("Ошибка: " + ex.Message);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        /// <summary>Первая станция списка площадочная, остальные опорные; префикс канала по первой маске.</summary>
        private void ApplyBatchSettingsToCompare(string stations)
        {
            var list = SplitList(stations);

            if (list.Count >= 2)
            {
                siteBox.Text = list[0];
                refsBox.Text = string.Join(",", list.Skip(1));
            }

            string mask = SplitList(batchChannelsBox.Text).FirstOrDefault() ?? "";

            if (mask.Length >= 2)
                _compareChannelPrefix = mask.Substring(0, 2);
        }

        // ====================================================================
        // Вкладка «Сравнение событий»
        // ====================================================================

        private const string CompareSpans = "0.6-1.6,2-3.2,4-8";
        private const int CompareMinEvents = 3;

        private void compareFolderButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Папка с событиями (в подпапках лежат seismic_event.json.z)",
                UseDescriptionForTitle = true
            };

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            LoadCompareFolder(dlg.SelectedPath);
        }

        private void LoadCompareFolder(string path)
        {
            _compareFiles = Directory
                .EnumerateFiles(path, "seismic_event.json.z", SearchOption.AllDirectories)
                .OrderBy(f => f)
                .ToList();

            compareFolderLabel.Text = $"{path}  (событий: {_compareFiles.Count})";
            compareRunButton.Enabled = _compareFiles.Count > 0;
        }

        private async void compareRunButton_Click(object? sender, EventArgs e)
        {
            List<SectorDef> sectors;
            List<(double Lo, double Hi)> spans;

            try
            {
                sectors = ComparisonStatistics.ParseSectors(sectorsBox.Text);
                spans = ComparisonStatistics.ParseSpans(CompareSpans);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось разобрать сектора (пример: N:335-30,NE:55-85,SE:110-170): " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var settings = new ComparisonSettings
            {
                Site = siteBox.Text.Trim(),
                References = SplitList(refsBox.Text),
                ChannelPrefix = _compareChannelPrefix,
                UseTotalHorizontal = totalHorizontalBox.Checked
            };

            _cts = new CancellationTokenSource();
            SetBusy(true);
            logBox.Clear();

            try
            {
                var progress = new Progress<string>(AppendLog);

                _compareEvents = await new ComparisonService()
                    .RunAsync(_compareFiles, settings, progress, _cts.Token);

                var result = ComparisonStatistics.Analyze(_compareEvents, sectors, spans, CompareMinEvents);

                FillCompareGrid(sectors);
                comparePlot.Reset(ComparisonPlotBuilder.Build(_compareEvents, sectors));
                comparePlot.Refresh();

                compareText.Text = ComparisonStatistics
                    .BuildReport(_compareEvents, result, CompareMinEvents)
                    .Replace("\r\n", "\n")
                    .Replace("\n", Environment.NewLine);

                compareCsvButton.Enabled = _compareEvents.Count > 0;
                AppendLog("Сравнение завершено.");
            }
            catch (OperationCanceledException)
            {
                AppendLog("Отменено.");
            }
            catch (Exception ex)
            {
                AppendLog("Ошибка: " + ex.Message);
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void compareCsvButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Сохранить отношения спектров",
                Filter = "CSV (*.csv)|*.csv",
                FileName = "compare_cs.csv"
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ComparisonService.ExportCsv(dlg.FileName, _compareEvents);
                AppendLog("CSV сохранён: " + dlg.FileName);
            }
        }

        private void FillCompareGrid(List<SectorDef> sectors)
        {
            compareGrid.DataSource = _compareEvents
                .OrderBy(ev => ev.AzimuthDeg)
                .Select(ev => new
                {
                    Event = ev.Label,
                    Magnitude = ev.Magnitude,
                    DistanceKm = ev.DistanceKm,
                    AzimuthDeg = ev.AzimuthDeg,
                    Sector = sectors.FirstOrDefault(s => !double.IsNaN(ev.AzimuthDeg) && s.Contains(ev.AzimuthDeg))?.Name ?? "",
                    Pairs = ev.Pairs.Count,
                    Note = ev.Note
                })
                .ToList();

            var headers = new Dictionary<string, (string Text, string Format)>
            {
                ["Event"] = ("Событие", ""),
                ["Magnitude"] = ("M", "F1"),
                ["DistanceKm"] = ("Расст., км", "F0"),
                ["AzimuthDeg"] = ("Азимут", "F0"),
                ["Sector"] = ("Сектор", ""),
                ["Pairs"] = ("Пар", ""),
                ["Note"] = ("Примечание", "")
            };

            foreach (DataGridViewColumn col in compareGrid.Columns)
            {
                if (headers.TryGetValue(col.Name, out var h))
                {
                    col.HeaderText = h.Text;
                    col.DefaultCellStyle.Format = h.Format;
                }
            }
        }

        // ====================================================================
        // Вкладка «Просмотр записей»
        // ====================================================================

        private void FillSnrGrid()
        {
            snrGrid.DataSource = _snrRows
                .Select(r => new
                {
                    Record = r.Id,
                    DistanceKm = r.Record.DistanceKm,
                    PSeconds = r.Record.PArrivalSeconds,
                    SnrLowDb = r.SnrLowDb,
                    SnrHighDb = r.SnrHighDb,
                    UsableFraction = r.UsableFraction,
                    BandText = r.BandText,
                    NoiseSeconds = r.IsValid ? r.NoiseEndSeconds - r.NoiseStartSeconds : double.NaN,
                    SignalSeconds = r.IsValid ? r.SignalEndSeconds - r.SignalStartSeconds : double.NaN,
                    Status = r.Status
                })
                .ToList();

            var headers = new Dictionary<string, (string Text, string Format)>
            {
                ["Record"] = ("Запись", ""),
                ["DistanceKm"] = ("Расст., км", "F0"),
                ["PSeconds"] = ("P от начала, с", "F0"),
                ["SnrLowDb"] = ("SNR 0.5–2 Гц, дБ", "F1"),
                ["SnrHighDb"] = ("SNR 2–10 Гц, дБ", "F1"),
                ["UsableFraction"] = ("Частот с SNR ≥ 10 дБ", "P0"),
                ["BandText"] = ("Пригодная полоса, Гц", ""),
                ["NoiseSeconds"] = ("Шум, с", "F0"),
                ["SignalSeconds"] = ("Сигнал, с", "F0"),
                ["Status"] = ("Статус", "")
            };

            foreach (DataGridViewColumn col in snrGrid.Columns)
            {
                if (headers.TryGetValue(col.Name, out var h))
                {
                    col.HeaderText = h.Text;
                    col.DefaultCellStyle.Format = h.Format;
                }
            }

            snrSummaryLabel.Text = BuildSnrSummary();

            if (_snrRows.Count > 0 && snrGrid.Rows.Count > 0)
            {
                snrGrid.CurrentCell = snrGrid.Rows[0].Cells[0];
                ShowSnr(_snrRows[0]);
            }
        }

        private string BuildSnrSummary()
        {
            int total = _snrRows.Count;
            int valid = _snrRows.Count(r => r.IsValid);
            int noSignal = _snrRows.Count(r => r.Status.StartsWith("нет сигнала"));
            int incomplete = total - valid - noSignal;

            var withBand = _snrRows.Where(r => r.IsValid && r.HasBand).ToList();

            string text = $"Записей: {total}. Оценено: {valid}, без сигнала: {noSignal}, " +
                          $"неполные и прочие: {incomplete}.";

            if (withBand.Count == 0)
                return text + " Пригодной полосы нет ни у одной записи.";

            double from = withBand.Max(r => r.BandFromHz);
            double to = withBand.Min(r => r.BandToHz);

            var upper = withBand.Select(r => r.BandToHz).OrderBy(v => v).ToList();
            double median = upper[upper.Count / 2];

            text += from < to
                ? $" Общая пригодная полоса оценённых записей: {from:0.##}–{to:0.##} Гц"
                : " Общей пригодной полосы у оценённых записей нет";

            return text + $" (медиана верхней границы {median:0.##} Гц).";
        }

        private void ShowSnr(SnrResult r)
        {
            var plt = SnrPlotBuilder.Build(r);

            snrPlot.Reset(plt);
            snrPlot.Refresh();

            waveformPlot.Reset(WaveformPlotBuilder.Build(r));
            waveformPlot.Refresh();

            snrInfoLabel.Text = r.IsValid
                ? $"{r.Id}: шум {r.NoiseStartSeconds:F0}–{r.NoiseEndSeconds:F0} с, " +
                  $"сигнал {r.SignalStartSeconds:F0}–{r.SignalEndSeconds:F0} с. " +
                  $"SNR 0.5–2 Гц: {r.SnrLowDb:F1} дБ, 2–10 Гц: {r.SnrHighDb:F1} дБ; " +
                  $"частот с SNR ≥ 10 дБ: {r.UsableFraction:P0}; " +
                  $"пригодная полоса: {r.BandText} Гц"
                : $"{r.Id}: {r.Status}";
        }
    }
}