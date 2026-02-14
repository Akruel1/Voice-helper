using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace VoiceHelper.Services
{
	public class CommandProcessor
	{
		private readonly SettingsService _settingsService;
		private readonly GameLauncher _gameLauncher;
		private readonly MacroService _macroService;

		public CommandProcessor(SettingsService settingsService)
		{
			_settingsService = settingsService;
			_gameLauncher = new GameLauncher(settingsService);
			_macroService = new MacroService();
		}

		public async Task ProcessCommandAsync(string command)
		{
			await Task.Run(() =>
			{
				command = command.ToLower().Trim();

				// Сначала проверяем пользовательские макросы
				// Ищем триггер-слово в команде (может быть в начале или в середине)
				var allMacros = _macroService.GetMacros();
				foreach (var macro in allMacros)
				{
					var triggerWord = macro.TriggerWord.ToLower().Trim();
					// Проверяем точное совпадение или слово целиком в команде
					if (command == triggerWord || 
						command.StartsWith(triggerWord + " ") || 
						command.EndsWith(" " + triggerWord) ||
						command.Contains(" " + triggerWord + " "))
					{
						ProcessMacro(macro);
						return;
					}
				}

				// Русские команды
				if (command.StartsWith("печатай"))
				{
					ProcessTypeCommand(command, "печатай");
				}
				else if (command.StartsWith("запусти"))
				{
					ProcessLaunchCommand(command, "запусти");
				}
				else if (command.Contains("открой браузер") || command.Contains("открыть браузер"))
				{
					ProcessOpenBrowserCommand();
				}
				else if (command.Contains("выключись") || command.Contains("выключи"))
				{
					ProcessShutdownCommand();
				}
				// Английские команды (fallback)
				else if (command.StartsWith("type"))
				{
					ProcessTypeCommand(command, "type");
				}
				else if (command.StartsWith("launch"))
				{
					ProcessLaunchCommand(command, "launch");
				}
				else if (command.Contains("open browser"))
				{
					ProcessOpenBrowserCommand();
				}
				else if (command.Contains("shutdown") || command.Contains("exit"))
				{
					ProcessShutdownCommand();
				}
			});
		}

		private void ProcessMacro(MacroService.Macro macro)
		{
			try
			{
				if (macro.Type == MacroService.MacroType.Launch)
				{
					if (string.IsNullOrEmpty(macro.ProgramPath))
					{
						throw new Exception("Путь к программе не указан");
					}
					
					if (!System.IO.File.Exists(macro.ProgramPath))
					{
						throw new Exception($"Файл не найден: {macro.ProgramPath}");
					}
					
					var processInfo = new ProcessStartInfo
					{
						FileName = macro.ProgramPath,
						UseShellExecute = true
					};
					
					var directory = System.IO.Path.GetDirectoryName(macro.ProgramPath);
					if (!string.IsNullOrEmpty(directory) && System.IO.Directory.Exists(directory))
					{
						processInfo.WorkingDirectory = directory;
					}
					
					Process.Start(processInfo);
				}
				else if (macro.Type == MacroService.MacroType.Type)
				{
					System.Threading.Thread.Sleep(300);
					
					if (macro.SpecialKey.HasValue)
					{
						ProcessSpecialKey(macro.SpecialKey.Value);
					}
					else if (!string.IsNullOrEmpty(macro.TextToType))
					{
						SendKeys.SendWait(macro.TextToType);
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка выполнения макроса: {ex.Message}", ex);
			}
		}

		private void ProcessSpecialKey(MacroService.SpecialKey key)
		{
			switch (key)
			{
				case MacroService.SpecialKey.Enter:
					SendKeys.SendWait("{ENTER}");
					break;
				case MacroService.SpecialKey.Backspace:
					SendKeys.SendWait("{BACKSPACE}");
					break;
				case MacroService.SpecialKey.Tab:
					SendKeys.SendWait("{TAB}");
					break;
				case MacroService.SpecialKey.Escape:
					SendKeys.SendWait("{ESC}");
					break;
				case MacroService.SpecialKey.Space:
					SendKeys.SendWait(" ");
					break;
			}
		}

		private void ProcessTypeCommand(string command, string prefix)
		{
			try
			{
				// Извлекаем текст после префикса команды
				var text = command.Substring(prefix.Length).Trim();
				if (string.IsNullOrEmpty(text))
					return;

				// Небольшая задержка для переключения фокуса
				System.Threading.Thread.Sleep(300);

				// Отправляем текст через SendKeys
				SendKeys.SendWait(text);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при печати текста: {ex.Message}", ex);
			}
		}

		private void ProcessLaunchCommand(string command, string prefix)
		{
			try
			{
				// Извлекаем название игры после префикса команды
				var gameName = command.Substring(prefix.Length).Trim();
				if (string.IsNullOrEmpty(gameName))
					return;

				_gameLauncher.LaunchGame(gameName);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при запуске игры: {ex.Message}", ex);
			}
		}

		private void ProcessOpenBrowserCommand()
		{
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = "https://google.com",
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при открытии браузера: {ex.Message}", ex);
			}
		}

		private void ProcessShutdownCommand()
		{
			try
			{
				System.Windows.Application.Current.Dispatcher.Invoke(() =>
				{
					System.Windows.Application.Current.Shutdown();
				});
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при выключении: {ex.Message}", ex);
			}
		}
	}
}
