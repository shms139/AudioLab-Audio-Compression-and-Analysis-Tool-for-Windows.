using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AudioLab.Algorithms;
using AudioLab.Audio;

namespace AudioLab
{
    public partial class Form1 : Form
    {
        // ─── المتغيرات الرئيسية ───
        private AudioFileInfo _currentFile;
        private AudioProcessor _audioProcessor;
        private AudioExporter _audioExporter;
        private byte[] _compressedData;
        private float[] _decompressedSamples;
        private CompressionResult _lastResult;
        private CancellationTokenSource _cts;

        // قائمة الخوارزميات
        private readonly List<ICompressionAlgorithm> _algorithms;

        public Form1()
        {
            InitializeComponent();

            _audioProcessor = new AudioProcessor();
            _audioExporter = new AudioExporter();

            // تسجيل الخوارزميات
            _algorithms = new List<ICompressionAlgorithm>
            {
                new NonlinearQuantization(),
                new DeltaModulation(),
                new AdaptiveDeltaModulation()
            };

            RegisterEvents();
            UpdateSettingsVisibility();
        }

        // ════════════════════════════════════════
        // تسجيل الأحداث
        // ════════════════════════════════════════
        private void RegisterEvents()
        {
            // أزرار
            this.btnOpen.Click += BtnOpen_Click;
            this.btnCompress.Click += BtnCompress_Click;
            this.btnCancel.Click += BtnCancel_Click;
            this.btnReset.Click += BtnReset_Click;
            this.btnSave.Click += BtnSave_Click;
            this.btnReport.Click += BtnReport_Click;
            this.btnDecompress.Click += BtnDecompress_Click;
            this.btnPlay.Click += BtnPlay_Click;
            this.btnStop.Click += BtnStop_Click;

            // السحب والإفلات
            this.dropPanel.DragEnter += DropPanel_DragEnter;
            this.dropPanel.DragDrop += DropPanel_DragDrop;
            this.dropPanel.Click += (s, e) => BtnOpen_Click(s, e);

            // تغيير الخوارزمية
            this.cmbAlgorithm.SelectedIndexChanged += (s, e) => UpdateSettingsVisibility();

            // Timer المشغل
            this.timerPlayer.Tick += TimerPlayer_Tick;

            // TrackBar
            this.trackBarAudio.Scroll += TrackBarAudio_Scroll;
        }

        // ════════════════════════════════════════
        // فتح الملف
        // ════════════════════════════════════════
        private void BtnOpen_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "اختر ملف صوتي";
                dlg.Filter = "ملفات صوتية|*.wav;*.mp3;*.aiff;*.aac|كل الملفات|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                    LoadAudioFile(dlg.FileName);
            }
        }

        private void LoadAudioFile(string filePath)
        {
            try
            {
                _currentFile = _audioProcessor.LoadAudio(filePath);
                DisplayFileInfo(_currentFile);
                playerPanel.Visible = true;
                lblDrop.Text = _currentFile.FileName;
                lblDropIcon.Text = "🎵";

                // تحديث معدل العينات في الإعدادات
                numSampleRate.Value = _currentFile.SampleRate;

                // تفعيل زر الضغط
                // هير 
                _compressedData = null;
                _decompressedSamples = null;
                // هير 
                btnCompress.Enabled = true;
                btnSave.Enabled = false;
                btnReport.Enabled = false;

                // مسح الرسوم البيانية
                ClearCharts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الملف:\n{ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ════════════════════════════════════════
        // عرض خصائص الملف
        // ════════════════════════════════════════
        private void DisplayFileInfo(AudioFileInfo info)
        {
            lblFileNameVal.Text = info.FileName;
            lblFileSizeVal.Text = info.FileSizeFormatted;
            lblDurationVal.Text = info.DurationFormatted;
            lblSampleRateVal.Text = $"{info.SampleRate:N0} Hz";
            lblChannelsVal.Text = info.Channels == 1 ? "Mono (1)" : "Stereo (2)";
            lblBitRateVal.Text = $"{info.BitRate:N0} bps";
            lblEncodingVal.Text = info.Encoding;
            lblTotalTime.Text = info.DurationFormatted;
        }

        // ════════════════════════════════════════
        // المشغل الصوتي
        // ════════════════════════════════════════
        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (_currentFile == null) return;

            if (_audioProcessor.IsPlaying)
            {
                _audioProcessor.Pause();
                btnPlay.Text = "▶";
                timerPlayer.Stop();
            }
            else
            {
                _audioProcessor.Play(_currentFile.FilePath);
                btnPlay.Text = "⏸";
                timerPlayer.Start();
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            _audioProcessor.Stop();
            btnPlay.Text = "▶";
            trackBarAudio.Value = 0;
            lblCurrentTime.Text = "00:00";
            timerPlayer.Stop();
        }

        private void TimerPlayer_Tick(object sender, EventArgs e)
        {
            if (_audioProcessor.IsPlaying)
            {
                // تحديث السلايدر والوقت
                var reader = _audioProcessor.GetCurrentReader();
                if (reader != null)
                {
                    double percent = reader.CurrentTime.TotalSeconds / reader.TotalTime.TotalSeconds * 100;
                    trackBarAudio.Value = (int)Math.Min(percent, 100);
                    lblCurrentTime.Text = reader.CurrentTime.ToString(@"mm\:ss");
                }
            }
            else
            {
                // انتهى التشغيل
                btnPlay.Text = "▶";
                trackBarAudio.Value = 0;
                lblCurrentTime.Text = "00:00";
                timerPlayer.Stop();
            }
        }

        private void TrackBarAudio_Scroll(object sender, EventArgs e)
        {
            var reader = _audioProcessor.GetCurrentReader();
            if (reader != null)
            {
                double seconds = trackBarAudio.Value / 100.0 * reader.TotalTime.TotalSeconds;
                reader.CurrentTime = TimeSpan.FromSeconds(seconds);
            }
        }

        // ════════════════════════════════════════
        // السحب والإفلات
        // ════════════════════════════════════════
        private void DropPanel_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                dropPanel.BackColor = System.Drawing.Color.FromArgb(50, 60, 70);
            }
        }

        private void DropPanel_DragDrop(object sender, DragEventArgs e)
        {
            dropPanel.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
                LoadAudioFile(files[0]);
        }

        // ════════════════════════════════════════
        // عملية الضغط
        // ════════════════════════════════════════
        private async void BtnCompress_Click(object sender, EventArgs e)
        {
            if (_currentFile == null)
            {
                MessageBox.Show("الرجاء تحميل ملف صوتي أولاً",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // جمع الإعدادات
            //نيوو  هير  
            _decompressedSamples = null;
            // هير هير 
            var settings = GetCurrentSettings();
            var algorithm = _algorithms[cmbAlgorithm.SelectedIndex];

            // تجهيز واجهة المستخدم
            SetUIState(isProcessing: true);
            ClearCharts();

            _cts = new CancellationTokenSource();
            var stopwatch = Stopwatch.StartNew();
            int lastProcessed = 0;

            // Progress Reporter
            var progress = new Progress<double>(percent =>
            {
                // تحديث Progress Bar
                progressBar.Value = (int)Math.Min(percent, 100);
                lblProgressPercent.Text = $"{percent:F1}%";

                // حساب عدد العينات المعالجة
                int processed = (int)(percent / 100.0 * _currentFile.Samples.Length);
                int delta = processed - lastProcessed;
                lastProcessed = processed;

                // حساب السرعة
                double elapsedSec = stopwatch.Elapsed.TotalSeconds;
                double speed = elapsedSec > 0 ? processed / elapsedSec : 0;

                // حساب نسبة الضغط التقريبية
                double originalBits = _currentFile.Samples.Length * 32.0;
                double compressedBits = cmbAlgorithm.SelectedIndex == 0
                    ? processed * settings.BitsPerSample
                    : processed * 1.0;
                double ratio = originalBits > 0
                    ? (1.0 - compressedBits / originalBits) * 100.0
                    : 0;

                // تحديث الرسوم البيانية
                AddChartPoint(chartCompression, percent, Math.Max(0, ratio));
                AddChartPoint(chartSpeed, percent, speed / 1000.0); // بالآلاف
            });

            try
            {
                // تنفيذ الضغط في خيط منفصل
                _compressedData = await Task.Run(() =>
                    algorithm.Compress(_currentFile.Samples, settings, progress),
                    _cts.Token);

                stopwatch.Stop();

                // حفظ نتيجة الضغط
                _lastResult = new CompressionResult
                {
                    OriginalSize = _currentFile.FileSize,
                    CompressedSize = _compressedData.Length,
                    ElapsedTime = stopwatch.Elapsed,
                    StartTime = DateTime.Now - stopwatch.Elapsed,
                    EndTime = DateTime.Now,
                    AlgorithmName = algorithm.Name,
                    Settings = settings,
                    Success = true
                };

                progressBar.Value = 100;
                lblProgressPercent.Text = "100%";
                btnSave.Enabled = true;
                btnReport.Enabled = true;

                MessageBox.Show(
                    $"✅ تم الضغط بنجاح!\n\n" +
                    $"الحجم الأصلي: {_lastResult.OriginalSizeFormatted}\n" +
                    $"الحجم بعد الضغط: {_lastResult.CompressedSizeFormatted}\n" +
                    $"نسبة التوفير: {_lastResult.CompressionRatio:F1}%\n" +
                    $"الزمن المستغرق: {_lastResult.ElapsedTime.TotalSeconds:F2} ثانية",
                    "اكتمل الضغط", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("تم إلغاء عملية الضغط",
                    "إلغاء", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                progressBar.Value = 0;
                lblProgressPercent.Text = "0%";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء الضغط:\n{ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetUIState(isProcessing: false);
                _cts?.Dispose();
                _cts = null;
            }
        }

        // ════════════════════════════════════════
        // إلغاء العملية
        // ════════════════════════════════════════
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        // ════════════════════════════════════════
        // فك الضغط
        // ════════════════════════════════════════
        private async void BtnDecompress_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "اختر ملف مضغوط";
                dlg.Filter = "ملفات AudioLab|*.alc|كل الملفات|*.*";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    // قراءة الملف المضغوط
                    var compressedFile = _audioExporter.LoadCompressed(dlg.FileName);

                    // إيجاد الخوارزمية المناسبة
                    var algorithm = _algorithms.Find(a => a.Name == compressedFile.AlgorithmName);
                    if (algorithm == null)
                        throw new Exception($"الخوارزمية غير معروفة: {compressedFile.AlgorithmName}");

                    SetUIState(isProcessing: true);
                    ClearCharts();

                    var progress = new Progress<double>(percent =>
                    {
                        progressBar.Value = (int)Math.Min(percent, 100);
                        lblProgressPercent.Text = $"{percent:F1}%";
                        AddChartPoint(chartCompression, percent, percent);
                    });

                    _decompressedSamples = await Task.Run(() =>
                        algorithm.Decompress(compressedFile.CompressedData,
                                             compressedFile.Settings, progress));

                    progressBar.Value = 100;
                    lblProgressPercent.Text = "100%";
                    btnSave.Enabled = true;

                    MessageBox.Show("✅ تم فك الضغط بنجاح!",
                        "اكتمل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في فك الضغط:\n{ex.Message}",
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetUIState(isProcessing: false);
                }
            }
        }

        // ════════════════════════════════════════
        // إعادة الضبط
        // ════════════════════════════════════════
        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد إعادة ضبط كل شيء؟",
                "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _currentFile = null;
            _compressedData = null;
            _decompressedSamples = null;
            _lastResult = null;

            _audioProcessor.Stop();

            // إعادة ضبط الواجهة
            lblFileNameVal.Text = "---";
            lblFileSizeVal.Text = "---";
            lblDurationVal.Text = "---";
            lblSampleRateVal.Text = "---";
            lblChannelsVal.Text = "---";
            lblBitRateVal.Text = "---";
            lblEncodingVal.Text = "---";

            lblDrop.Text = "اسحب ملف صوتي هنا أو انقر لفتح";
            lblDropIcon.Text = "🎵";
            playerPanel.Visible = false;
            btnPlay.Text = "▶";

            progressBar.Value = 0;
            lblProgressPercent.Text = "0%";

            // إعادة ضبط الإعدادات
            cmbAlgorithm.SelectedIndex = 0;
            numLevels.Value = 256;
            numSampleRate.Value = 44100;
            numDeltaStep.Value = new decimal(new int[] { 1, 0, 0, 65536 });
            numStepUp.Value = new decimal(new int[] { 15, 0, 0, 65536 });
            numStepDown.Value = new decimal(new int[] { 5, 0, 0, 65536 });

            btnCompress.Enabled = false;
            btnSave.Enabled = false;
            btnReport.Enabled = false;

            ClearCharts();
        }

        // ════════════════════════════════════════
        // حفظ الملف
        // ════════════════════════════════════════
        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "حفظ الملف";
                // هير 
                //dlg.Filter = _decompressedSamples != null
                //    ? "WAV Audio|*.wav"
                //    : "AudioLab Compressed|*.alc|WAV Audio|*.wav";
                dlg.Filter = (_compressedData != null && _decompressedSamples == null)
                    ? "AudioLab Compressed|*.alc|WAV Audio|*.wav"
                    : _decompressedSamples != null
                       ? "WAV Audio|*.wav"
                       : "AudioLab Compressed|*.alc|WAV Audio|*.wav";
                // هير 

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string ext = Path.GetExtension(dlg.FileName).ToLower();

                    if (ext == ".wav" && _decompressedSamples != null)
                    {
                        // حفظ الصوت المفكوك ضغطه
                        _audioExporter.SaveAsWav(
                            _decompressedSamples,
                            _currentFile?.SampleRate ?? 44100,
                            _currentFile?.Channels ?? 1,
                            dlg.FileName);
                    }
                    else if (ext == ".alc" && _compressedData != null)
                    {
                        // حفظ الملف المضغوط
                        _audioExporter.SaveCompressed(
                            _compressedData,
                            _currentFile,
                            GetCurrentSettings(),
                            _algorithms[cmbAlgorithm.SelectedIndex].Name,
                            dlg.FileName);
                    }
                    else if (ext == ".wav" && _compressedData != null)
                    {
                        // فك الضغط وحفظ كـ WAV
                        var algorithm = _algorithms[cmbAlgorithm.SelectedIndex];
                        var samples = algorithm.Decompress(_compressedData, GetCurrentSettings());
                        _audioExporter.SaveAsWav(
                            samples,
                            _currentFile.SampleRate,
                            _currentFile.Channels,
                            dlg.FileName);
                    }

                    MessageBox.Show("✅ تم حفظ الملف بنجاح!",
                        "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في الحفظ:\n{ex.Message}",
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ════════════════════════════════════════
        // عرض التقرير
        // ════════════════════════════════════════
        private void BtnReport_Click(object sender, EventArgs e)
        {
            if (_lastResult == null) return;
            using (var reportForm = new ReportForm(_lastResult))
                reportForm.ShowDialog();
        }

        // ════════════════════════════════════════
        // دوال مساعدة
        // ════════════════════════════════════════

        private CompressionSettings GetCurrentSettings()
        {
            return new CompressionSettings
            {
                SampleRate = (int)numSampleRate.Value,
                QuantizationLevels = (int)numLevels.Value,
                BitsPerSample = (int)Math.Ceiling(Math.Log((double)numLevels.Value, 2)),
                DeltaStep = (double)numDeltaStep.Value,
                AdaptiveStepUp = (double)numStepUp.Value,
                AdaptiveStepDown = (double)numStepDown.Value,
                MinStep = 0.001,
                MaxStep = 0.5
            };
        }

        private void SetUIState(bool isProcessing)
        {
            btnCompress.Enabled = !isProcessing && _currentFile != null;
            btnCancel.Enabled = isProcessing;
            btnOpen.Enabled = !isProcessing;
            btnDecompress.Enabled = !isProcessing;
            btnReset.Enabled = !isProcessing;
            cmbAlgorithm.Enabled = !isProcessing;
            numLevels.Enabled = !isProcessing;
            numSampleRate.Enabled = !isProcessing;
            numDeltaStep.Enabled = !isProcessing;
            numStepUp.Enabled = !isProcessing;
            numStepDown.Enabled = !isProcessing;
        }

        private void UpdateSettingsVisibility()
        {
            bool isDelta = cmbAlgorithm.SelectedIndex == 1;
            bool isAdaptive = cmbAlgorithm.SelectedIndex == 2;
            bool isNonlinear = cmbAlgorithm.SelectedIndex == 0;

            // إظهار/إخفاء الإعدادات حسب الخوارزمية
            lblLevels.Visible = isNonlinear;
            numLevels.Visible = isNonlinear;
            lblDeltaStep.Visible = isDelta || isAdaptive;
            numDeltaStep.Visible = isDelta || isAdaptive;
            lblStepUp.Visible = isAdaptive;
            numStepUp.Visible = isAdaptive;
            lblStepDown.Visible = isAdaptive;
            numStepDown.Visible = isAdaptive;
        }

        private void AddChartPoint(
            System.Windows.Forms.DataVisualization.Charting.Chart chart,
            double x, double y)
        {
            if (chart.InvokeRequired)
            {
                chart.Invoke(new Action(() => AddChartPoint(chart, x, y)));
                return;
            }
            chart.Series[0].Points.AddXY(x, y);
            // نحافظ على آخر 50 نقطة فقط
            if (chart.Series[0].Points.Count > 50)
                chart.Series[0].Points.RemoveAt(0);
        }

        private void ClearCharts()
        {
            chartCompression.Series[0].Points.Clear();
            chartSpeed.Series[0].Points.Clear();
            progressBar.Value = 0;
            lblProgressPercent.Text = "0%";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _audioProcessor?.Stop();
            _cts?.Cancel();
            base.OnFormClosing(e);
        }
    }
}