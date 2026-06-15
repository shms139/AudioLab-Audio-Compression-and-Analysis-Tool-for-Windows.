using System;
using System.IO;

namespace AudioLab.Algorithms
{
    /// <summary>
    /// خوارزمية التكميم غير الخطي (Nonlinear Quantization)
    /// الفكرة: الأصوات الهادئة تحتاج دقة أكبر من الأصوات العالية
    /// نستخدم قانون mu-law لتحقيق هذا
    /// </summary>
    public class NonlinearQuantization : ICompressionAlgorithm
    {
        // ─────────────────────────────────────────────
        // معلومات الخوارزمية
        // ─────────────────────────────────────────────

        public string Name => "Nonlinear Quantization (mu-law)";
        public string Description =>
            "تقليل عدد البتات لكل عينة باستخدام قانون mu-law" +
            " الذي يعطي دقة أعلى للأصوات الهادئة";

        // قيمة mu الثابتة في قانون mu-law (القيمة الأمريكية الشائعة)
        private const double Mu = 255.0;

        // ─────────────────────────────────────────────
        // الضغط
        // ─────────────────────────────────────────────

        public byte[] Compress(float[] samples, CompressionSettings settings,
                               IProgress<double> progress = null)
        {
            /*
             * خطوات الضغط:
             * 1. نطبق تحويل mu-law على كل عينة  (-1.0 ~ 1.0)  →  (-1.0 ~ 1.0)
             * 2. نكمّم النتيجة إلى عدد محدد من المستويات
             * 3. نحفظ النتيجة كـ byte[]
             *
             * بالإضافة إلى البيانات المضغوطة، نحفظ في البداية:
             * - عدد العينات (int = 4 byte) حتى نعرف الحجم عند فك الضغط
             * - عدد مستويات التكميم (int = 4 byte)
             */

            int levels = settings.QuantizationLevels;     // مثال: 256
            int totalSamples = samples.Length;

            // نحسب عدد البتات اللازمة لتمثيل المستويات
            // مثال: 256 مستوى → 8 bit ،  128 مستوى → 7 bit
            int bitsNeeded = (int)Math.Ceiling(Math.Log(levels, 2));

            // في مشروعنا نستخدم byte (8 bit) كحد أدنى للتبسيط
            // لو المستويات أكبر من 256 نستخدم 2 byte (short)
            bool useShort = levels > 256;

            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter writer = new BinaryWriter(ms))
            {
                // ── Header المضغوط ──
                writer.Write(totalSamples);   // عدد العينات
                writer.Write(levels);          // عدد المستويات
                writer.Write(useShort);        // نوع التخزين

                // ── ضغط كل عينة ──
                for (int i = 0; i < totalSamples; i++)
                {
                    // الخطوة 1: تطبيق mu-law
                    double muLawValue = ApplyMuLaw(samples[i]);

                    // الخطوة 2: تحويل من (-1.0 ~ 1.0) إلى (0 ~ levels-1)
                    int quantized = Quantize(muLawValue, levels);

                    // الخطوة 3: حفظ القيمة
                    if (useShort)
                        writer.Write((short)quantized);
                    else
                        writer.Write((byte)quantized);

                    // الإبلاغ عن التقدم كل 1000 عينة
                    if (progress != null && i % 1000 == 0)
                    {
                        double percent = (double)i / totalSamples * 100.0;
                        progress.Report(percent);
                    }
                }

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
             * خطوات فك الضغط (عكس الضغط تماماً):
             * 1. نقرأ الـ Header المضغوط (عدد العينات، المستويات)
             * 2. نقرأ القيم المكممة
             * 3. نحول من (0 ~ levels-1) إلى (-1.0 ~ 1.0)
             * 4. نطبق عكس mu-law
             */

            using (MemoryStream ms = new MemoryStream(compressedData))
            using (BinaryReader reader = new BinaryReader(ms))
            {
                // ── قراءة الـ Header المضغوط ──
                int totalSamples = reader.ReadInt32();
                int levels = reader.ReadInt32();
                bool useShort = reader.ReadBoolean();

                float[] result = new float[totalSamples];

                // ── فك ضغط كل عينة ──
                for (int i = 0; i < totalSamples; i++)
                {
                    // الخطوة 1: قراءة القيمة المكممة
                    int quantized = useShort
                        ? reader.ReadInt16()
                        : reader.ReadByte();

                    // الخطوة 2: تحويل من (0 ~ levels-1) إلى (-1.0 ~ 1.0)
                    double muLawValue = Dequantize(quantized, levels);

                    // الخطوة 3: تطبيق عكس mu-law
                    result[i] = (float)InverseMuLaw(muLawValue);

                    // الإبلاغ عن التقدم
                    if (progress != null && i % 1000 == 0)
                    {
                        double percent = (double)i / totalSamples * 100.0;
                        progress.Report(percent);
                    }
                }

                progress?.Report(100.0);
                return result;
            }
        }

        // ─────────────────────────────────────────────
        // حساب نسبة الضغط المتوقعة
        // ─────────────────────────────────────────────

        public double GetCompressionRatio(float[] samples, CompressionSettings settings)
        {
            // الحجم الأصلي: كل عينة = 4 byte (float)
            long originalSize = samples.Length * 4L;

            // الحجم بعد الضغط
            bool useShort = settings.QuantizationLevels > 256;
            long compressedSize = 9L + // Header المضغوط (4+4+1)
                                  samples.Length * (useShort ? 2L : 1L);

            return (1.0 - (double)compressedSize / originalSize) * 100.0;
        }

        // ─────────────────────────────────────────────
        // دوال مساعدة خاصة
        // ─────────────────────────────────────────────

        /// <summary>
        /// تطبيق قانون mu-law
        /// يضغط القيم الكبيرة ويحافظ على دقة القيم الصغيرة
        /// </summary>
        private double ApplyMuLaw(float sample)
        {
            // نضمن أن القيمة بين -1.0 و 1.0
            double x = Math.Max(-1.0, Math.Min(1.0, sample));

            // قانون mu-law:
            // y = sign(x) * ln(1 + mu*|x|) / ln(1 + mu)
            return Math.Sign(x) *
                   Math.Log(1.0 + Mu * Math.Abs(x)) /
                   Math.Log(1.0 + Mu);
        }

        /// <summary>
        /// عكس قانون mu-law
        /// يرجع القيمة الأصلية (تقريباً)
        /// </summary>
        private double InverseMuLaw(double y)
        {
            // y = sign(x) * (1/mu) * ((1+mu)^|y| - 1)
            return Math.Sign(y) *
                   (1.0 / Mu) *
                   (Math.Pow(1.0 + Mu, Math.Abs(y)) - 1.0);
        }

        /// <summary>
        /// تحويل القيمة العشرية إلى رقم صحيح (تكميم)
        /// من (-1.0 ~ 1.0) إلى (0 ~ levels-1)
        /// </summary>
        private int Quantize(double value, int levels)
        {
            // نحول من (-1 ~ 1) إلى (0 ~ 1) أولاً
            double normalized = (value + 1.0) / 2.0;

            // ثم نضرب في عدد المستويات
            int quantized = (int)(normalized * (levels - 1));

            // نضمن أن القيمة في النطاق الصحيح
            return Math.Max(0, Math.Min(levels - 1, quantized));
        }

        /// <summary>
        /// عكس التكميم
        /// من (0 ~ levels-1) إلى (-1.0 ~ 1.0)
        /// </summary>
        private double Dequantize(int quantized, int levels)
        {
            // نحول من (0 ~ levels-1) إلى (0 ~ 1) أولاً
            double normalized = (double)quantized / (levels - 1);

            // ثم من (0 ~ 1) إلى (-1 ~ 1)
            return normalized * 2.0 - 1.0;
        }
    }
}