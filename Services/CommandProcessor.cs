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

		public CommandProcessor(SettingsService settingsService)
		{
			_settingsService = settingsService;
			_gameLauncher = new GameLauncher(settingsService);
		}

		public async Task ProcessCommandAsync(string command)
		{
			await Task.Run(() =>
			{
				command = command.ToLower().Trim();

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
