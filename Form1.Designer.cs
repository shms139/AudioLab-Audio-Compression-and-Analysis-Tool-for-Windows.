namespace AudioLab
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ── الحاويات الرئيسية ──
            this.mainPanel = new System.Windows.Forms.Panel();
            this.topPanel = new System.Windows.Forms.Panel();
            this.middlePanel = new System.Windows.Forms.Panel();
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.performancePanel = new System.Windows.Forms.Panel();
            this.bottomPanel = new System.Windows.Forms.Panel();

            // ── شريط العنوان ──
            this.lblTitle = new System.Windows.Forms.Label();

            // ── أزرار شريط الأدوات ──
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnDecompress = new System.Windows.Forms.Button();

            // ── منطقة السحب والإفلات والمشغل ──
            this.dropPanel = new System.Windows.Forms.Panel();
            this.lblDrop = new System.Windows.Forms.Label();
            this.lblDropIcon = new System.Windows.Forms.Label();
            this.playerPanel = new System.Windows.Forms.Panel();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.trackBarAudio = new System.Windows.Forms.TrackBar();
            this.lblCurrentTime = new System.Windows.Forms.Label();
            this.lblTotalTime = new System.Windows.Forms.Label();
            this.timerPlayer = new System.Windows.Forms.Timer(this.components);

            // ── خصائص الملف ──
            this.infoPanel = new System.Windows.Forms.Panel();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.lblFileName = new System.Windows.Forms.Label();
            this.lblFileSize = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblSampleRate = new System.Windows.Forms.Label();
            this.lblChannels = new System.Windows.Forms.Label();
            this.lblBitRate = new System.Windows.Forms.Label();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.lblFileNameVal = new System.Windows.Forms.Label();
            this.lblFileSizeVal = new System.Windows.Forms.Label();
            this.lblDurationVal = new System.Windows.Forms.Label();
            this.lblSampleRateVal = new System.Windows.Forms.Label();
            this.lblChannelsVal = new System.Windows.Forms.Label();
            this.lblBitRateVal = new System.Windows.Forms.Label();
            this.lblEncodingVal = new System.Windows.Forms.Label();

            // ── إعدادات الضغط ──
            this.lblSettingsTitle = new System.Windows.Forms.Label();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblLevels = new System.Windows.Forms.Label();
            this.numLevels = new System.Windows.Forms.NumericUpDown();
            this.lblSampleRateSetting = new System.Windows.Forms.Label();
            this.numSampleRate = new System.Windows.Forms.NumericUpDown();
            this.lblDeltaStep = new System.Windows.Forms.Label();
            this.numDeltaStep = new System.Windows.Forms.NumericUpDown();
            this.lblStepUp = new System.Windows.Forms.Label();
            this.numStepUp = new System.Windows.Forms.NumericUpDown();
            this.lblStepDown = new System.Windows.Forms.Label();
            this.numStepDown = new System.Windows.Forms.NumericUpDown();

            // ── الأداء ──
            this.lblPerformanceTitle = new System.Windows.Forms.Label();
            this.lblProgressText = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgressPercent = new System.Windows.Forms.Label();
            this.chartCompression = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSpeed = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblChartComp = new System.Windows.Forms.Label();
            this.lblChartSpeed = new System.Windows.Forms.Label();

            // ── أزرار العمليات ──
            this.btnCompress = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();

            // ── Suspend ──
            this.SuspendLayout();

            // ════════════════════════════════════════
            // إعداد النافذة الرئيسية
            // ════════════════════════════════════════
            this.Text = "AudioLab - ضغط الملفات الصوتية";
            this.Size = new System.Drawing.Size(1000, 780);
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9f);

            // ════════════════════════════════════════
            // mainPanel - يملأ النافذة كاملة
            // ════════════════════════════════════════
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.mainPanel.Padding = new System.Windows.Forms.Padding(10);

            // ════════════════════════════════════════
            // topPanel - شريط العنوان والأزرار العلوية
            // ════════════════════════════════════════
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 50;
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.topPanel.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            this.lblTitle.Text = "🎵 AudioLab";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(10, 12);

            this.btnOpen.Text = "📂 فتح ملف";
            this.btnOpen.Size = new System.Drawing.Size(110, 34);
            this.btnOpen.Location = new System.Drawing.Point(800, 8);
            StyleButton(this.btnOpen, System.Drawing.Color.FromArgb(0, 122, 204));

            this.btnDecompress.Text = "📤 فك ضغط";
            this.btnDecompress.Size = new System.Drawing.Size(110, 34);
            this.btnDecompress.Location = new System.Drawing.Point(680, 8);
            StyleButton(this.btnDecompress, System.Drawing.Color.FromArgb(70, 70, 70));

            this.topPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblTitle, this.btnOpen, this.btnDecompress });

            // ════════════════════════════════════════
            // middlePanel - منطقة السحب + خصائص الملف
            // ════════════════════════════════════════
            this.middlePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.middlePanel.Height = 220;
            this.middlePanel.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.middlePanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);

            // ── dropPanel ──
            this.dropPanel.Size = new System.Drawing.Size(430, 190);
            this.dropPanel.Location = new System.Drawing.Point(10, 8);
            this.dropPanel.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.dropPanel.AllowDrop = true;
            this.dropPanel.Cursor = System.Windows.Forms.Cursors.Hand;

            this.lblDropIcon.Text = "🎵";
            this.lblDropIcon.Font = new System.Drawing.Font("Segoe UI", 28f);
            this.lblDropIcon.AutoSize = false;
            this.lblDropIcon.Size = new System.Drawing.Size(430, 60);
            this.lblDropIcon.Location = new System.Drawing.Point(0, 40);
            this.lblDropIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDropIcon.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);

            this.lblDrop.Text = "اسحب ملف صوتي هنا أو انقر لفتح";
            this.lblDrop.AutoSize = false;
            this.lblDrop.Size = new System.Drawing.Size(430, 30);
            this.lblDrop.Location = new System.Drawing.Point(0, 105);
            this.lblDrop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDrop.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            // ── playerPanel (داخل dropPanel) ──
            this.playerPanel.Size = new System.Drawing.Size(430, 45);
            this.playerPanel.Location = new System.Drawing.Point(0, 145);
            this.playerPanel.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.playerPanel.Visible = false;

            this.btnPlay.Text = "▶";
            this.btnPlay.Size = new System.Drawing.Size(35, 35);
            this.btnPlay.Location = new System.Drawing.Point(5, 5);
            StyleButton(this.btnPlay, System.Drawing.Color.FromArgb(0, 173, 239));

            this.btnStop.Text = "■";
            this.btnStop.Size = new System.Drawing.Size(35, 35);
            this.btnStop.Location = new System.Drawing.Point(45, 5);
            StyleButton(this.btnStop, System.Drawing.Color.FromArgb(70, 70, 70));

            this.lblCurrentTime.Text = "00:00";
            this.lblCurrentTime.Size = new System.Drawing.Size(45, 35);
            this.lblCurrentTime.Location = new System.Drawing.Point(85, 5);
            this.lblCurrentTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCurrentTime.ForeColor = System.Drawing.Color.White;

            this.trackBarAudio.Size = new System.Drawing.Size(200, 35);
            this.trackBarAudio.Location = new System.Drawing.Point(130, 5);
            this.trackBarAudio.Minimum = 0;
            this.trackBarAudio.Maximum = 100;
            this.trackBarAudio.TickFrequency = 10;
            this.trackBarAudio.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);

            this.lblTotalTime.Text = "00:00";
            this.lblTotalTime.Size = new System.Drawing.Size(45, 35);
            this.lblTotalTime.Location = new System.Drawing.Point(335, 5);
            this.lblTotalTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalTime.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.timerPlayer.Interval = 500;

            this.playerPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.btnPlay, this.btnStop, this.lblCurrentTime, this.trackBarAudio, this.lblTotalTime });

            this.dropPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblDropIcon, this.lblDrop, this.playerPanel });

            // ── infoPanel ──
            this.infoPanel.Size = new System.Drawing.Size(520, 190);
            this.infoPanel.Location = new System.Drawing.Point(455, 8);
            this.infoPanel.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            this.infoPanel.Padding = new System.Windows.Forms.Padding(10);

            this.lblInfoTitle.Text = "📊 خصائص الملف";
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblInfoTitle.AutoSize = false;
            this.lblInfoTitle.Size = new System.Drawing.Size(500, 25);
            this.lblInfoTitle.Location = new System.Drawing.Point(10, 8);

            // Labels الخصائص - العناوين
            string[] propLabels = { "الاسم:", "الحجم:", "المدة:", "معدل العينات:", "القنوات:", "معدل البت:", "الترميز:" };
            System.Windows.Forms.Label[] propTitles = {
                lblFileName, lblFileSize, lblDuration,
                lblSampleRate, lblChannels, lblBitRate, lblEncoding };
            System.Windows.Forms.Label[] propValues = {
                lblFileNameVal, lblFileSizeVal, lblDurationVal,
                lblSampleRateVal, lblChannelsVal, lblBitRateVal, lblEncodingVal };

            for (int i = 0; i < propLabels.Length; i++)
            {
                propTitles[i].Text = propLabels[i];
                propTitles[i].Size = new System.Drawing.Size(100, 20);
                propTitles[i].Location = new System.Drawing.Point(10, 38 + i * 22);
                propTitles[i].ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);
                propTitles[i].AutoSize = false;

                propValues[i].Text = "---";
                propValues[i].Size = new System.Drawing.Size(390, 20);
                propValues[i].Location = new System.Drawing.Point(115, 38 + i * 22);
                propValues[i].ForeColor = System.Drawing.Color.White;
                propValues[i].AutoSize = false;

                this.infoPanel.Controls.Add(propTitles[i]);
                this.infoPanel.Controls.Add(propValues[i]);
            }

            this.infoPanel.Controls.Add(this.lblInfoTitle);
            this.middlePanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.dropPanel, this.infoPanel });

            // ════════════════════════════════════════
            // settingsPanel - إعدادات الضغط
            // ════════════════════════════════════════
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.settingsPanel.Height = 110;
            this.settingsPanel.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
            this.settingsPanel.Padding = new System.Windows.Forms.Padding(10);

            this.lblSettingsTitle.Text = "⚙️ إعدادات الضغط";
            this.lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblSettingsTitle.AutoSize = true;
            this.lblSettingsTitle.Location = new System.Drawing.Point(10, 8);

            // الخوارزمية
            this.lblAlgorithm.Text = "الخوارزمية:";
            this.lblAlgorithm.AutoSize = true;
            this.lblAlgorithm.Location = new System.Drawing.Point(10, 38);
            this.lblAlgorithm.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.cmbAlgorithm.Size = new System.Drawing.Size(200, 28);
            this.cmbAlgorithm.Location = new System.Drawing.Point(90, 35);
            this.cmbAlgorithm.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.cmbAlgorithm.ForeColor = System.Drawing.Color.White;
            this.cmbAlgorithm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.Items.AddRange(new object[]
            { "Nonlinear Quantization", "Delta Modulation", "Adaptive Delta Modulation" });
            this.cmbAlgorithm.SelectedIndex = 0;

            // مستويات التكميم
            this.lblLevels.Text = "المستويات:";
            this.lblLevels.AutoSize = true;
            this.lblLevels.Location = new System.Drawing.Point(310, 38);
            this.lblLevels.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.numLevels.Size = new System.Drawing.Size(80, 28);
            this.numLevels.Location = new System.Drawing.Point(390, 35);
            this.numLevels.Minimum = 2;
            this.numLevels.Maximum = 65536;
            this.numLevels.Value = 256;
            StyleNumeric(this.numLevels);

            // معدل العينات
            this.lblSampleRateSetting.Text = "معدل العينات:";
            this.lblSampleRateSetting.AutoSize = true;
            this.lblSampleRateSetting.Location = new System.Drawing.Point(490, 38);
            this.lblSampleRateSetting.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.numSampleRate.Size = new System.Drawing.Size(90, 28);
            this.numSampleRate.Location = new System.Drawing.Point(590, 35);
            this.numSampleRate.Minimum = 8000;
            this.numSampleRate.Maximum = 192000;
            this.numSampleRate.Value = 44100;
            this.numSampleRate.Increment = 100;
            StyleNumeric(this.numSampleRate);

            // خطوة دلتا
            this.lblDeltaStep.Text = "خطوة دلتا:";
            this.lblDeltaStep.AutoSize = true;
            this.lblDeltaStep.Location = new System.Drawing.Point(10, 72);
            this.lblDeltaStep.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.numDeltaStep.Size = new System.Drawing.Size(80, 28);
            this.numDeltaStep.Location = new System.Drawing.Point(90, 69);
            this.numDeltaStep.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });  // 0.001
            this.numDeltaStep.Maximum = new decimal(new int[] { 5, 0, 0, 65536 });   // 0.5
            this.numDeltaStep.Value = new decimal(new int[] { 1, 0, 0, 65536 });   // 0.01
            this.numDeltaStep.DecimalPlaces = 3;
            this.numDeltaStep.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            StyleNumeric(this.numDeltaStep);

            // Step Up
            this.lblStepUp.Text = "Step Up:";
            this.lblStepUp.AutoSize = true;
            this.lblStepUp.Location = new System.Drawing.Point(190, 72);
            this.lblStepUp.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.numStepUp.Size = new System.Drawing.Size(80, 28);
            this.numStepUp.Location = new System.Drawing.Point(260, 69);
            this.numStepUp.Minimum = new decimal(new int[] { 11, 0, 0, 65536 }); // 1.1
            this.numStepUp.Maximum = 5;
            this.numStepUp.Value = new decimal(new int[] { 15, 0, 0, 65536 }); // 1.5
            this.numStepUp.DecimalPlaces = 2;
            this.numStepUp.Increment = new decimal(new int[] { 1, 0, 0, 65536 });  // 0.1
            StyleNumeric(this.numStepUp);

            // Step Down
            this.lblStepDown.Text = "Step Down:";
            this.lblStepDown.AutoSize = true;
            this.lblStepDown.Location = new System.Drawing.Point(360, 72);
            this.lblStepDown.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.numStepDown.Size = new System.Drawing.Size(80, 28);
            this.numStepDown.Location = new System.Drawing.Point(450, 69);
            this.numStepDown.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });  // 0.1
            this.numStepDown.Maximum = new decimal(new int[] { 9, 0, 0, 65536 });  // 0.9
            this.numStepDown.Value = new decimal(new int[] { 5, 0, 0, 65536 });  // 0.5
            this.numStepDown.DecimalPlaces = 2;
            this.numStepDown.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            StyleNumeric(this.numStepDown);

            this.settingsPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblSettingsTitle,
                this.lblAlgorithm,    this.cmbAlgorithm,
                this.lblLevels,       this.numLevels,
                this.lblSampleRateSetting, this.numSampleRate,
                this.lblDeltaStep,    this.numDeltaStep,
                this.lblStepUp,       this.numStepUp,
                this.lblStepDown,     this.numStepDown
            });

            // ════════════════════════════════════════
            // performancePanel - الأداء والرسوم البيانية
            // ════════════════════════════════════════
            this.performancePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.performancePanel.Height = 220;
            this.performancePanel.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.performancePanel.Padding = new System.Windows.Forms.Padding(10);

            this.lblPerformanceTitle.Text = "📈 مراقبة الأداء";
            this.lblPerformanceTitle.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.lblPerformanceTitle.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblPerformanceTitle.AutoSize = true;
            this.lblPerformanceTitle.Location = new System.Drawing.Point(10, 8);

            this.lblProgressText.Text = "التقدم:";
            this.lblProgressText.AutoSize = true;
            this.lblProgressText.Location = new System.Drawing.Point(10, 35);
            this.lblProgressText.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.progressBar.Size = new System.Drawing.Size(820, 22);
            this.progressBar.Location = new System.Drawing.Point(60, 33);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.progressBar.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.progressBar.Maximum = 100;

            this.lblProgressPercent.Text = "0%";
            this.lblProgressPercent.AutoSize = true;
            this.lblProgressPercent.Location = new System.Drawing.Point(888, 35);
            this.lblProgressPercent.ForeColor = System.Drawing.Color.White;

            // Chart - نسبة الضغط
            this.lblChartComp.Text = "نسبة الضغط %";
            this.lblChartComp.AutoSize = true;
            this.lblChartComp.Location = new System.Drawing.Point(10, 62);
            this.lblChartComp.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.chartCompression.Size = new System.Drawing.Size(460, 145);
            this.chartCompression.Location = new System.Drawing.Point(10, 80);
            this.chartCompression.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            SetupChart(this.chartCompression, "نسبة الضغط", System.Drawing.Color.FromArgb(0, 173, 239));

            // Chart - سرعة المعالجة
            this.lblChartSpeed.Text = "سرعة المعالجة (عينة/ثانية)";
            this.lblChartSpeed.AutoSize = true;
            this.lblChartSpeed.Location = new System.Drawing.Point(490, 62);
            this.lblChartSpeed.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.chartSpeed.Size = new System.Drawing.Size(460, 145);
            this.chartSpeed.Location = new System.Drawing.Point(490, 80);
            this.chartSpeed.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            SetupChart(this.chartSpeed, "سرعة المعالجة", System.Drawing.Color.FromArgb(0, 220, 100));

            this.performancePanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblPerformanceTitle,
                this.lblProgressText, this.progressBar, this.lblProgressPercent,
                this.lblChartComp,    this.chartCompression,
                this.lblChartSpeed,   this.chartSpeed
            });

            // ════════════════════════════════════════
            // bottomPanel - أزرار العمليات
            // ════════════════════════════════════════
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Height = 60;
            this.bottomPanel.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(10);

            this.btnCompress.Text = "🗜️ ضغط";
            this.btnCompress.Size = new System.Drawing.Size(130, 38);
            this.btnCompress.Location = new System.Drawing.Point(10, 11);
            StyleButton(this.btnCompress, System.Drawing.Color.FromArgb(0, 122, 204));

            this.btnCancel.Text = "❌ إلغاء";
            this.btnCancel.Size = new System.Drawing.Size(110, 38);
            this.btnCancel.Location = new System.Drawing.Point(150, 11);
            this.btnCancel.Enabled = false;
            StyleButton(this.btnCancel, System.Drawing.Color.FromArgb(180, 50, 50));

            this.btnReset.Text = "🔄 إعادة ضبط";
            this.btnReset.Size = new System.Drawing.Size(120, 38);
            this.btnReset.Location = new System.Drawing.Point(270, 11);
            StyleButton(this.btnReset, System.Drawing.Color.FromArgb(70, 70, 70));

            this.btnSave.Text = "💾 حفظ";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Location = new System.Drawing.Point(400, 11);
            this.btnSave.Enabled = false;
            StyleButton(this.btnSave, System.Drawing.Color.FromArgb(0, 150, 100));

            this.btnReport.Text = "📋 تقرير";
            this.btnReport.Size = new System.Drawing.Size(110, 38);
            this.btnReport.Location = new System.Drawing.Point(520, 11);
            this.btnReport.Enabled = false;
            StyleButton(this.btnReport, System.Drawing.Color.FromArgb(100, 60, 180));

            this.bottomPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnCompress, this.btnCancel, this.btnReset,
                this.btnSave, this.btnReport
            });

            // ════════════════════════════════════════
            // إضافة كل شيء للنافذة
            // ════════════════════════════════════════
            this.mainPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.topPanel,
                this.middlePanel,
                this.settingsPanel,
                this.performancePanel
            });

            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.bottomPanel);

            this.ResumeLayout(false);
        }

        // ─── دوال مساعدة للتصميم ───
        private void StyleButton(System.Windows.Forms.Button btn, System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new System.Drawing.Font("Segoe UI", 9f);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        private void StyleNumeric(System.Windows.Forms.NumericUpDown num)
        {
            num.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            num.ForeColor = System.Drawing.Color.White;
            num.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        }

        private void SetupChart(System.Windows.Forms.DataVisualization.Charting.Chart chart,
                                 string seriesName, System.Drawing.Color color)
        {
            chart.ChartAreas.Clear();
            chart.Series.Clear();

            var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            area.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            area.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);
            area.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);
            area.AxisX.LineColor = System.Drawing.Color.FromArgb(70, 70, 70);
            area.AxisY.LineColor = System.Drawing.Color.FromArgb(70, 70, 70);
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(50, 50, 50);
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(50, 50, 50);
            chart.ChartAreas.Add(area);

            var series = new System.Windows.Forms.DataVisualization.Charting.Series(seriesName);
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series.Color = color;
            series.BorderWidth = 2;
            chart.Series.Add(series);

            chart.Legends.Clear();
            chart.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
        }

        // ─── تعريف المتغيرات ───
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel middlePanel;
        private System.Windows.Forms.Panel settingsPanel;
        private System.Windows.Forms.Panel performancePanel;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Panel dropPanel;
        private System.Windows.Forms.Panel playerPanel;
        private System.Windows.Forms.Panel infoPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDrop;
        private System.Windows.Forms.Label lblDropIcon;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblSampleRate;
        private System.Windows.Forms.Label lblChannels;
        private System.Windows.Forms.Label lblBitRate;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.Label lblFileNameVal;
        private System.Windows.Forms.Label lblFileSizeVal;
        private System.Windows.Forms.Label lblDurationVal;
        private System.Windows.Forms.Label lblSampleRateVal;
        private System.Windows.Forms.Label lblChannelsVal;
        private System.Windows.Forms.Label lblBitRateVal;
        private System.Windows.Forms.Label lblEncodingVal;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.Label lblLevels;
        private System.Windows.Forms.Label lblSampleRateSetting;
        private System.Windows.Forms.Label lblDeltaStep;
        private System.Windows.Forms.Label lblStepUp;
        private System.Windows.Forms.Label lblStepDown;
        private System.Windows.Forms.Label lblPerformanceTitle;
        private System.Windows.Forms.Label lblProgressText;
        private System.Windows.Forms.Label lblProgressPercent;
        private System.Windows.Forms.Label lblChartComp;
        private System.Windows.Forms.Label lblChartSpeed;
        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.Label lblTotalTime;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnDecompress;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnCompress;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.NumericUpDown numLevels;
        private System.Windows.Forms.NumericUpDown numSampleRate;
        private System.Windows.Forms.NumericUpDown numDeltaStep;
        private System.Windows.Forms.NumericUpDown numStepUp;
        private System.Windows.Forms.NumericUpDown numStepDown;
        private System.Windows.Forms.TrackBar trackBarAudio;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Timer timerPlayer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCompression;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSpeed;
    }
}