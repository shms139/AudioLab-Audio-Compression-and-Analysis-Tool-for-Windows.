using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;
using AudioLab.Algorithms;

namespace AudioLab.Audio
{
    public class AudioExporter
    {
        // ─── حفظ float[] كملف WAV ───
        public void SaveAsWav(float[] samples, int sampleRate, int channels, string outputPath)
        {
            var format = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);

            using (var writer = new WaveFileWriter(outputPath, format))
            {
                writer.WriteSamples(samples, 0, samples.Length);
            }
        }

        // ─── حفظ البيانات المضغوطة في ملف خاص (.alc) ───
        public void SaveCompressed(byte[] compressedData, AudioFileInfo originalInfo,
                                   CompressionSettings settings, string algorithmName,
                                   string outputPath)
        {
            using (var fs = new FileStream(outputPath, FileMode.Create))
            using (var writer = new BinaryWriter(fs))
            {
                // File Header
                writer.Write("ALC1".ToCharArray());          // Magic number
                writer.Write(algorithmName);                  // اسم الخوارزمية
                writer.Write(originalInfo.SampleRate);        // معدل العينات
                writer.Write(originalInfo.Channels);          // عدد القنوات
                writer.Write(originalInfo.BitsPerSample);     // بت لكل عينة
                writer.Write(originalInfo.Duration.TotalSeconds); // المدة
                writer.Write(settings.QuantizationLevels);   // مستويات التكميم
                writer.Write(settings.DeltaStep);             // خطوة دلتا
                writer.Write(settings.AdaptiveStepUp);
                writer.Write(settings.AdaptiveStepDown);
                writer.Write(settings.MinStep);
                writer.Write(settings.MaxStep);
                writer.Write(compressedData.Length);          // حجم البيانات
                writer.Write(compressedData);                 // البيانات المضغوطة
            }
        }

        // ─── قراءة ملف مضغوط (.alc) ───
        public CompressedFileData LoadCompressed(string filePath)
        {
            using (var fs = new FileStream(filePath, FileMode.Open))
            using (var reader = new BinaryReader(fs))
            {
                // التحقق من Magic number
                char[] magic = reader.ReadChars(4);
                if (new string(magic) != "ALC1")
                    throw new InvalidDataException("الملف غير صالح");

                var data = new CompressedFileData
                {
                    AlgorithmName = reader.ReadString(),
                    SampleRate = reader.ReadInt32(),
                    Channels = reader.ReadInt32(),
                    BitsPerSample = reader.ReadInt32(),
                    Duration = TimeSpan.FromSeconds(reader.ReadDouble()),
                    Settings = new CompressionSettings
                    {
                        QuantizationLevels = reader.ReadInt32(),
                        DeltaStep = reader.ReadDouble(),
                        AdaptiveStepUp = reader.ReadDouble(),
                        AdaptiveStepDown = reader.ReadDouble(),
                        MinStep = reader.ReadDouble(),
                        MaxStep = reader.ReadDouble()
                    }
                };

                int dataLength = reader.ReadInt32();
                data.CompressedData = reader.ReadBytes(dataLength);

                return data;
            }
        }
    }

    // ─── نموذج بيانات الملف المضغوط ───
    public class CompressedFileData
    {
        public string AlgorithmName { get; set; }
        public int SampleRate { get; set; }
        public int Channels { get; set; }
        public int BitsPerSample { get; set; }
        public TimeSpan Duration { get; set; }
        public CompressionSettings Settings { get; set; }
        public byte[] CompressedData { get; set; }
    }
}