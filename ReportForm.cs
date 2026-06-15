using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AudioLab.Algorithms;

namespace AudioLab
{
    public partial class ReportForm : Form
    {
        private readonly CompressionResult _result;

        public ReportForm(CompressionResult result)
        {
            InitializeComponent();
            _result = result;

            RegisterEvents();
            PopulateReport();
        }

        // ════════════════════════════════════════
        // تسجيل الأحداث
        // ════════════════════════════════════════
        private void RegisterEvents()
        {
            this.btnClose.Click += (s, e) => this.Close();
            this.btnExport.Click += BtnExport_Click;
        }

        // ════════════════════════════════════════
        // ملء التقرير بالبيانات
        // ════════════════════════════════════════
        private void PopulateReport()
        {
            if (_result == null) return;

            // ── قسم الحجم ──
            lblOriginalSizeVal.Text = _result.OriginalSizeFormatted;
            lblCompressedSizeVal.Text = _result.CompressedSizeFormatted;
            lblSavingVal.Text = $"{_result.CompressionRatio:F2}%";

            // لون نسبة التوفير حسب القيمة
            lblSavingVal.ForeColor = _result.CompressionRatio >= 50
                ? System.Drawing.Color.FromArgb(0, 200, 100)   // أخضر - ضغط ممتاز
                : _result.CompressionRatio >= 25
                    ? System.Drawing.Color.FromArgb(255, 200, 0) // أصفر - ضغط جيد
                    : System.Drawing.Color.FromArgb(255, 100, 100); // أحمر - ضغط ضعيف

            // ── شريط التوفير المرئي ──
            int fillWidth = (int)(panelBar.Width * _result.CompressionRatio / 100.0);
            fillWidth = Math.Max(0, Math.Min(panelBar.Width, fillWidth));
            panelBarFill.Width = fillWidth;
            lblRatioPercent.Text = $"{_result.CompressionRatio:F1}%";

            // ── قسم الوقت ──
            lblElapsedVal.Text = FormatElapsed(_result.ElapsedTime);
            lblStartVal.Text = _result.StartTime.ToString("HH:mm:ss");
            lblEndVal.Text = _result.EndTime.ToString("HH:mm:ss");

            // ── قسم الخوارزمية ──
            lblAlgoNameVal.Text = _result.AlgorithmName;
            lblSampleRateVal.Text = $"{_result.Settings.SampleRate:N0} Hz";
            lblLevelsVal.Text = _result.Settings.QuantizationLevels.ToString();
            lblBitsVal.Text = $"{_result.Settings.BitsPerSample} bit";
            lblDeltaStepVal.Text = _result.Settings.DeltaStep.ToString("F4");
            lblStepUpVal.Text = _result.Settings.AdaptiveStepUp.ToString("F2");
            lblStepDownVal.Text = _result.Settings.AdaptiveStepDown.ToString("F2");

            // إخفاء إعدادات غير ذات صلة بالخوارزمية
            bool isNonlinear = _result.AlgorithmName.Contains("Nonlinear");
            bool isDelta = _result.AlgorithmName.Contains("Delta") &&
                               !_result.AlgorithmName.Contains("Adaptive");
            bool isAdaptive = _result.AlgorithmName.Contains("Adaptive");

            lblLevelsKey.Visible = isNonlinear;
            lblLevelsVal.Visible = isNonlinear;
            lblBitsKey.Visible = isNonlinear;
            lblBitsVal.Visible = isNonlinear;
            lblDeltaStepKey.Visible = isDelta || isAdaptive;
            lblDeltaStepVal.Visible = isDelta || isAdaptive;
            lblStepUpKey.Visible = isAdaptive;
            lblStepUpVal.Visible = isAdaptive;
            lblStepDownKey.Visible = isAdaptive;
            lblStepDownVal.Visible = isAdaptive;
        }

        // ════════════════════════════════════════
        // تصدير التقرير كـ TXT
        // ════════════════════════════════════════
        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "حفظ التقرير";
                dlg.Filter = "Text File|*.txt";
                dlg.FileName = $"AudioLab_Report_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (dlg.ShowDialog() != DialogResult.OK) return;

                try
                {
                    File.WriteAllText(dlg.FileName, BuildReportText(), Encoding.UTF8);
                    MessageBox.Show("✅ تم تصدير التقرير بنجاح!",
                        "تصدير", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في التصدير:\n{ex.Message}",
                        "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ════════════════════════════════════════
        // بناء نص التقرير للتصدير
        // ════════════════════════════════════════
        private string BuildReportText()
        {
            var sb = new StringBuilder();
            string line = new string('=', 45);
            string dash = new string('-', 45);

            sb.AppendLine(line);
            sb.AppendLine("         AudioLab - تقرير عملية الضغط");
            sb.AppendLine(line);
            sb.AppendLine($"تاريخ التقرير: {DateTime.Now:yyyy/MM/dd  HH:mm:ss}");
            sb.AppendLine();

            sb.AppendLine("[ حجم الملف ]");
            sb.AppendLine(dash);
            sb.AppendLine($"الحجم الأصلي      : {_result.OriginalSizeFormatted}");
            sb.AppendLine($"الحجم بعد الضغط   : {_result.CompressedSizeFormatted}");
            sb.AppendLine($"نسبة التوفير       : {_result.CompressionRatio:F2}%");
            sb.AppendLine();

            sb.AppendLine("[ الوقت ]");
            sb.AppendLine(dash);
            sb.AppendLine($"الزمن المستغرق     : {FormatElapsed(_result.ElapsedTime)}");
            sb.AppendLine($"وقت البداية        : {_result.StartTime:HH:mm:ss}");
            sb.AppendLine($"وقت الانتهاء       : {_result.EndTime:HH:mm:ss}");
            sb.AppendLine();

            sb.AppendLine("[ الخوارزمية والإعدادات ]");
            sb.AppendLine(dash);
            sb.AppendLine($"الخوارزمية         : {_result.AlgorithmName}");
            sb.AppendLine($"معدل العينات        : {_result.Settings.SampleRate:N0} Hz");

            if (_result.AlgorithmName.Contains("Nonlinear"))
            {
                sb.AppendLine($"مستويات التكميم    : {_result.Settings.QuantizationLevels}");
                sb.AppendLine($"بت لكل عينة        : {_result.Settings.BitsPerSample}");
            }

            if (_result.AlgorithmName.Contains("Delta"))
            {
                sb.AppendLine($"خطوة دلتا          : {_result.Settings.DeltaStep:F4}");
            }

            if (_result.AlgorithmName.Contains("Adaptive"))
            {
                sb.AppendLine($"Step Up            : {_result.Settings.AdaptiveStepUp:F2}");
                sb.AppendLine($"Step Down          : {_result.Settings.AdaptiveStepDown:F2}");
                sb.AppendLine($"Min Step           : {_result.Settings.MinStep:F4}");
                sb.AppendLine($"Max Step           : {_result.Settings.MaxStep:F2}");
            }

            sb.AppendLine();
            sb.AppendLine(line);
            sb.AppendLine("                    AudioLab 2026");
            sb.AppendLine(line);

            return sb.ToString();
        }

        // ════════════════════════════════════════
        // دوال مساعدة
        // ════════════════════════════════════════
        private string FormatElapsed(TimeSpan elapsed)
        {
            if (elapsed.TotalSeconds < 60)
                return $"{elapsed.TotalSeconds:F2} ثانية";
            if (elapsed.TotalMinutes < 60)
                return $"{(int)elapsed.TotalMinutes} دقيقة و {elapsed.Seconds} ثانية";
            return $"{(int)elapsed.TotalHours} ساعة و {elapsed.Minutes} دقيقة";
        }
    }
}