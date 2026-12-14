using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using ChecksumChecker.Services;
using AppThemeMode = ChecksumChecker.Models.ThemeMode;

namespace ChecksumChecker
{
    public partial class MainWindow : Window
    {
        private const double WindowCornerRadius = 18;
        private const int HashBufferSize = 4 * 1024 * 1024;

        private sealed class HashOption
        {
            public string Key { get; set; }
            public ToggleButton Toggle { get; set; }
            public Border Row { get; set; }
            public Border ResultBorder { get; set; }
            public TextBlock Value { get; set; }
            public ProgressBar Progress { get; set; }
            public Func<HashAlgorithm> CreateAlgorithm { get; set; }
        }

        private sealed class HashResult
        {
            public string Key { get; set; }
            public string Value { get; set; }
        }

        private readonly App app;
        private readonly List<HashOption> hashOptions;
        private readonly int maximumWorkers = Math.Max(1, (int)Math.Floor(Environment.ProcessorCount * 0.8));
        private CancellationTokenSource hashCancellation;
        private int hashRunVersion;
        private bool loadingSettings;

        public MainWindow(App app)
        {
            this.app = app;
            InitializeComponent();
            WindowChromeService.Attach(this, WindowFrame);
            hashOptions = new List<HashOption>
            {
                CreateOption("CRC32", toggleCRC32, rowCRC32, resultCRC32, hashCRC32, progressCRC32, () => new Crc32()),
                CreateOption("MD5", toggleMD5, rowMD5, resultMD5, hashMD5, progressMD5, () => MD5.Create()),
                CreateOption("SHA1", toggleSHA1, rowSHA1, resultSHA1, hashSHA1, progressSHA1, () => SHA1.Create()),
                CreateOption("SHA256", toggleSHA256, rowSHA256, resultSHA256, hashSHA256, progressSHA256, () => SHA256.Create()),
                CreateOption("SHA384", toggleSHA384, rowSHA384, resultSHA384, hashSHA384, progressSHA384, () => SHA384.Create()),
                CreateOption("SHA512", toggleSHA512, rowSHA512, resultSHA512, hashSHA512, progressSHA512, () => SHA512.Create())
            };

            WindowPlacementService.Restore(this, app.Settings.MainWindow);
            LoadSettings();
        }

        private static HashOption CreateOption(
            string key,
            ToggleButton toggle,
            Border row,
            Border resultBorder,
            TextBlock value,
            ProgressBar progress,
            Func<HashAlgorithm> createAlgorithm)
        {
            return new HashOption
            {
                Key = key,
                Toggle = toggle,
                Row = row,
                ResultBorder = resultBorder,
                Value = value,
                Progress = progress,
                CreateAlgorithm = createAlgorithm
            };
        }

        private void LoadSettings()
        {
            loadingSettings = true;
            tglTheme.IsChecked = app.Settings.Theme == AppThemeMode.Dark;
            lblThemeState.Text = tglTheme.IsChecked == true ? "Dark" : "Light";
            toggleCRC32.IsChecked = app.Settings.CRC32;
            toggleMD5.IsChecked = app.Settings.MD5;
            toggleSHA1.IsChecked = app.Settings.SHA1;
            toggleSHA256.IsChecked = app.Settings.SHA256;
            toggleSHA384.IsChecked = app.Settings.SHA384;
            toggleSHA512.IsChecked = app.Settings.SHA512;
            loadingSettings = false;
            UpdateAllRowStates();
        }

        private void Window_DragEnter(object sender, DragEventArgs e)
        {
            string[] files = GetDroppedPaths(e.Data);
            e.Effects = files != null && files.Length == 1 && File.Exists(files[0])
                ? DragDropEffects.Copy
                : DragDropEffects.None;
            e.Handled = true;
        }

        private async void Window_Drop(object sender, DragEventArgs e)
        {
            string[] files = GetDroppedPaths(e.Data);
            if (files == null || files.Length != 1)
            {
                ShowFileError("Only One File At A Time");
                return;
            }
            if (!File.Exists(files[0]))
            {
                ShowFileError("Only Files No Folders");
                return;
            }
            await ProcessFileAsync(files[0]);
        }

        private static string[] GetDroppedPaths(IDataObject data)
        {
            return data != null && data.GetDataPresent(DataFormats.FileDrop)
                ? data.GetData(DataFormats.FileDrop) as string[]
                : null;
        }

        private async Task ProcessFileAsync(string path)
        {
            hashRunVersion++;
            int runVersion = hashRunVersion;
            if (hashCancellation != null)
            {
                hashCancellation.Cancel();
                hashCancellation.Dispose();
            }
            hashCancellation = new CancellationTokenSource();
            CancellationToken token = hashCancellation.Token;

            AllowDrop = false;
            lblFileName.Text = path;
            SetForeground(lblFileName, "InkBrush");
            fileBorder.Background = FindBrush("PanelBrush");
            ClearHashResults();

            List<HashOption> selected = hashOptions.Where(option => option.Toggle.IsChecked == true).ToList();
            if (selected.Count == 0)
            {
                AllowDrop = true;
                return;
            }

            foreach (HashOption option in selected)
            {
                option.Progress.Visibility = Visibility.Visible;
            }

            Progress<HashResult> completion = new Progress<HashResult>(result =>
            {
                if (runVersion != hashRunVersion) return;
                HashOption option = selected.FirstOrDefault(item => item.Key == result.Key);
                if (option == null || option.Toggle.IsChecked != true) return;
                option.Value.Text = result.Value;
                SetForeground(option.Value, "InkBrush");
                option.Progress.Visibility = Visibility.Collapsed;
                CheckVerification();
            });

            try
            {
                await Task.Run(
                    () => CalculateHashes(path, selected, maximumWorkers, completion, token),
                    token);
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
                if (runVersion == hashRunVersion)
                {
                    foreach (HashOption option in selected.Where(item => item.Toggle.IsChecked == true && string.IsNullOrEmpty(item.Value.Text)))
                    {
                        option.Value.Text = "Unable to calculate";
                        SetForeground(option.Value, "DangerBrush");
                    }
                }
            }
            finally
            {
                if (runVersion == hashRunVersion)
                {
                    foreach (HashOption option in selected) option.Progress.Visibility = Visibility.Collapsed;
                    AllowDrop = true;
                }
            }
        }

        private static void CalculateHashes(
            string path,
            IList<HashOption> options,
            int maximumDegreeOfParallelism,
            IProgress<HashResult> completion,
            CancellationToken token)
        {
            Parallel.ForEach(
                options,
                new ParallelOptions
                {
                    CancellationToken = token,
                    MaxDegreeOfParallelism = Math.Max(1, maximumDegreeOfParallelism)
                },
                option =>
                {
                    token.ThrowIfCancellationRequested();
                    byte[] hash;
                    using (HashAlgorithm algorithm = option.CreateAlgorithm())
                    using (FileStream stream = new FileStream(
                        path,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        HashBufferSize,
                        FileOptions.SequentialScan))
                    {
                        hash = algorithm.ComputeHash(stream);
                    }

                    token.ThrowIfCancellationRequested();
                    completion.Report(new HashResult
                    {
                        Key = option.Key,
                        Value = BitConverter.ToString(hash).Replace("-", string.Empty)
                    });
                });
        }

        private void ClearHashResults()
        {
            foreach (HashOption option in hashOptions)
            {
                option.Value.Text = string.Empty;
                SetForeground(option.Value, "InkBrush");
                option.Progress.Visibility = Visibility.Collapsed;
            }
            CheckVerification();
        }

        private void AlgorithmToggle_Changed(object sender, RoutedEventArgs e)
        {
            if (loadingSettings || hashOptions == null) return;
            ToggleButton toggle = sender as ToggleButton;
            if (toggle == null) return;
            HashOption option = hashOptions.FirstOrDefault(item => ReferenceEquals(item.Toggle, toggle));
            if (option == null) return;

            option.Value.Text = string.Empty;
            option.Progress.Visibility = Visibility.Collapsed;
            SaveAlgorithmSetting(option.Key, toggle.IsChecked == true);
            UpdateRowState(option);
            CheckVerification();
            app.SaveSettings();
        }

        private void SaveAlgorithmSetting(string key, bool value)
        {
            switch (key)
            {
                case "CRC32": app.Settings.CRC32 = value; break;
                case "MD5": app.Settings.MD5 = value; break;
                case "SHA1": app.Settings.SHA1 = value; break;
                case "SHA256": app.Settings.SHA256 = value; break;
                case "SHA384": app.Settings.SHA384 = value; break;
                case "SHA512": app.Settings.SHA512 = value; break;
            }
        }

        private void UpdateAllRowStates()
        {
            foreach (HashOption option in hashOptions) UpdateRowState(option);
        }

        private void UpdateRowState(HashOption option)
        {
            bool enabled = option.Toggle.IsChecked == true;
            option.Row.Opacity = enabled ? 1 : 0.46;
            option.ResultBorder.Background = FindBrush(enabled ? "TextControlBrush" : "DisabledRowBrush");
        }

        private void HashValue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2) return;
            Border border = sender as Border;
            if (border == null) return;
            string key = border.Tag as string;
            HashOption option = hashOptions.FirstOrDefault(item => item.Key == key);
            if (option == null || string.IsNullOrEmpty(option.Value.Text) || option.Value.Text == "Unable to calculate") return;
            try
            {
                Clipboard.SetText(option.Value.Text);
                AnimateFieldFlash(border, "CopyFlashBrush");
            }
            catch
            {
            }
        }

        private void FileValue_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2 || !File.Exists(lblFileName.Text)) return;
            try
            {
                Clipboard.SetText(lblFileName.Text);
                AnimateFieldFlash(fileBorder, "CopyFlashBrush");
            }
            catch
            {
            }
        }

        private void AnimateFieldFlash(Border border, string flashBrushKey)
        {
            if (border.Background is not SolidColorBrush currentBrush ||
                FindBrush(flashBrushKey) is not SolidColorBrush flashBrush) return;

            Color startingColor = (Color)currentBrush.GetAnimationBaseValue(SolidColorBrush.ColorProperty);
            SolidColorBrush animatedBrush = new SolidColorBrush(startingColor);
            border.Background = animatedBrush;

            ColorAnimationUsingKeyFrames animation = new ColorAnimationUsingKeyFrames { FillBehavior = FillBehavior.Stop };
            animation.KeyFrames.Add(new EasingColorKeyFrame(flashBrush.Color,
                KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(180)), new CubicEase { EasingMode = EasingMode.EaseOut }));
            animation.KeyFrames.Add(new EasingColorKeyFrame(startingColor,
                KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(600)), new CubicEase { EasingMode = EasingMode.EaseInOut }));
            animatedBrush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
        }

        private void Verify_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount != 2) return;
            try
            {
                lblVerify.Text = NormalizeChecksum(Clipboard.GetText());
                CheckVerification(animate: true);
            }
            catch
            {
            }
        }

        private static string NormalizeChecksum(string value)
        {
            return (value ?? string.Empty).ToUpperInvariant().Trim();
        }

        private void CheckVerification(bool animate = false)
        {
            foreach (HashOption option in hashOptions) UpdateRowState(option);
            string verification = lblVerify.Text;
            if (string.IsNullOrEmpty(verification))
            {
                verifyBorder.Background = FindBrush("TextControlBrush");
                SetForeground(lblVerify, "InkBrush");
                return;
            }

            List<HashOption> matches = hashOptions
                .Where(option => !string.IsNullOrEmpty(option.Value.Text) && option.Value.Text == verification)
                .ToList();
            if (matches.Count > 0)
            {
                Brush success = FindBrush("SuccessRowBrush");
                foreach (HashOption option in matches)
                {
                    option.ResultBorder.Background = success;
                    if (animate) AnimateFieldFlash(option.ResultBorder, "SuccessFlashBrush");
                }
                verifyBorder.Background = success;
                SetForeground(lblVerify, "InkBrush");
                if (animate) AnimateFieldFlash(verifyBorder, "SuccessFlashBrush");
            }
            else
            {
                verifyBorder.Background = FindBrush("DangerRowBrush");
                SetForeground(lblVerify, "DangerBrush");
                if (animate) AnimateFieldFlash(verifyBorder, "DangerFlashBrush");
            }
        }

        private void ShowFileError(string message)
        {
            lblFileName.Text = message;
            SetForeground(lblFileName, "DangerBrush");
        }

        private Brush FindBrush(string key)
        {
            return (Brush)FindResource(key);
        }

        private static void SetForeground(TextBlock textBlock, string resourceKey)
        {
            textBlock.SetResourceReference(TextBlock.ForegroundProperty, resourceKey);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            bool showSettings = pnlSettings.Visibility != Visibility.Visible;
            pnlMain.Visibility = showSettings ? Visibility.Collapsed : Visibility.Visible;
            pnlSettings.Visibility = showSettings ? Visibility.Visible : Visibility.Collapsed;
            SettingsGlyph.Text = showSettings ? "\uE72B" : "\uE713";
            SettingsButton.ToolTip = showSettings ? "Return" : "Settings";
        }

        private void MinimizeWindowClicked(object sender, RoutedEventArgs e)
        {
            SystemCommands.MinimizeWindow(this);
        }

        private void CloseWindowClicked(object sender, RoutedEventArgs e)
        {
            SystemCommands.CloseWindow(this);
        }

        private void WindowFrameSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateWindowFrameClip();
        }

        private void WindowStateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                return;
            }
            UpdateWindowFrameClip();
        }

        private void UpdateWindowFrameClip()
        {
            if (WindowFrame == null || WindowFrame.ActualWidth <= 0 || WindowFrame.ActualHeight <= 0) return;
            double radius = WindowState == WindowState.Maximized ? 0 : WindowCornerRadius;
            WindowFrame.CornerRadius = new CornerRadius(radius);
            WindowFrame.Clip = new RectangleGeometry(
                new Rect(0, 0, WindowFrame.ActualWidth, WindowFrame.ActualHeight),
                radius,
                radius);
        }

        private void Theme_Changed(object sender, RoutedEventArgs e)
        {
            if (loadingSettings) return;
            bool dark = tglTheme.IsChecked == true;
            lblThemeState.Text = dark ? "Dark" : "Light";
            app.Settings.Theme = dark ? AppThemeMode.Dark : AppThemeMode.Light;
            ThemeService.Apply(app.Settings.Theme);
            fileBorder.Background = FindBrush("PanelBrush");
            CheckVerification();
            app.SaveSettings();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (hashCancellation != null)
            {
                hashCancellation.Cancel();
                hashCancellation.Dispose();
            }
            WindowPlacementService.Save(this, app.Settings.MainWindow);
            app.SaveSettings();
        }
    }
}
