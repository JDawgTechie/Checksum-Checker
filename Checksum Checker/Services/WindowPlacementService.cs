using System;
using System.Windows;
using ChecksumChecker.Models;

namespace ChecksumChecker.Services
{
    public static class WindowPlacementService
    {
        public static void Restore(Window window, WindowPlacement placement)
        {
            if (placement == null) return;
            window.Width = Math.Min(window.MaxWidth, Math.Max(window.MinWidth, placement.Width));
            if (IsVisible(placement, window.Height))
            {
                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Left = placement.Left;
                window.Top = placement.Top;
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }
        }

        public static void Save(Window window, WindowPlacement placement)
        {
            Rect bounds = window.WindowState == WindowState.Normal
                ? new Rect(window.Left, window.Top, window.Width, window.Height)
                : window.RestoreBounds;
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            placement.Left = bounds.Left;
            placement.Top = bounds.Top;
            placement.Width = bounds.Width;
        }

        private static bool IsVisible(WindowPlacement placement, double windowHeight)
        {
            Rect saved = new Rect(placement.Left, placement.Top, Math.Max(100, placement.Width), Math.Max(100, windowHeight));
            Rect desktop = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
            Rect intersection = Rect.Intersect(saved, desktop);
            return !intersection.IsEmpty && intersection.Width >= 80 && intersection.Height >= 80;
        }
    }
}
