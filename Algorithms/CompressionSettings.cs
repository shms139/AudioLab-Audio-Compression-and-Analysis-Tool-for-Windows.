namespace AudioLab.Algorithms
{
    /// <summary>
    /// إعدادات الضغط - تُمرر لكل خوارزمية
    /// </summary>
    public class CompressionSettings
    {
        // ─────────────────────────────────
        // إعدادات عامة (لكل الخوارزميات)
        // ─────────────────────────────────

        /// <summary> معدل أخذ العينات (Hz) - مثال: 44100 </summary>
        public int SampleRate { get; set; } = 44100;

        /// <summary> عدد مستويات التكميم - مثال: 256 </summary>
        public int QuantizationLevels { get; set; } = 256;

        /// <summary> عدد البتات لكل عينة - مثال: 8 أو 16 </summary>
        public int BitsPerSample { get; set; } = 8;

        // ─────────────────────────────────
        // إعدادات Delta Modulation
        // ─────────────────────────────────

        /// <summary> حجم الخطوة الثابتة في Delta Modulation </summary>
        public double DeltaStep { get; set; } = 0.01;

        // ─────────────────────────────────
        // إعدادات Adaptive Delta Modulation
        // ─────────────────────────────────

        /// <summary> عامل الزيادة في الخطوة </summary>
        public double AdaptiveStepUp { get; set; } = 1.5;

        /// <summary> عامل النقصان في الخطوة </summary>
        public double AdaptiveStepDown { get; set; } = 0.5;

        /// <summary> الحد الأدنى للخطوة </summary>
        public double MinStep { get; set; } = 0.001;

        /// <summary> الحد الأقصى للخطوة </summary>
        public double MaxStep { get; set; } = 0.5;

        // ─────────────────────────────────
        // دالة مساعدة
        // ─────────────────────────────────

        /// <summary> إرجاع القيم الافتراضية </summary>
        public static CompressionSettings Default => new CompressionSettings();
    }
}