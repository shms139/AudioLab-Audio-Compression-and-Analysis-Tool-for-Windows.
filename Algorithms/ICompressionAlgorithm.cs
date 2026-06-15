using System;

namespace AudioLab.Algorithms
{
    /// <summary>
    /// Interface موحد لجميع خوارزميات الضغط
    /// كل خوارزمية لازم تطبق هذا الـ Interface
    /// </summary>
    public interface ICompressionAlgorithm
    {
        // ─────────────────────────────────
        // معلومات الخوارزمية
        // ─────────────────────────────────

        /// <summary> اسم الخوارزمية </summary>
        string Name { get; }

        /// <summary> وصف مختصر للخوارزمية </summary>
        string Description { get; }

        // ─────────────────────────────────
        // عمليات الضغط وفك الضغط
        // ─────────────────────────────────

        /// <summary>
        /// ضغط البيانات الصوتية
        /// </summary>
        /// <param name="samples">عينات الصوت الأصلية (-1.0 إلى 1.0)</param>
        /// <param name="settings">إعدادات الضغط</param>
        /// <param name="progress">للإبلاغ عن نسبة التقدم (0-100)</param>
        /// <returns>البيانات المضغوطة</returns>
        byte[] Compress(float[] samples, CompressionSettings settings, IProgress<double> progress = null);

        /// <summary>
        /// فك ضغط البيانات الصوتية
        /// </summary>
        /// <param name="compressedData">البيانات المضغوطة</param>
        /// <param name="settings">نفس إعدادات الضغط المستخدمة</param>
        /// <param name="progress">للإبلاغ عن نسبة التقدم (0-100)</param>
        /// <returns>عينات الصوت بعد فك الضغط</returns>
        float[] Decompress(byte[] compressedData, CompressionSettings settings, IProgress<double> progress = null);

        /// <summary>
        /// حساب نسبة الضغط المتوقعة
        /// </summary>
        double GetCompressionRatio(float[] samples, CompressionSettings settings);
    }
}