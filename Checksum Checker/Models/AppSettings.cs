using System;

namespace ChecksumChecker.Models
{
    public enum ThemeMode
    {
        Dark,
        Light
    }

    [Serializable]
    public sealed class WindowPlacement
    {
        public double Left { get; set; } = -1;
        public double Top { get; set; } = -1;
        public double Width { get; set; } = 1180;
    }

    [Serializable]
    public sealed class AppSettings
    {
        public ThemeMode Theme { get; set; } = ThemeMode.Dark;
        public bool CRC32 { get; set; } = true;
        public bool MD5 { get; set; } = true;
        public bool SHA1 { get; set; } = true;
        public bool SHA256 { get; set; } = true;
        public bool SHA384 { get; set; } = true;
        public bool SHA512 { get; set; } = true;
        public WindowPlacement MainWindow { get; set; } = new WindowPlacement();
    }
}
