using System;
using System.Collections;
using System.IO;

namespace AudioLab.Algorithms
{
    /// <summary>
    /// خوارزمية Adaptive Delta Modulation
    /// تطوير على Delta Modulation العادية:
    /// حجم الخطوة يتغير تلقائياً حسب طبيعة الصوت
    /// - صوت سريع التغير  → خطوة كبيرة (لمواكبة التغير)
    /// - صوت بطيء التغير  → خطوة صغيرة (لدقة أعلى)
    /// </summary>
    public class AdaptiveDeltaModulation : ICompressionAlgorithm
    {
        // ─────────────────────────────────────────────
        // معلومات الخوارزمية
        // ─────────────────────────────────────────────

        public string Name => "Adaptive Delta Modulation";
        public string Description =>
            "تطوير على Delta Modulation بحيث تتكيف الخطوة تلقائياً" +
            " مع طبيعة الصوت لجودة أفضل ونسبة ضغط عالية";

        // ─────────────────────────────────────────────
        // الضغط
        // ─────────────────────────────────────────────

        public byte[] Compress(float[] samples, CompressionSettings settings,
                               IProgress<double> progress = null)
        {
            /*
             * الفرق عن Delta العادية:
             * نضيف منطق تكيّف الخطوة:
             *
             * إذا البت الحالي = البت السابق (نفس الاتجاه مرتين):
             *   → الصوت يتغير بسرعة → نكبّر الخطوة (× stepUp)
             *
             * إذا البت الحالي ≠ البت السابق (اتجاه معاكس):
             *   → الصوت هادئ → نصغّر الخطوة (× stepDown)
             */

            double step = settings.DeltaStep;
            double stepUp = settings.AdaptiveStepUp;
            double stepDown = settings.AdaptiveStepDown;
            double minStep = settings.MinStep;
            double maxStep = settings.MaxStep;

            double predicted = 0.0;
            bool previousBit = false;
            int totalSamples = samples.Length;

            BitArray bits = new BitArray(totalSamples);

            // نحتاج نحفظ قيمة الخطوة لكل عينة لفك الضغط لاحقاً
            // لكن هذا يزيد الحجم، لذا نحفظ فقط قيمة الخطوة الأولى
            // ونعيد حساب الخطوات عند فك الضغط (لأن المنطق محدد)
            double initialStep = step;

            for (int i = 0; i < totalSamples; i++)
            {
                // هل العينة أكبر من التقدير؟
                bool currentBit = samples[i] >= predicted;
                bits[i] = currentBit;

                // تحديث الخطوة (التكيّف)
                if (i > 0 && currentBit == previousBit)
                {
                    // نفس الاتجاه مرتين → نكبّر
                    step *= stepUp;
                }
                else
                {
                    // اتجاه معاكس → نصغّر
                    step *= stepDown;
                }

                // نضمن الخطوة في النطاق المسموح
                step = Math.Max(minStep, Math.Min(maxStep, step));

                // تحديث التقدير
                if (currentBit)
                    predicted += step;
                else
                    predicted -= step;

                predicted = Math.Max(-1.0, Math.Min(1.0, predicted));
                previousBit = currentBit;

                if (progress != null && i % 1000 == 0)
                    progress.Report((double)i / totalSamples * 100.0);
            }

            // تحويل وحفظ النتيجة
            byte[] bitBytes = ConvertBitsToBytes(bits, totalSamples);

            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms))
            {
                // ── Header المضغوط ──
                writer.Write(totalSamples);   // عدد العينات
                writer.Write(initialStep);     // الخطوة الأولية
                writer.Write(stepUp);          // عامل الزيادة
                writer.Write(stepDown);        // عامل النقصان
                writer.Write(minStep);         // الحد الأدنى
                writer.Write(maxStep);         // الحد الأقصى

                // ── البيانات المضغوطة ──
                writer.Write(bitBytes);

                progress?.Report(100.0);
                return ms.ToArray();
            }
        }

        // ─────────────────────────────────────────────
        // فك الضغط
        // ─────────────────────────────────────────────

        public float[] Decompress(byte[] compressedData, CompressionSettings settings,
                                   IProgress<double> progress = null)
        {
            using (MemoryStream ms = new MemoryStream(compressedData))
            using (BinaryReader reader = new BinaryReader(ms))
            {
                // ── قراءة الـ Header المضغوط ──
                int totalSamples = reader.ReadInt32();
                double step = reader.ReadDouble();
                double stepUp = reader.ReadDouble();
                double stepDown = reader.ReadDouble();
                double minStep = reader.ReadDouble();
                double maxStep = reader.ReadDouble();

                // قراءة البيانات
                int byteCount = (int)Math.Ceiling(totalSamples / 8.0);
                byte[] bitBytes = reader.ReadBytes(byteCount);
                BitArray bits = new BitArray(bitBytes);

                float[] result = new float[totalSamples];
                double predicted = 0.0;
                bool previousBit = false;

                for (int i = 0; i < totalSamples; i++)
                {
                    bool currentBit = bits[i];

                    // نفس منطق التكيّف بالضبط كما في الضغط
                    if (i > 0 && currentBit == previousBit)
                        step *= stepUp;
                    else
                        step *= stepDown;

                    step = Math.Max(minStep, Math.Min(maxStep, step));

                    if (currentBit)
                        predicted += step;
                    else
                        predicted -= step;

                    predicted = Math.Max(-1.0, Math.Min(1.0, predicted));

                    result[i] = (float)predicted;
                    previousBit = currentBit;

                    if (progress != null && i % 1000 == 0)
                        progress.Report((double)i / totalSamples * 100.0);
                }

                progress?.Report(100.0);
                return result;
            }
        }

        // ─────────────────────────────────────────────
        // حساب نسبة الضغط
        // ─────────────────────────────────────────────

        public double GetCompressionRatio(float[] samples, CompressionSettings settings)
        {
            long originalSize = samples.Length * 4L;

            // Header: 4 + 8×5 = 44 byte
            // البيانات: 1 bit لكل عينة
            long compressedSize = 44L + (long)Math.Ceiling(samples.Length / 8.0);

            return (1.0 - (double)compressedSize / originalSize) * 100.0;
        }

        // ─────────────────────────────────────────────
        // دوال مساعدة
        // ─────────────────────────────────────────────

        private byte[] ConvertBitsToBytes(BitArray bits, int totalBits)
        {
            int byteCount = (int)Math.Ceiling(totalBits / 8.0);
            byte[] bytes = new byte[byteCount];

            for (int i = 0; i < totalBits; i++)
            {
                if (bits[i])
                    bytes[i / 8] |= (byte)(1 << (i % 8));
            }

            return bytes;
        }
    }
}