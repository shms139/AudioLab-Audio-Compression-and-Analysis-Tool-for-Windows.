using System;

namespace AudioLab.Audio
{
    public class AudioFileInfo
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public TimeSpan Duration { get; set; }
        public int SampleRate { get; set; }
        public int Channels { get; set; }
        public int BitRate { get; set; }
        public int BitsPerSample { get; set; }
        public string Encoding { get; set; }
        public float[] Samples { get; set; }

        // حجم الملف بصيغة مقروءة
        public string FileSizeFormatted
        {
            get
            {
                if (FileSize < 1024) return $"{FileSize} B";
                if (FileSize < 1024 * 1024) return $"{FileSize / 1024.0:F2} KB";
                return $"{FileSize / (1024.0 * 1024):F2} MB";
            }
        }

        public string DurationFormatted => Duration.ToString(@"mm\:ss\.fff");
    }
}