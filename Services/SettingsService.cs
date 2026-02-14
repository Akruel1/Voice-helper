using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace VoiceHelper.Services
{
	public class SettingsService
	{
		private const string RegistryKey = @"Software\VoiceHelper";
		private const string LibraryPathKey = "LibraryPath";
		private const string OverlayEnabledKey = "OverlayEnabled";
		private const string OverlayXKey = "OverlayX";
		private const string OverlayYKey = "OverlayY";

		public void SaveLibraryPath(string path)
		{
			try
			{
				using var key = Registry.CurrentUser.CreateSubKey(RegistryKey);
				key?.SetValue(LibraryPathKey, path);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка сохранения пути библиотеки: {ex.Message}", ex);
			}
		}

		public string GetLibraryPath()
		{
			try
			{
				using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
				return key?.GetValue(LibraryPathKey) as string ?? string.Empty;
			}
			catch
			{
				return string.Empty;
			}
		}

		public void SaveOverlayEnabled(bool enabled)
		{
			try
			{
				using var key = Registry.CurrentUser.CreateSubKey(RegistryKey);
				key?.SetValue(OverlayEnabledKey, enabled ? 1 : 0);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка сохранения состояния оверлея: {ex.Message}", ex);
			}
		}

		public bool IsOverlayEnabled()
		{
			try
			{
				using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
				var value = key?.GetValue(OverlayEnabledKey);
				return value != null && Convert.ToInt32(value) == 1;
			}
			catch
			{
				return false;
			}
		}

		public void SaveOverlayPosition(Point position)
		{
			try
			{
				using var key = Registry.CurrentUser.CreateSubKey(RegistryKey);
				key?.SetValue(OverlayXKey, position.X);
				key?.SetValue(OverlayYKey, position.Y);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка сохранения позиции оверлея: {ex.Message}", ex);
			}
		}

		public Point? GetOverlayPosition()
		{
			try
			{
				using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
				var xValue = key?.GetValue(OverlayXKey);
				var yValue = key?.GetValue(OverlayYKey);

				if (xValue != null && yValue != null)
				{
					var x = Convert.ToDouble(xValue);
					var y = Convert.ToDouble(yValue);
					return new Point(x, y);
				}
			}
			catch
			{
				// Игнорируем ошибки чтения
			}

			return null;
		}
	}
}
