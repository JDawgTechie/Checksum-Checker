using System.Windows;
using ChecksumChecker.Models;
using ChecksumChecker.Services;

namespace ChecksumChecker
{
    public partial class App : Application
    {
        private readonly SettingsService settingsService = new SettingsService();

        public AppSettings Settings { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            SmoothScrolling.SmoothScrollService.Initialize();
            base.OnStartup(e);
            Settings = settingsService.Load();
            ThemeService.Apply(Settings.Theme);
            MainWindow window = new MainWindow(this);
            MainWindow = window;
            window.Show();
        }

        public void SaveSettings()
        {
            settingsService.Save(Settings);
        }
    }
}
