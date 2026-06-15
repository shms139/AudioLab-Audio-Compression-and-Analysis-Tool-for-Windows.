using System;

namespace AudioLab.Algorithms
{
    /// <summary>
    /// نتيجة عملية الضغط - تُستخدم في التقرير النهائي
    /// </summary>
    public class CompressionResult
    {
        // ─────────────────────────────────
        // بيانات الملف
        // ─────────────────────────────────

        /// <summary> حجم الملف الأصلي بالـ Byte </summary>
        public long OriginalSize { get; set; }

        /// <summary> حجم الملف بعد الضغط بالـ Byte </summary>
        public long CompressedSize { get; set; }

        /// <summary> نسبة الضغط (0 - 100%) </summary>
        public double CompressionRatio =>
            OriginalSize > 0
            ? (1.0 - (double)CompressedSize / OriginalSize) * 100.0
            : 0;

        // ─────────────────────────────────
        // بيانات الوقت
        // ─────────────────────────────────

        /// <summary> الزمن المستغرق للضغط </summary>
        public TimeSpan ElapsedTime { get; set; }

        /// <summary> وقت بداية الضغط </summary>
        public DateTime StartTime { get; set; }

        /// <summary> وقت انتهاء الضغط </summary>
        public DateTime EndTime { get; set; }

        // ─────────────────────────────────
        // بيانات الخوارزمية
        // ─────────────────────────────────

        /// <summary> اسم الخوارزمية المستخدمة </summary>
        public string AlgorithmName { get; set; }

        /// <summary> الإعدادات المستخدمة </summary>
        public CompressionSettings Settings { get; set; }

        /// <summary> هل نجحت العملية؟ </summary>
        public bool Success { get; set; }

        /// <summary> رسالة الخطأ إن وجدت </summary>
        public string ErrorMessage { get; set; }

        // ─────────────────────────────────
        // دوال مساعدة للعرض
        // ─────────────────────────────────

        public string OriginalSizeFormatted => FormatSize(OriginalSize);
        public string CompressedSizeFormatted => FormatSize(CompressedSize);

        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F2} KB";
            return $"{bytes / (1024.0 * 1024):F2} MB";
        }
    }
}