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
            plotPage = new TabPage();
            plot = new ScottPlot.WinForms.FormsPlot();
            plotTop = new FlowLayoutPanel();
            labelFeature = new Label();
            featureBox = new ComboBox();
            labelChannel = new Label();
            channelBox = new ComboBox();
            gridPage = new TabPage();
            grid = new DataGridView();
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
            progressBar = new ProgressBar();
            logBox = new TextBox();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)durationBox).BeginInit();
            tabs.SuspendLayout();
            plotPage.SuspendLayout();
            plotTop.SuspendLayout();
            gridPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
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
            topPanel.Controls.Add(cancelButton);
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
            runButton.Text = "Вычислить";
            runButton.UseVisualStyleBackColor = true;
            runButton.Click += runButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.AutoSize = true;
            cancelButton.Enabled = false;
            cancelButton.Location = new Point(614, 43);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(67, 31);
            cancelButton.TabIndex = 11;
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
            tabs.Controls.Add(plotPage);
            tabs.Controls.Add(gridPage);
            tabs.Controls.Add(snrPage);
            tabs.Controls.Add(comparePage);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 90);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1084, 650);
            tabs.TabIndex = 1;
            // 
            // plotPage
            // 
            plotPage.Controls.Add(plot);
            plotPage.Controls.Add(plotTop);
            plotPage.Location = new Point(4, 26);
            plotPage.Name = "plotPage";
            plotPage.Size = new Size(1076, 620);
            plotPage.TabIndex = 0;
            plotPage.Text = "Графики";
            plotPage.UseVisualStyleBackColor = true;
            // 
            // plot
            // 
            plot.Dock = DockStyle.Fill;
            plot.Location = new Point(0, 41);
            plot.Name = "plot";
            plot.Size = new Size(1076, 579);
            plot.TabIndex = 1;
            // 
            // plotTop
            // 
            plotTop.AutoSize = true;
            plotTop.Controls.Add(labelFeature);
            plotTop.Controls.Add(featureBox);
            plotTop.Controls.Add(labelChannel);
            plotTop.Controls.Add(channelBox);
            plotTop.Dock = DockStyle.Top;
            plotTop.Location = new Point(0, 0);
            plotTop.Name = "plotTop";
            plotTop.Padding = new Padding(4, 5, 4, 5);
            plotTop.Size = new Size(1076, 41);
            plotTop.TabIndex = 0;
            // 
            // labelFeature
            // 
            labelFeature.AutoSize = true;
            labelFeature.Location = new Point(4, 12);
            labelFeature.Margin = new Padding(0, 7, 4, 0);
            labelFeature.Name = "labelFeature";
            labelFeature.Size = new Size(61, 17);
            labelFeature.TabIndex = 0;
            labelFeature.Text = "Признак:";
            // 
            // featureBox
            // 
            featureBox.DropDownStyle = ComboBoxStyle.DropDownList;
            featureBox.FormattingEnabled = true;
            featureBox.Location = new Point(72, 8);
            featureBox.Name = "featureBox";
            featureBox.Size = new Size(190, 25);
            featureBox.TabIndex = 1;
            featureBox.SelectedIndexChanged += featureBox_SelectedIndexChanged;
            featureBox.Format += featureBox_Format;
            // 
            // labelChannel
            // 
            labelChannel.AutoSize = true;
            labelChannel.Location = new Point(277, 12);
            labelChannel.Margin = new Padding(12, 7, 4, 0);
            labelChannel.Name = "labelChannel";
            labelChannel.Size = new Size(84, 17);
            labelChannel.TabIndex = 2;
            labelChannel.Text = "Компонента:";
            // 
            // channelBox
            // 
            channelBox.DropDownStyle = ComboBoxStyle.DropDownList;
            channelBox.FormattingEnabled = true;
            channelBox.Items.AddRange(new object[] { "Все" });
            channelBox.Location = new Point(368, 8);
            channelBox.Name = "channelBox";
            channelBox.Size = new Size(90, 25);
            channelBox.TabIndex = 3;
            channelBox.SelectedIndexChanged += channelBox_SelectedIndexChanged;
            // 
            // gridPage
            // 
            gridPage.Controls.Add(grid);
            gridPage.Location = new Point(4, 26);
            gridPage.Name = "gridPage";
            gridPage.Size = new Size(1076, 620);
            gridPage.TabIndex = 1;
            gridPage.Text = "Данные";
            gridPage.UseVisualStyleBackColor = true;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(0, 0);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.Size = new Size(1076, 620);
            grid.TabIndex = 0;
            // 
            // snrPage
            // 
            snrPage.Controls.Add(snrSplit);
            snrPage.Location = new Point(4, 26);
            snrPage.Name = "snrPage";
            snrPage.Size = new Size(1076, 620);
            snrPage.TabIndex = 2;
            snrPage.Text = "Шум и сигнал";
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
            // comparePage
            // 
            comparePage.Controls.Add(compareSplit);
            comparePage.Controls.Add(compareTop);
            comparePage.Location = new Point(4, 26);
            comparePage.Name = "comparePage";
            comparePage.Size = new Size(1076, 620);
            comparePage.TabIndex = 3;
            comparePage.Text = "Сравнение событий";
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
            sectorsBox.Text = "N:335-30,NE:55-85,SE:115-150";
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
            progressBar.Dock = DockStyle.Bottom;
            progressBar.Location = new Point(0, 740);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(1084, 9);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 2;
            progressBar.Visible = false;
            // 
            // logBox
            // 
            logBox.Dock = DockStyle.Bottom;
            logBox.Location = new Point(0, 749);
            logBox.Multiline = true;
            logBox.Name = "logBox";
            logBox.ReadOnly = true;
            logBox.ScrollBars = ScrollBars.Vertical;
            logBox.Size = new Size(1084, 102);
            logBox.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 851);
            Controls.Add(tabs);
            Controls.Add(topPanel);
            Controls.Add(progressBar);
            Controls.Add(logBox);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спектральный анализ землетрясений";
            FormClosing += MainForm_FormClosing;
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)durationBox).EndInit();
            tabs.ResumeLayout(false);
            plotPage.ResumeLayout(false);
            plotPage.PerformLayout();
            plotTop.ResumeLayout(false);
            plotTop.PerformLayout();
            gridPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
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
        private System.Windows.Forms.TabPage plotPage;
        private ScottPlot.WinForms.FormsPlot plot;
        private System.Windows.Forms.FlowLayoutPanel plotTop;
        private System.Windows.Forms.Label labelFeature;
        private System.Windows.Forms.ComboBox featureBox;
        private System.Windows.Forms.Label labelChannel;
        private System.Windows.Forms.ComboBox channelBox;
        private System.Windows.Forms.TabPage gridPage;
        private System.Windows.Forms.DataGridView grid;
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
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox logBox;
    }
}