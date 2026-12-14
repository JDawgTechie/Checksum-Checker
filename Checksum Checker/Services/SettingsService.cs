using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using ChecksumChecker.Models;

namespace ChecksumChecker.Services
{
    public sealed class SettingsService
    {
        private readonly XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
        private readonly string settingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Checksum Checker",
            "settings.xml");

        public AppSettings Load()
        {
            if (!File.Exists(settingsPath)) return new AppSettings();
            try
            {
                using (FileStream stream = File.OpenRead(settingsPath))
                {
                    return serializer.Deserialize(stream) as AppSettings ?? new AppSettings();
                }
            }
            catch
            {
                return new AppSettings();
            }
        }

        public void Save(AppSettings settings)
        {
            try
            {
                string directory = Path.GetDirectoryName(settingsPath);
                if (string.IsNullOrEmpty(directory)) return;
                Directory.CreateDirectory(directory);
                string temporaryPath = settingsPath + ".tmp";
                XmlWriterSettings options = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };
                using (XmlWriter writer = XmlWriter.Create(temporaryPath, options)) serializer.Serialize(writer, settings);
                if (File.Exists(settingsPath)) File.Replace(temporaryPath, settingsPath, null);
                else File.Move(temporaryPath, settingsPath);
            }
            catch
            {
            }
        }
    }
}
