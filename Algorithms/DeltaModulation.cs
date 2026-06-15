using System;
using System.Collections;
using System.IO;

namespace AudioLab.Algorithms
{
    /// <summary>
    /// خوارزمية Delta Modulation
    /// الفكرة: بدل تخزين قيمة العينة كاملة، نخزن فقط:
    /// زاد (1) أو نقص (0) مقارنة بالعينة السابقة
    /// النتيجة: كل عينة = 1 bit فقط !
    /// </summary>
    public class DeltaModulation : ICompressionAlgorithm
    {
        // ─────────────────────────────────────────────
        // معلومات الخوارزمية
        // ─────────────────────────────────────────────

        public string Name => "Delta Modulation";
        public string Description =>
            "تخزين الفرق بين العينات المتتالية كـ bit واحد فقط (زاد/نقص)" +
            " مما يعطي نسبة ضغط عالية جداً";

        // ─────────────────────────────────────────────
        // الضغط
        // ─────────────────────────────────────────────

        public byte[] Compress(float[] samples, CompressionSettings settings,
                               IProgress<double> progress = null)
        {
            /*
             * خطوات الضغط:
             *
             * نبدأ بقيمة تقديرية = 0
             * لكل عينة:
             *   - إذا العينة الحقيقية > التقديرية  → نخزن 1  ونزيد التقدير
             *   - إذا العينة الحقيقية < التقديرية  → نخزن 0  وننقص التقدير
             *
             * مثال:
             * العينات:   [0.0, 0.3, 0.5, 0.4, 0.2]
             * التقدير:   [0.0, 0.01,0.02,0.03,0.02]
             * البتات:         [ 1,   1,   1,   0 ]
             */

            double step = settings.DeltaStep;
            double predicted = 0.0;
            int totalSamples = samples.Length;

            // نستخدم BitArray لتخزين البتات بكفاءة
            BitArray bits = new BitArray(totalSamples);

            for (int i = 0; i < totalSamples; i++)
            {
                // هل العينة الحقيقية أكبر من التقدير؟
                bool increased = samples[i] >= predicted;

                // نخزن 1 أو 0
                bits[i] = increased;

                // نحدّث التقدير
                if (increased)
                    predicted += step;
                else
                    predicted -= step;

                // نضمن أن التقدير لا يخرج عن النطاق
                predicted = Math.Max(-1.0, Math.Min(1.0, predicted));

                // تقرير التقدم
                if (progress != null && i % 1000 == 0)
                    progress.Report((double)i / totalSamples * 100.0);
            }

            // تحويل BitArray إلى byte[]
            byte[] bitBytes = ConvertBitsToBytes(bits, totalSamples);

            // كتابة النتيجة النهائية
            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms))
            {
                // ── Header المضغوط ──
                writer.Write(totalSamples);   // عدد العينات الأصلية
                writer.Write(step);            // حجم الخطوة (نحتاجها لفك الضغط)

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
            /*
             * فك الضغط (عكس الضغط):
             * نبدأ بتقدير = 0
             * لكل bit:
             *   - 1 → نزيد التقدير بمقدار step
             *   - 0 → ننقص التقدير بمقدار step
             * القيمة الحالية للتقدير = العينة المستعادة
             */

            using (MemoryStream ms = new MemoryStream(compressedData))
            using (BinaryReader reader = new BinaryReader(ms))
            {
                // ── قراءة الـ Header المضغوط ──
                int totalSamples = reader.ReadInt32();
                double step = reader.ReadDouble();

                // قراءة بيانات البتات
                int byteCount = (int)Math.Ceiling(totalSamples / 8.0);
                byte[] bitBytes = reader.ReadBytes(byteCount);

                // تحويل byte[] إلى BitArray
                BitArray bits = new BitArray(bitBytes);

                float[] result = new float[totalSamples];
                double predicted = 0.0;

                for (int i = 0; i < totalSamples; i++)
                {
                    // تحديث التقدير بناءً على البت
                    if (bits[i])
                        predicted += step;
                    else
                        predicted -= step;

                    predicted = Math.Max(-1.0, Math.Min(1.0, predicted));

                    // التقدير الحالي هو العينة المستعادة
                    result[i] = (float)predicted;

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
            // الحجم الأصلي: 4 byte لكل عينة (float)
            long originalSize = samples.Length * 4L;

            // الحجم المضغوط:
            // Header: 4 (عدد العينات) + 8 (step) = 12 byte
            // البيانات: 1 bit لكل عينة = samples.Length / 8 byte
            long compressedSize = 12L + (long)Math.Ceiling(samples.Length / 8.0);

            return (1.0 - (double)compressedSize / originalSize) * 100.0;
        }

        // ─────────────────────────────────────────────
        // دوال مساعدة
        // ─────────────────────────────────────────────

        /// <summary>
        /// تحويل BitArray إلى byte[]
        /// كل 8 بتات تصبح byte واحد
        /// </summary>
        private byte[] ConvertBitsToBytes(BitArray bits, int totalBits)
        {
            int byteCount = (int)Math.Ceiling(totalBits / 8.0);
            byte[] bytes = new byte[byteCount];

            for (int i = 0; i < totalBits; i++)
            {
                if (bits[i])
                {
                    // نضع البت في مكانه الصحيح داخل الـ byte
                    bytes[i / 8] |= (byte)(1 << (i % 8));
                }
            }

            return bytes;
        }
    }
}