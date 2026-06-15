using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace AudioLab.Audio
{
    public class AudioProcessor
    {
        private WaveOutEvent _waveOut;
        private AudioFileReader _audioFileReader;

        // ─── قراءة الملف الصوتي وتحويله إلى float[] ───
        public AudioFileInfo LoadAudio(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("الملف غير موجود", filePath);

            var info = new AudioFileInfo
            {
                FilePath = filePath,
                FileName = Path.GetFileName(filePath),
                FileSize = new FileInfo(filePath).Length
            };

            using (var reader = new AudioFileReader(filePath))
            {
                info.SampleRate = reader.WaveFormat.SampleRate;
                info.Channels = reader.WaveFormat.Channels;
                info.BitsPerSample = reader.WaveFormat.BitsPerSample;
                info.BitRate = reader.WaveFormat.AverageBytesPerSecond * 8;
                info.Encoding = reader.WaveFormat.Encoding.ToString();
                info.Duration = reader.TotalTime;

                // قراءة جميع العينات كـ float[]
                var samples = new float[reader.Length / 4];
                reader.Read(samples, 0, samples.Length);
                info.Samples = samples;
            }

            return info;
        }

        // ─── تشغيل الملف الصوتي ───
        public void Play(string filePath)
        {
            Stop();
            _audioFileReader = new AudioFileReader(filePath);
            _waveOut = new WaveOutEvent();
            _waveOut.Init(_audioFileReader);
            _waveOut.Play();
        }

        // ─── تشغيل من float[] مباشرة (بعد فك الضغط) ───
        public void PlaySamples(float[] samples, int sampleRate, int channels)
        {
            Stop();
            var format = WaveFormat.CreateIeeeFloatWaveFormat(sampleRate, channels);
            var provider = new RawSourceWaveStream(
                new MemoryStream(FloatToBytes(samples)),
                format);

            _waveOut = new WaveOutEvent();
            _waveOut.Init(provider);
            _waveOut.Play();
        }

        public void Pause() => _waveOut?.Pause();
        public void Resume() => _waveOut?.Play();

        public void Stop()
        {
            _waveOut?.Stop();
            _waveOut?.Dispose();
            _waveOut = null;
            _audioFileReader?.Dispose();
            _audioFileReader = null;
        }

        public NAudio.Wave.AudioFileReader GetCurrentReader()
        {
            return _audioFileReader;
        }

        public bool IsPlaying => _waveOut?.PlaybackState == PlaybackState.Playing;

        // ─── تحويل float[] إلى byte[] للتشغيل ───
        private byte[] FloatToBytes(float[] samples)
        {
            byte[] bytes = new byte[samples.Length * 4];
            Buffer.BlockCopy(samples, 0, bytes, 0, bytes.Length);
            return bytes;
        }
    }
}