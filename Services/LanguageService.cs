using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;

namespace VoiceHelper.Services
{
	public class LanguageService
	{
		public class LanguageInfo
		{
			public CultureInfo Culture { get; set; } = null!;
			public string DisplayName { get; set; } = string.Empty;
			public bool IsInstalled { get; set; }
		}

		public List<LanguageInfo> GetAvailableLanguages()
		{
			var languages = new List<LanguageInfo>();
			var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();

			// Получаем все установленные языки
			foreach (RecognizerInfo recognizer in installedRecognizers)
			{
				languages.Add(new LanguageInfo
				{
					Culture = recognizer.Culture,
					DisplayName = recognizer.Culture.DisplayName,
					IsInstalled = true
				});
			}

			// Добавляем популярные языки, которые могут быть не установлены
			var popularLanguages = new[]
			{
				new CultureInfo("ru-RU"),
				new CultureInfo("en-US"),
				new CultureInfo("en-GB"),
				new CultureInfo("de-DE"),
				new CultureInfo("fr-FR"),
				new CultureInfo("es-ES")
			};

			foreach (var culture in popularLanguages)
			{
				if (!languages.Any(l => l.Culture.Name == culture.Name))
				{
					languages.Add(new LanguageInfo
					{
						Culture = culture,
						DisplayName = culture.DisplayName,
						IsInstalled = false
					});
				}
			}

			return languages.OrderBy(l => l.DisplayName).ToList();
		}

		public CultureInfo? GetCurrentLanguage()
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\VoiceHelper");
				var languageCode = key?.GetValue("LanguageCode") as string;
				if (!string.IsNullOrEmpty(languageCode))
				{
					return new CultureInfo(languageCode);
				}
			}
			catch
			{
				// Игнорируем ошибки
			}

			// Возвращаем первый доступный язык или русский по умолчанию
			var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
			foreach (RecognizerInfo recognizer in installedRecognizers)
			{
				if (recognizer.Culture.Name == "ru-RU" || recognizer.Culture.TwoLetterISOLanguageName == "ru")
				{
					return recognizer.Culture;
				}
			}

			return installedRecognizers.Count > 0 ? installedRecognizers[0].Culture : null;
		}

		public void SaveLanguage(CultureInfo culture)
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\VoiceHelper");
				key?.SetValue("LanguageCode", culture.Name);
			}
			catch
			{
				// Игнорируем ошибки сохранения
			}
		}

		public bool IsLanguageInstalled(CultureInfo culture)
		{
			var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
			return installedRecognizers.Any(r => r.Culture.Name == culture.Name);
		}

		public void OpenLanguageSettings()
		{
			try
			{
				// Открываем настройки Windows для установки языков
				System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
				{
					FileName = "ms-settings:speech",
					UseShellExecute = true
				});
			}
			catch
			{
				// Если не удалось открыть через URI, пробуем через панель управления
				try
				{
					System.Diagnostics.Process.Start("control", "intl.cpl");
				}
				catch
				{
					// Игнорируем ошибки
				}
			}
		}
	}
}
