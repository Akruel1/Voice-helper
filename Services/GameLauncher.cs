using System;
using System.IO;
using System.Diagnostics;
using System.Linq;

namespace VoiceHelper.Services
{
	public class GameLauncher
	{
		private readonly SettingsService _settingsService;

		public GameLauncher(SettingsService settingsService)
		{
			_settingsService = settingsService;
		}

		public void LaunchGame(string gameName)
		{
			var libraryPath = _settingsService.GetLibraryPath();
			if (string.IsNullOrEmpty(libraryPath) || !Directory.Exists(libraryPath))
			{
				throw new Exception("Папка библиотеки игр не выбрана или не существует");
			}

			// Нормализуем название игры (убираем лишние пробелы, приводим к нижнему регистру для поиска)
			var normalizedName = gameName.ToLower().Trim();

			// Ищем .exe файлы в папке библиотеки
			var exeFiles = Directory.GetFiles(libraryPath, "*.exe", SearchOption.AllDirectories);

			// Ищем файл, имя которого содержит название игры
			var matchingFile = exeFiles.FirstOrDefault(file =>
			{
				var fileName = Path.GetFileNameWithoutExtension(file).ToLower();
				return fileName.Contains(normalizedName) || normalizedName.Contains(fileName);
			});

			if (matchingFile == null)
			{
				throw new Exception($"Игра '{gameName}' не найдена в библиотеке");
			}

			try
			{
				var processStartInfo = new ProcessStartInfo
				{
					FileName = matchingFile,
					UseShellExecute = true,
					WorkingDirectory = Path.GetDirectoryName(matchingFile)
				};

				Process.Start(processStartInfo);
			}
			catch (Exception ex)
			{
				throw new Exception($"Не удалось запустить игру: {ex.Message}", ex);
			}
		}
	}
}
