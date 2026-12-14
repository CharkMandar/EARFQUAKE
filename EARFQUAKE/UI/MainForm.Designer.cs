namespace EARFQUAKE
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Метод для поддержки Конструктора. Не изменяйте его вручную,
        /// правьте окно через Конструктор.
        /// </summary>
        private void InitializeComponent()
        {
            topPanel = new FlowLayoutPanel();
            labelSource = new Label();
            sourceBox = new ComboBox();
            labelNetwork = new Label();
            networkBox = new TextBox();
            labelChannels = new Label();
            channelsBox = new TextBox();
            labelTime = new Label();
            timePicker = new DateTimePicker();
            labelDuration = new Label();
            durationBox = new NumericUpDown();
            runButton = new Button();
            cancelButton = new Button();
            localPathLabel = new Label();
            tabs = new TabControl();
            downloadPage = new TabPage();
            downloadHintLabel = new Label();
            downloadTop = new FlowLayoutPanel();
            labelLat = new Label();
            batchLatBox = new NumericUpDown();
            labelLon = new Label();
            batchLonBox = new NumericUpDown();
            labelRings = new Label();
            batchRingsBox = new TextBox();
            labelYears = new Label();
            batchYearFromBox = new NumericUpDown();
            labelYearsDash = new Label();
            batchYearToBox = new NumericUpDown();
            labelBatchSource = new Label();
            batchSourceBox = new ComboBox();
            labelBatchNetwork = new Label();
            batchNetworkBox = new TextBox();
            labelBatchStations = new Label();
            batchStationsBox = new TextBox();
            labelBatchChannels = new Label();
            batchChannelsBox = new TextBox();
            labelBatchOut = new Label();
            batchOutBox = new TextBox();
            batchBrowseButton = new Button();
            batchFindButton = new Button();
            batchRunButton = new Button();
            statusPanel = new Panel();
            snrPage = new TabPage();
            snrSplit = new SplitContainer();
            snrGrid = new DataGridView();
            snrInfoLabel = new Label();
            snrPlot = new ScottPlot.WinForms.FormsPlot();
            waveformPlot = new ScottPlot.WinForms.FormsPlot();
            snrSummaryLabel = new Label();
            comparePage = new TabPage();
            compareSplit = new SplitContainer();
            compareGrid = new DataGridView();
            comparePlot = new ScottPlot.WinForms.FormsPlot();
            compareText = new TextBox();
            compareTop = new FlowLayoutPanel();
            compareFolderButton = new Button();
            compareFolderLabel = new Label();
            labelSite = new Label();
            siteBox = new TextBox();
            labelRefs = new Label();
            refsBox = new TextBox();
            labelSectors = new Label();
            sectorsBox = new TextBox();
            compareRunButton = new Button();
            compareCsvButton = new Button();
            totalHorizontalBox = new CheckBox();
            progressBar = new ProgressBar();
            logBox = new TextBox();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)durationBox).BeginInit();
            tabs.SuspendLayout();
            downloadPage.SuspendLayout();
            downloadTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)batchLatBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)batchLonBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)batchYearFromBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)batchYearToBox).BeginInit();
            statusPanel.SuspendLayout();
            snrPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)snrSplit).BeginInit();
            snrSplit.Panel1.SuspendLayout();
            snrSplit.Panel2.SuspendLayout();
            snrSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)snrGrid).BeginInit();
            comparePage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)compareSplit).BeginInit();
            compareSplit.Panel1.SuspendLayout();
            compareSplit.Panel2.SuspendLayout();
            compareSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)compareGrid).BeginInit();
            compareTop.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.AutoSize = true;
            topPanel.Controls.Add(labelSource);
            topPanel.Controls.Add(sourceBox);
            topPanel.Controls.Add(labelNetwork);
            topPanel.Controls.Add(networkBox);
            topPanel.Controls.Add(labelChannels);
            topPanel.Controls.Add(channelsBox);
            topPanel.Controls.Add(labelTime);
            topPanel.Controls.Add(timePicker);
            topPanel.Controls.Add(labelDuration);
            topPanel.Controls.Add(durationBox);
            topPanel.Controls.Add(runButton);
            topPanel.Controls.Add(localPathLabel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Padding = new Padding(8, 9, 8, 9);
            topPanel.Size = new Size(1084, 90);
            topPanel.TabIndex = 0;
            topPanel.SetFlowBreak(channelsBox, true);
            // 
            // labelSource
            // 
            labelSource.AutoSize = true;
            labelSource.Location = new Point(8, 16);
            labelSource.Margin = new Padding(0, 7, 4, 0);
            labelSource.Name = "labelSource";
            labelSource.Size = new Size(67, 17);
            labelSource.TabIndex = 0;
            labelSource.Text = "Источник:";
            // 
            // sourceBox
            // 
            sourceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            sourceBox.FormattingEnabled = true;
            sourceBox.Location = new Point(79, 12);
            sourceBox.Name = "sourceBox";
            sourceBox.Size = new Size(140, 25);
            sourceBox.TabIndex = 1;
            sourceBox.SelectedIndexChanged += sourceBox_SelectedIndexChanged;
            // 
            // labelNetwork
            // 
            labelNetwork.AutoSize = true;
            labelNetwork.Location = new Point(234, 16);
            labelNetwork.Margin = new Padding(12, 7, 4, 0);
            labelNetwork.Name = "labelNetwork";
            labelNetwork.Size = new Size(40, 17);
            labelNetwork.TabIndex = 2;
            labelNetwork.Text = "Сети:";
            // 
            // networkBox
            // 
            networkBox.Location = new Point(281, 12);
            networkBox.Name = "networkBox";
            networkBox.PlaceholderText = "все";
            networkBox.Size = new Size(90, 25);
            networkBox.TabIndex = 3;
            // 
            // labelChannels
            // 
            labelChannels.AutoSize = true;
            labelChannels.Location = new Point(386, 16);
            labelChannels.Margin = new Padding(12, 7, 4, 0);
            labelChannels.Name = "labelChannels";
            labelChannels.Size = new Size(56, 17);
            labelChannels.TabIndex = 4;
            labelChannels.Text = "Каналы:";
            // 
            // channelsBox
            // 
            channelsBox.Location = new Point(449, 12);
            channelsBox.Name = "channelsBox";
            channelsBox.Size = new Size(70, 25);
            channelsBox.TabIndex = 5;
            channelsBox.Text = "BH?";
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Location = new Point(8, 47);
            labelTime.Margin = new Padding(0, 7, 4, 0);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(138, 17);
            labelTime.TabIndex = 6;
            labelTime.Text = "Время события (UTC):";
            // 
            // timePicker
            // 
            timePicker.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            timePicker.Format = DateTimePickerFormat.Custom;
            timePicker.Location = new Point(153, 43);
            timePicker.Name = "timePicker";
            timePicker.Size = new Size(170, 25);
            timePicker.TabIndex = 7;
            timePicker.Value = new DateTime(2012, 8, 14, 2, 59, 0, 0);
            // 
            // labelDuration
            // 
            labelDuration.AutoSize = true;
            labelDuration.Location = new Point(338, 47);
            labelDuration.Margin = new Padding(12, 7, 4, 0);
            labelDuration.Name = "labelDuration";
            labelDuration.Size = new Size(106, 17);
            labelDuration.TabIndex = 8;
            labelDuration.Text = "Длительность, с:";
            // 
            // durationBox
            // 
            durationBox.Increment = new decimal(new int[] { 600, 0, 0, 0 });
            durationBox.Location = new Point(451, 43);
            durationBox.Maximum = new decimal(new int[] { 86400, 0, 0, 0 });
            durationBox.Minimum = new decimal(new int[] { 60, 0, 0, 0 });
            durationBox.Name = "durationBox";
            durationBox.Size = new Size(70, 25);
            durationBox.TabIndex = 9;
            durationBox.Value = new decimal(new int[] { 3600, 0, 0, 0 });
            // 
            // runButton
            // 
            runButton.AutoSize = true;
            runButton.Location = new Point(527, 43);
            runButton.Name = "runButton";
            runButton.Size = new Size(81, 31);
            runButton.TabIndex = 10;
            runButton.Text = "Скачать и проверить";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += runButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Dock = DockStyle.Right;
            cancelButton.Enabled = false;
            cancelButton.Location = new Point(994, 9);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(90, 93);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // localPathLabel
            // 
            localPathLabel.AutoEllipsis = true;
            localPathLabel.Location = new Point(699, 50);
            localPathLabel.Margin = new Padding(12, 7, 4, 0);
            localPathLabel.Name = "localPathLabel";
            localPathLabel.Size = new Size(360, 17);
            localPathLabel.TabIndex = 12;
            localPathLabel.Visible = false;
            // 
            // tabs
            // 
            tabs.Controls.Add(downloadPage);
            tabs.Controls.Add(comparePage);
            tabs.Controls.Add(snrPage);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1084, 650);
            tabs.TabIndex = 1;
            // 
            // snrPage
            // 
            snrPage.Controls.Add(snrSplit);
            snrPage.Controls.Add(topPanel);
            snrPage.Location = new Point(4, 26);
            snrPage.Name = "snrPage";
            snrPage.Size = new Size(1076, 620);
            snrPage.TabIndex = 2;
            snrPage.Text = "Просмотр записей";
            snrPage.UseVisualStyleBackColor = true;
            // 
            // snrSplit
            // 
            snrSplit.Dock = DockStyle.Fill;
            snrSplit.Location = new Point(0, 0);
            snrSplit.Name = "snrSplit";
            // 
            // snrSplit.Panel1
            // 
            snrSplit.Panel1.Controls.Add(snrGrid);
            snrSplit.Panel1.Controls.Add(snrSummaryLabel);
            // 
            // snrSplit.Panel2
            // 
            snrSplit.Panel2.Controls.Add(snrPlot);
            snrSplit.Panel2.Controls.Add(waveformPlot);
            snrSplit.Panel2.Controls.Add(snrInfoLabel);
            snrSplit.Size = new Size(1076, 620);
            snrSplit.SplitterDistance = 560;
            snrSplit.TabIndex = 0;
            // 
            // snrGrid
            // 
            snrGrid.AllowUserToAddRows = false;
            snrGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            snrGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            snrGrid.Dock = DockStyle.Fill;
            snrGrid.Location = new Point(0, 0);
            snrGrid.MultiSelect = false;
            snrGrid.Name = "snrGrid";
            snrGrid.ReadOnly = true;
            snrGrid.RowHeadersVisible = false;
            snrGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            snrGrid.Size = new Size(560, 556);
            snrGrid.TabIndex = 0;
            snrGrid.SelectionChanged += snrGrid_SelectionChanged;
            // 
            // snrSummaryLabel
            // 
            snrSummaryLabel.Dock = DockStyle.Bottom;
            snrSummaryLabel.Location = new Point(0, 556);
            snrSummaryLabel.Name = "snrSummaryLabel";
            snrSummaryLabel.Padding = new Padding(6, 4, 6, 4);
            snrSummaryLabel.Size = new Size(560, 64);
            snrSummaryLabel.TabIndex = 1;
            // 
            // snrInfoLabel
            // 
            snrInfoLabel.Dock = DockStyle.Top;
            snrInfoLabel.Location = new Point(0, 0);
            snrInfoLabel.Name = "snrInfoLabel";
            snrInfoLabel.Padding = new Padding(6, 4, 6, 4);
            snrInfoLabel.Size = new Size(512, 48);
            snrInfoLabel.TabIndex = 1;
            snrInfoLabel.Text = "Выберите запись в таблице слева";
            // 
            // snrPlot
            // 
            snrPlot.Dock = DockStyle.Fill;
            snrPlot.Location = new Point(0, 48);
            snrPlot.Name = "snrPlot";
            snrPlot.Size = new Size(512, 372);
            snrPlot.TabIndex = 0;
            // 
            // waveformPlot
            // 
            waveformPlot.Dock = DockStyle.Bottom;
            waveformPlot.Location = new Point(0, 420);
            waveformPlot.Name = "waveformPlot";
            waveformPlot.Size = new Size(512, 200);
            waveformPlot.TabIndex = 2;
            // 
            // downloadPage
            // 
            downloadPage.Controls.Add(downloadHintLabel);
            downloadPage.Controls.Add(downloadTop);
            downloadPage.Location = new Point(4, 26);
            downloadPage.Name = "downloadPage";
            downloadPage.Size = new Size(1076, 620);
            downloadPage.TabIndex = 0;
            downloadPage.Text = "1. Загрузка по площадке";
            downloadPage.UseVisualStyleBackColor = true;
            // 
            // downloadHintLabel
            // 
            downloadHintLabel.Dock = DockStyle.Fill;
            downloadHintLabel.Location = new Point(0, 120);
            downloadHintLabel.Name = "downloadHintLabel";
            downloadHintLabel.Padding = new Padding(10, 12, 10, 8);
            downloadHintLabel.Size = new Size(1076, 500);
            downloadHintLabel.TabIndex = 1;
            downloadHintLabel.Text = "Порядок работы:\n" +
                "1. «Найти события» покажет в журнале, какие события будут скачаны (ничего не загружает).\n" +
                "2. «Скачать» загрузит записи станций в выбранную папку, по одной подпапке на событие. " +
                "Загрузку можно прервать кнопкой «Отмена» и запустить снова: готовые события пропускаются.\n" +
                "3. По окончании откроется вкладка «Сравнение событий» с уже подставленной папкой и станциями.\n\n" +
                "Станции: первая в списке площадочная, остальные опорные.\n" +
                "Кольца: «от-до км:минимальная магнитуда» через запятую; события из серии афтершоков отбрасываются.";
            // 
            // downloadTop
            // 
            downloadTop.AutoSize = true;
            downloadTop.Controls.Add(labelLat);
            downloadTop.Controls.Add(batchLatBox);
            downloadTop.Controls.Add(labelLon);
            downloadTop.Controls.Add(batchLonBox);
            downloadTop.Controls.Add(labelRings);
            downloadTop.Controls.Add(batchRingsBox);
            downloadTop.Controls.Add(labelYears);
            downloadTop.Controls.Add(batchYearFromBox);
            downloadTop.Controls.Add(labelYearsDash);
            downloadTop.Controls.Add(batchYearToBox);
            downloadTop.Controls.Add(labelBatchSource);
            downloadTop.Controls.Add(batchSourceBox);
            downloadTop.Controls.Add(labelBatchNetwork);
            downloadTop.Controls.Add(batchNetworkBox);
            downloadTop.Controls.Add(labelBatchStations);
            downloadTop.Controls.Add(batchStationsBox);
            downloadTop.Controls.Add(labelBatchChannels);
            downloadTop.Controls.Add(batchChannelsBox);
            downloadTop.Controls.Add(labelBatchOut);
            downloadTop.Controls.Add(batchOutBox);
            downloadTop.Controls.Add(batchBrowseButton);
            downloadTop.Controls.Add(batchFindButton);
            downloadTop.Controls.Add(batchRunButton);
            downloadTop.Dock = DockStyle.Top;
            downloadTop.Location = new Point(0, 0);
            downloadTop.Name = "downloadTop";
            downloadTop.Padding = new Padding(6);
            downloadTop.Size = new Size(1076, 120);
            downloadTop.TabIndex = 0;
            downloadTop.SetFlowBreak(batchYearToBox, true);
            downloadTop.SetFlowBreak(batchChannelsBox, true);
            // 
            // labelLat
            // 
            labelLat.AutoSize = true;
            labelLat.Margin = new Padding(3, 7, 4, 0);
            labelLat.Name = "labelLat";
            labelLat.TabIndex = 0;
            labelLat.Text = "Широта:";
            // 
            // batchLatBox
            // 
            batchLatBox.DecimalPlaces = 4;
            batchLatBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            batchLatBox.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            batchLatBox.Minimum = new decimal(new int[] { 90, 0, 0, int.MinValue });
            batchLatBox.Name = "batchLatBox";
            batchLatBox.Size = new Size(85, 25);
            batchLatBox.TabIndex = 1;
            // 
            // labelLon
            // 
            labelLon.AutoSize = true;
            labelLon.Margin = new Padding(7, 7, 4, 0);
            labelLon.Name = "labelLon";
            labelLon.TabIndex = 2;
            labelLon.Text = "Долгота:";
            // 
            // batchLonBox
            // 
            batchLonBox.DecimalPlaces = 4;
            batchLonBox.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            batchLonBox.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            batchLonBox.Minimum = new decimal(new int[] { 180, 0, 0, int.MinValue });
            batchLonBox.Name = "batchLonBox";
            batchLonBox.Size = new Size(90, 25);
            batchLonBox.TabIndex = 3;
            // 
            // labelRings
            // 
            labelRings.AutoSize = true;
            labelRings.Margin = new Padding(7, 7, 4, 0);
            labelRings.Name = "labelRings";
            labelRings.TabIndex = 4;
            labelRings.Text = "Кольца (км:M):";
            // 
            // batchRingsBox
            // 
            batchRingsBox.Name = "batchRingsBox";
            batchRingsBox.Size = new Size(200, 25);
            batchRingsBox.TabIndex = 5;
            batchRingsBox.Text = "100-300:4.5,300-500:5.5";
            // 
            // labelYears
            // 
            labelYears.AutoSize = true;
            labelYears.Margin = new Padding(7, 7, 4, 0);
            labelYears.Name = "labelYears";
            labelYears.TabIndex = 6;
            labelYears.Text = "Годы:";
            // 
            // batchYearFromBox
            // 
            batchYearFromBox.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            batchYearFromBox.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
            batchYearFromBox.Name = "batchYearFromBox";
            batchYearFromBox.Size = new Size(65, 25);
            batchYearFromBox.TabIndex = 7;
            batchYearFromBox.Value = new decimal(new int[] { 2009, 0, 0, 0 });
            // 
            // labelYearsDash
            // 
            labelYearsDash.AutoSize = true;
            labelYearsDash.Margin = new Padding(3, 7, 3, 0);
            labelYearsDash.Name = "labelYearsDash";
            labelYearsDash.TabIndex = 8;
            labelYearsDash.Text = "–";
            // 
            // batchYearToBox
            // 
            batchYearToBox.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            batchYearToBox.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
            batchYearToBox.Name = "batchYearToBox";
            batchYearToBox.Size = new Size(65, 25);
            batchYearToBox.TabIndex = 9;
            batchYearToBox.Value = new decimal(new int[] { 2025, 0, 0, 0 });
            // 
            // labelBatchSource
            // 
            labelBatchSource.AutoSize = true;
            labelBatchSource.Margin = new Padding(3, 7, 4, 0);
            labelBatchSource.Name = "labelBatchSource";
            labelBatchSource.TabIndex = 10;
            labelBatchSource.Text = "Центр данных:";
            // 
            // batchSourceBox
            // 
            batchSourceBox.DropDownStyle = ComboBoxStyle.DropDownList;
            batchSourceBox.FormattingEnabled = true;
            batchSourceBox.Name = "batchSourceBox";
            batchSourceBox.Size = new Size(100, 25);
            batchSourceBox.TabIndex = 11;
            // 
            // labelBatchNetwork
            // 
            labelBatchNetwork.AutoSize = true;
            labelBatchNetwork.Margin = new Padding(7, 7, 4, 0);
            labelBatchNetwork.Name = "labelBatchNetwork";
            labelBatchNetwork.TabIndex = 12;
            labelBatchNetwork.Text = "Сети:";
            // 
            // batchNetworkBox
            // 
            batchNetworkBox.Name = "batchNetworkBox";
            batchNetworkBox.Size = new Size(60, 25);
            batchNetworkBox.TabIndex = 13;
            batchNetworkBox.Text = "PG";
            // 
            // labelBatchStations
            // 
            labelBatchStations.AutoSize = true;
            labelBatchStations.Margin = new Padding(7, 7, 4, 0);
            labelBatchStations.Name = "labelBatchStations";
            labelBatchStations.TabIndex = 14;
            labelBatchStations.Text = "Станции:";
            // 
            // batchStationsBox
            // 
            batchStationsBox.Name = "batchStationsBox";
            batchStationsBox.Size = new Size(280, 25);
            batchStationsBox.TabIndex = 15;
            batchStationsBox.Text = "DCD,DPD,MLD,VPD,NPD,LSD,CSD,PBD";
            // 
            // labelBatchChannels
            // 
            labelBatchChannels.AutoSize = true;
            labelBatchChannels.Margin = new Padding(7, 7, 4, 0);
            labelBatchChannels.Name = "labelBatchChannels";
            labelBatchChannels.TabIndex = 16;
            labelBatchChannels.Text = "Каналы:";
            // 
            // batchChannelsBox
            // 
            batchChannelsBox.Name = "batchChannelsBox";
            batchChannelsBox.Size = new Size(70, 25);
            batchChannelsBox.TabIndex = 17;
            batchChannelsBox.Text = "HN?";
            // 
            // labelBatchOut
            // 
            labelBatchOut.AutoSize = true;
            labelBatchOut.Margin = new Padding(3, 7, 4, 0);
            labelBatchOut.Name = "labelBatchOut";
            labelBatchOut.TabIndex = 18;
            labelBatchOut.Text = "Папка:";
            // 
            // batchOutBox
            // 
            batchOutBox.Name = "batchOutBox";
            batchOutBox.Size = new Size(430, 25);
            batchOutBox.TabIndex = 19;
            // 
            // batchBrowseButton
            // 
            batchBrowseButton.AutoSize = true;
            batchBrowseButton.Name = "batchBrowseButton";
            batchBrowseButton.Size = new Size(75, 31);
            batchBrowseButton.TabIndex = 20;
            batchBrowseButton.Text = "Обзор…";
            batchBrowseButton.UseVisualStyleBackColor = true;
            batchBrowseButton.Click += batchBrowseButton_Click;
            // 
            // batchFindButton
            // 
            batchFindButton.AutoSize = true;
            batchFindButton.Name = "batchFindButton";
            batchFindButton.Size = new Size(120, 31);
            batchFindButton.TabIndex = 21;
            batchFindButton.Text = "Найти события";
            batchFindButton.UseVisualStyleBackColor = true;
            batchFindButton.Click += batchFindButton_Click;
            // 
            // batchRunButton
            // 
            batchRunButton.AutoSize = true;
            batchRunButton.Name = "batchRunButton";
            batchRunButton.Size = new Size(90, 31);
            batchRunButton.TabIndex = 22;
            batchRunButton.Text = "Скачать";
            batchRunButton.UseVisualStyleBackColor = true;
            batchRunButton.Click += batchRunButton_Click;
            // 
            // comparePage
            // 
            comparePage.Controls.Add(compareSplit);
            comparePage.Controls.Add(compareTop);
            comparePage.Location = new Point(4, 26);
            comparePage.Name = "comparePage";
            comparePage.Size = new Size(1076, 620);
            comparePage.TabIndex = 3;
            comparePage.Text = "2. Сравнение событий";
            comparePage.UseVisualStyleBackColor = true;
            // 
            // compareTop
            // 
            compareTop.AutoSize = true;
            compareTop.Controls.Add(compareFolderButton);
            compareTop.Controls.Add(compareFolderLabel);
            compareTop.Controls.Add(labelSite);
            compareTop.Controls.Add(siteBox);
            compareTop.Controls.Add(labelRefs);
            compareTop.Controls.Add(refsBox);
            compareTop.Controls.Add(labelSectors);
            compareTop.Controls.Add(sectorsBox);
            compareTop.Controls.Add(totalHorizontalBox);
            compareTop.Controls.Add(compareRunButton);
            compareTop.Controls.Add(compareCsvButton);
            compareTop.Dock = DockStyle.Top;
            compareTop.Location = new Point(0, 0);
            compareTop.Name = "compareTop";
            compareTop.Padding = new Padding(6);
            compareTop.Size = new Size(1076, 76);
            compareTop.TabIndex = 0;
            // 
            // compareFolderButton
            // 
            compareFolderButton.AutoSize = true;
            compareFolderButton.Location = new Point(9, 9);
            compareFolderButton.Name = "compareFolderButton";
            compareFolderButton.Size = new Size(140, 31);
            compareFolderButton.TabIndex = 0;
            compareFolderButton.Text = "Папка с событиями…";
            compareFolderButton.UseVisualStyleBackColor = true;
            compareFolderButton.Click += compareFolderButton_Click;
            // 
            // compareFolderLabel
            // 
            compareFolderLabel.AutoEllipsis = true;
            compareFolderLabel.Location = new Point(160, 16);
            compareFolderLabel.Margin = new Padding(8, 7, 8, 0);
            compareFolderLabel.Name = "compareFolderLabel";
            compareFolderLabel.Size = new Size(420, 17);
            compareFolderLabel.TabIndex = 1;
            // 
            // labelSite
            // 
            labelSite.AutoSize = true;
            labelSite.Location = new Point(9, 49);
            labelSite.Margin = new Padding(3, 7, 4, 0);
            labelSite.Name = "labelSite";
            labelSite.Size = new Size(68, 17);
            labelSite.TabIndex = 2;
            labelSite.Text = "Площадка:";
            // 
            // siteBox
            // 
            siteBox.Location = new Point(85, 45);
            siteBox.Name = "siteBox";
            siteBox.Size = new Size(55, 25);
            siteBox.TabIndex = 3;
            siteBox.Text = "DCD";
            // 
            // labelRefs
            // 
            labelRefs.AutoSize = true;
            labelRefs.Location = new Point(150, 49);
            labelRefs.Margin = new Padding(7, 7, 4, 0);
            labelRefs.Name = "labelRefs";
            labelRefs.Size = new Size(62, 17);
            labelRefs.TabIndex = 4;
            labelRefs.Text = "Опорные:";
            // 
            // refsBox
            // 
            refsBox.Location = new Point(219, 45);
            refsBox.Name = "refsBox";
            refsBox.Size = new Size(230, 25);
            refsBox.TabIndex = 5;
            refsBox.Text = "DPD,MLD,VPD,NPD,LSD,CSD,PBD";
            // 
            // labelSectors
            // 
            labelSectors.AutoSize = true;
            labelSectors.Location = new Point(459, 49);
            labelSectors.Margin = new Padding(7, 7, 4, 0);
            labelSectors.Name = "labelSectors";
            labelSectors.Size = new Size(61, 17);
            labelSectors.TabIndex = 6;
            labelSectors.Text = "Сектора:";
            // 
            // sectorsBox
            // 
            sectorsBox.Location = new Point(527, 45);
            sectorsBox.Name = "sectorsBox";
            sectorsBox.Size = new Size(220, 25);
            sectorsBox.TabIndex = 7;
            sectorsBox.Text = "N:335-30,NE:55-85,SE:110-170";
            // 
            // totalHorizontalBox
            // 
            totalHorizontalBox.AutoSize = true;
            totalHorizontalBox.Margin = new Padding(7, 7, 4, 0);
            totalHorizontalBox.Name = "totalHorizontalBox";
            totalHorizontalBox.Size = new Size(230, 21);
            totalHorizontalBox.TabIndex = 10;
            totalHorizontalBox.Text = "Полные горизонтальные амплитуды";
            totalHorizontalBox.UseVisualStyleBackColor = true;
            // 
            // compareRunButton
            // 
            compareRunButton.AutoSize = true;
            compareRunButton.Enabled = false;
            compareRunButton.Location = new Point(757, 42);
            compareRunButton.Name = "compareRunButton";
            compareRunButton.Size = new Size(81, 31);
            compareRunButton.TabIndex = 8;
            compareRunButton.Text = "Сравнить";
            compareRunButton.UseVisualStyleBackColor = true;
            compareRunButton.Click += compareRunButton_Click;
            // 
            // compareCsvButton
            // 
            compareCsvButton.AutoSize = true;
            compareCsvButton.Enabled = false;
            compareCsvButton.Location = new Point(844, 42);
            compareCsvButton.Name = "compareCsvButton";
            compareCsvButton.Size = new Size(110, 31);
            compareCsvButton.TabIndex = 9;
            compareCsvButton.Text = "Сохранить CSV";
            compareCsvButton.UseVisualStyleBackColor = true;
            compareCsvButton.Click += compareCsvButton_Click;
            // 
            // compareSplit
            // 
            compareSplit.Dock = DockStyle.Fill;
            compareSplit.Location = new Point(0, 76);
            compareSplit.Name = "compareSplit";
            // 
            // compareSplit.Panel1
            // 
            compareSplit.Panel1.Controls.Add(compareGrid);
            // 
            // compareSplit.Panel2
            // 
            compareSplit.Panel2.Controls.Add(comparePlot);
            compareSplit.Panel2.Controls.Add(compareText);
            compareSplit.Size = new Size(1076, 544);
            compareSplit.SplitterDistance = 440;
            compareSplit.TabIndex = 1;
            // 
            // compareGrid
            // 
            compareGrid.AllowUserToAddRows = false;
            compareGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            compareGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            compareGrid.Dock = DockStyle.Fill;
            compareGrid.Location = new Point(0, 0);
            compareGrid.Name = "compareGrid";
            compareGrid.ReadOnly = true;
            compareGrid.RowHeadersVisible = false;
            compareGrid.Size = new Size(440, 544);
            compareGrid.TabIndex = 0;
            // 
            // comparePlot
            // 
            comparePlot.Dock = DockStyle.Fill;
            comparePlot.Location = new Point(0, 0);
            comparePlot.Name = "comparePlot";
            comparePlot.Size = new Size(632, 244);
            comparePlot.TabIndex = 0;
            // 
            // compareText
            // 
            compareText.Dock = DockStyle.Bottom;
            compareText.Font = new Font("Consolas", 9F);
            compareText.Location = new Point(0, 244);
            compareText.Multiline = true;
            compareText.Name = "compareText";
            compareText.ReadOnly = true;
            compareText.ScrollBars = ScrollBars.Both;
            compareText.Size = new Size(632, 300);
            compareText.TabIndex = 1;
            compareText.WordWrap = false;
            // 
            // progressBar
            // 
            progressBar.Dock = DockStyle.Top;
            progressBar.Location = new Point(0, 0);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(1084, 9);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 2;
            progressBar.Visible = false;
            // 
            // logBox
            // 
            logBox.Dock = DockStyle.Fill;
            logBox.Location = new Point(0, 9);
            logBox.Multiline = true;
            logBox.Name = "logBox";
            logBox.ReadOnly = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.Size = new Size(994, 93);
            logBox.TabIndex = 0;
            // 
            // statusPanel
            // 
            statusPanel.Controls.Add(logBox);
            statusPanel.Controls.Add(cancelButton);
            statusPanel.Controls.Add(progressBar);
            statusPanel.Dock = DockStyle.Bottom;
            statusPanel.Location = new Point(0, 740);
            statusPanel.Name = "statusPanel";
            statusPanel.Size = new Size(1084, 111);
            statusPanel.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 851);
            Controls.Add(tabs);
            Controls.Add(statusPanel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EARFQUAKE: влияние площадки на сейсмическое воздействие";
            FormClosing += MainForm_FormClosing;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)durationBox).EndInit();
            tabs.ResumeLayout(false);
            downloadPage.ResumeLayout(false);
            downloadPage.PerformLayout();
            downloadTop.ResumeLayout(false);
            downloadTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)batchLatBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)batchLonBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)batchYearFromBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)batchYearToBox).EndInit();
            statusPanel.ResumeLayout(false);
            statusPanel.PerformLayout();
            snrPage.ResumeLayout(false);
            snrSplit.Panel1.ResumeLayout(false);
            snrSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)snrSplit).EndInit();
            snrSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)snrGrid).EndInit();
            comparePage.ResumeLayout(false);
            comparePage.PerformLayout();
            compareSplit.Panel1.ResumeLayout(false);
            compareSplit.Panel2.ResumeLayout(false);
            compareSplit.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)compareSplit).EndInit();
            compareSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)compareGrid).EndInit();
            compareTop.ResumeLayout(false);
            compareTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel topPanel;
        private System.Windows.Forms.Label labelSource;
        private System.Windows.Forms.ComboBox sourceBox;
        private System.Windows.Forms.Label labelNetwork;
        private System.Windows.Forms.TextBox networkBox;
        private System.Windows.Forms.Label labelChannels;
        private System.Windows.Forms.TextBox channelsBox;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.DateTimePicker timePicker;
        private System.Windows.Forms.Label labelDuration;
        private System.Windows.Forms.NumericUpDown durationBox;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label localPathLabel;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage snrPage;
        private System.Windows.Forms.SplitContainer snrSplit;
        private System.Windows.Forms.DataGridView snrGrid;
        private System.Windows.Forms.Label snrInfoLabel;
        private ScottPlot.WinForms.FormsPlot snrPlot;
        private ScottPlot.WinForms.FormsPlot waveformPlot;
        private System.Windows.Forms.Label snrSummaryLabel;
        private System.Windows.Forms.TabPage comparePage;
        private System.Windows.Forms.SplitContainer compareSplit;
        private System.Windows.Forms.DataGridView compareGrid;
        private ScottPlot.WinForms.FormsPlot comparePlot;
        private System.Windows.Forms.TextBox compareText;
        private System.Windows.Forms.FlowLayoutPanel compareTop;
        private System.Windows.Forms.Button compareFolderButton;
        private System.Windows.Forms.Label compareFolderLabel;
        private System.Windows.Forms.Label labelSite;
        private System.Windows.Forms.TextBox siteBox;
        private System.Windows.Forms.Label labelRefs;
        private System.Windows.Forms.TextBox refsBox;
        private System.Windows.Forms.Label labelSectors;
        private System.Windows.Forms.TextBox sectorsBox;
        private System.Windows.Forms.Button compareRunButton;
        private System.Windows.Forms.Button compareCsvButton;
        private System.Windows.Forms.CheckBox totalHorizontalBox;
        private System.Windows.Forms.TabPage downloadPage;
        private System.Windows.Forms.Label downloadHintLabel;
        private System.Windows.Forms.FlowLayoutPanel downloadTop;
        private System.Windows.Forms.Label labelLat;
        private System.Windows.Forms.NumericUpDown batchLatBox;
        private System.Windows.Forms.Label labelLon;
        private System.Windows.Forms.NumericUpDown batchLonBox;
        private System.Windows.Forms.Label labelRings;
        private System.Windows.Forms.TextBox batchRingsBox;
        private System.Windows.Forms.Label labelYears;
        private System.Windows.Forms.NumericUpDown batchYearFromBox;
        private System.Windows.Forms.Label labelYearsDash;
        private System.Windows.Forms.NumericUpDown batchYearToBox;
        private System.Windows.Forms.Label labelBatchSource;
        private System.Windows.Forms.ComboBox batchSourceBox;
        private System.Windows.Forms.Label labelBatchNetwork;
        private System.Windows.Forms.TextBox batchNetworkBox;
        private System.Windows.Forms.Label labelBatchStations;
        private System.Windows.Forms.TextBox batchStationsBox;
        private System.Windows.Forms.Label labelBatchChannels;
        private System.Windows.Forms.TextBox batchChannelsBox;
        private System.Windows.Forms.Label labelBatchOut;
        private System.Windows.Forms.TextBox batchOutBox;
        private System.Windows.Forms.Button batchBrowseButton;
        private System.Windows.Forms.Button batchFindButton;
        private System.Windows.Forms.Button batchRunButton;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox logBox;
    }
}