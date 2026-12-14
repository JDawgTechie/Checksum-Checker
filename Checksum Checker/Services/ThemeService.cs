using System.Windows;
using System.Windows.Media;
using AppThemeMode = ChecksumChecker.Models.ThemeMode;

namespace ChecksumChecker.Services
{
    public static class ThemeService
    {
        public static void Apply(AppThemeMode mode)
        {
            bool dark = mode == AppThemeMode.Dark;
            SetBrush("InkBrush", dark ? "#EDF0F3" : "#1F2937");
            SetBrush("MutedBrush", dark ? "#A7AFB9" : "#6B7280");
            SetBrush("SurfaceBrush", dark ? "#191C20" : "#F8FAFC");
            SetBrush("PanelBrush", dark ? "#22262C" : "#FFFFFF");
            SetBrush("LineBrush", dark ? "#383E46" : "#D9E1EC");
            SetBrush("TextControlBrush", dark ? "#1B1F24" : "#F8FAFC");
            SetBrush("QuietButtonBrush", dark ? "#2A2F36" : "#EEF2F7");
            SetBrush("QuietButtonHoverBrush", dark ? "#323840" : "#E2E8F0");
            SetBrush("QuietButtonBorderBrush", dark ? "#383E46" : "#D6DEE9");
            SetBrush("DisabledRowBrush", dark ? "#1E2227" : "#F5F7FA");
            SetBrush("SuccessRowBrush", dark ? "#176B4D" : "#66C989");
            SetBrush("SuccessFlashBrush", dark ? "#247B55" : "#46B875");
            SetBrush("CopyFlashBrush", dark ? "#365D8C" : "#8CB9EB");
            SetBrush("DangerRowBrush", dark ? "#43292D" : "#FDE7E9");
            SetBrush("DangerFlashBrush", dark ? "#5E3036" : "#F9CDD3");
            SetBrush("DangerBrush", dark ? "#F08B94" : "#B91C1C");
        }

        private static void SetBrush(string key, string value)
        {
            Application.Current.Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));
        }

    }
}
