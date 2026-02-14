using System;
using System.Windows;
using System.Windows.Media;

namespace VoiceHelper.Services
{
	public class ThemeService
	{
		private const string RegistryKey = @"Software\VoiceHelper";
		private const string ThemeKey = "Theme";
		private const string AccentColorKey = "AccentColor";

		public enum Theme
		{
			Dark,
			Light
		}

		public Theme CurrentTheme { get; private set; } = Theme.Dark;

		public void ApplyTheme(Theme theme)
		{
			CurrentTheme = theme;
			SaveTheme(theme);

			var app = Application.Current;
			if (app == null) return;

			// Применяем тему через ResourceDictionary
			app.Resources.MergedDictionaries.Clear();
			var themeDict = new ResourceDictionary();
			themeDict.Source = new Uri("pack://application:,,,/Themes/ModernTheme.xaml");
			app.Resources.MergedDictionaries.Add(themeDict);

			// Устанавливаем цвет фона окна
			foreach (Window window in app.Windows)
			{
				if (window is MainWindow mainWindow)
				{
					mainWindow.Background = new SolidColorBrush(theme == Theme.Dark 
						? Color.FromRgb(0x1E, 0x1E, 0x1E) 
						: Color.FromRgb(0xF5, 0xF5, 0xF5));
				}
			}
		}

		public void LoadTheme()
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryKey);
				var themeValue = key?.GetValue(ThemeKey);
				if (themeValue != null)
				{
					CurrentTheme = (Theme)Convert.ToInt32(themeValue);
				}
			}
			catch
			{
				CurrentTheme = Theme.Dark;
			}

			ApplyTheme(CurrentTheme);
		}

		private void SaveTheme(Theme theme)
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryKey);
				key?.SetValue(ThemeKey, (int)theme);
			}
			catch
			{
				// Игнорируем ошибки сохранения
			}
		}

		public void SetAccentColor(Color color)
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryKey);
				key?.SetValue(AccentColorKey, color.ToString());
			}
			catch
			{
				// Игнорируем ошибки сохранения
			}
		}

		public Color GetAccentColor()
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryKey);
				var colorValue = key?.GetValue(AccentColorKey) as string;
				if (!string.IsNullOrEmpty(colorValue))
				{
					return (Color)ColorConverter.ConvertFromString(colorValue);
				}
			}
			catch
			{
				// Игнорируем ошибки
			}

			return Color.FromRgb(0x00, 0x78, 0xD4); // По умолчанию голубой
		}
	}
}
