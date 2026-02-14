using System;
using System.Windows;
using System.Windows.Media;
using System.Linq;
using VoiceHelper.Services;
using VoiceHelper.Controls;
using WinForms = System.Windows.Forms;

namespace VoiceHelper
{
	public partial class MainWindow : Window
	{
		private VoiceService? _voiceService;
		private CommandProcessor? _commandProcessor;
		private SettingsService? _settingsService;
		private ThemeService? _themeService;
		private LanguageService? _languageService;
		private OverlayWindow? _overlayWindow;

		public MainWindow()
		{
			try
			{
				InitializeComponent();
				InitializeServices();
				LoadSettings();
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Ошибка при инициализации главного окна:\n{ex.Message}\n\n{ex.StackTrace}", 
					"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				throw;
			}
		}

		private void InitializeServices()
		{
			_settingsService = new SettingsService();
			_themeService = new ThemeService();
			_languageService = new LanguageService();
			_commandProcessor = new CommandProcessor(_settingsService);
			_voiceService = new VoiceService();
			_voiceService.SetLanguageService(_languageService);

			_voiceService.CommandRecognized += VoiceService_CommandRecognized;
			_voiceService.StatusChanged += VoiceService_StatusChanged;
		}

		private void LoadSettings()
		{
			if (_settingsService == null || _themeService == null || _languageService == null) return;

			// Загружаем тему
			_themeService.LoadTheme();
			UpdateThemeComboBox();

			// Загружаем путь библиотеки
			var libraryPath = _settingsService.GetLibraryPath();
			if (!string.IsNullOrEmpty(libraryPath))
			{
				LibraryPathText.Text = libraryPath;
			}

			// Загружаем язык
			LoadLanguages();
			var currentLanguage = _languageService.GetCurrentLanguage();
			if (currentLanguage != null)
			{
				var languageInfo = _languageService.GetAvailableLanguages()
					.FirstOrDefault(l => l.Culture.Name == currentLanguage.Name);
				if (languageInfo != null)
				{
					LanguageComboBox.SelectedItem = languageInfo;
				}
			}

			// Загружаем состояние оверлея
			var overlayEnabled = _settingsService.IsOverlayEnabled();
			if (overlayEnabled)
			{
				EnableOverlay();
			}
		}

		private void LoadLanguages()
		{
			if (_languageService == null) return;

			var languages = _languageService.GetAvailableLanguages();
			LanguageComboBox.ItemsSource = languages;
			
			// Выбираем первый установленный язык
			var installedLanguage = languages.FirstOrDefault(l => l.IsInstalled);
			if (installedLanguage != null)
			{
				LanguageComboBox.SelectedItem = installedLanguage;
			}
		}

		private void UpdateThemeComboBox()
		{
			if (_themeService == null) return;

			foreach (System.Windows.Controls.ComboBoxItem item in ThemeComboBox.Items)
			{
				if (item.Tag?.ToString() == _themeService.CurrentTheme.ToString())
				{
					ThemeComboBox.SelectedItem = item;
					break;
				}
			}
		}

		private void VoiceService_StatusChanged(object? sender, bool isListening)
		{
			Dispatcher.Invoke(() =>
			{
				MicButton.IsListening = isListening;
				
				if (isListening)
				{
					StatusText.Text = "Слушает...";
					StartButton.IsEnabled = false;
					StopButton.IsEnabled = true;
					
					if (_overlayWindow != null)
					{
						_overlayWindow.SetListeningState();
					}
				}
				else
				{
					StatusText.Text = "Готов к прослушиванию";
					StartButton.IsEnabled = true;
					StopButton.IsEnabled = false;
					
					if (_overlayWindow != null)
					{
						_overlayWindow.SetIdleState();
					}
				}
			});
		}

		private void VoiceService_CommandRecognized(object? sender, string command)
		{
			Dispatcher.Invoke(() =>
			{
				AddLog($"🎤 Распознано: {command}", LogType.Command);
			});

			if (_commandProcessor != null)
			{
				Dispatcher.Invoke(async () =>
				{
					try
					{
						await _commandProcessor.ProcessCommandAsync(command);
						Dispatcher.Invoke(() =>
						{
							AddLog($"✓ Выполнено: {command}", LogType.Success);
						});
					}
					catch (Exception ex)
					{
						Dispatcher.Invoke(() =>
						{
							AddLog($"✗ Ошибка: {ex.Message}", LogType.Error);
							MicButton.SetErrorState();
							if (_overlayWindow != null)
							{
								_overlayWindow.SetErrorState();
							}
						});
					}
				});
			}
		}

		private enum LogType
		{
			Command,
			Success,
			Error,
			Info,
			Warning
		}

		private void AddLog(string message, LogType type = LogType.Info)
		{
			var timestamp = DateTime.Now.ToString("HH:mm:ss");
			Color textColor;
			
			switch (type)
			{
				case LogType.Command:
					textColor = (Color)ColorConverter.ConvertFromString("#00BFFF");
					break;
				case LogType.Success:
					textColor = (Color)ColorConverter.ConvertFromString("#00FF88");
					break;
				case LogType.Error:
					textColor = (Color)ColorConverter.ConvertFromString("#FF3366");
					break;
				case LogType.Warning:
					textColor = (Color)ColorConverter.ConvertFromString("#FFA726");
					break;
				default:
					textColor = Colors.White;
					break;
			}
			
			// Сохраняем текущий цвет
			var currentColor = LogTextBox.Foreground as SolidColorBrush ?? new SolidColorBrush(Colors.White);
			
			// Устанавливаем цвет для нового текста
			LogTextBox.Foreground = new SolidColorBrush(textColor);
			var formattedMessage = $"[{timestamp}] {message}\r\n";
			LogTextBox.AppendText(formattedMessage);
			
			// Возвращаем цвет по умолчанию
			LogTextBox.Foreground = currentColor;
			
			LogTextBox.ScrollToEnd();
		}

		private void StartButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				_voiceService?.StartListening();
			}
			catch (Exception ex)
			{
				AddLog($"✗ Ошибка запуска: {ex.Message}", LogType.Error);
				System.Windows.MessageBox.Show($"Не удалось запустить прослушивание:\n{ex.Message}", 
					"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void StopButton_Click(object sender, RoutedEventArgs e)
		{
			_voiceService?.StopListening();
		}

		private void SelectFolderButton_Click(object sender, RoutedEventArgs e)
		{
			var dialog = new System.Windows.Forms.FolderBrowserDialog();
			dialog.Description = "Выберите папку с библиотекой игр";

			if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				var path = dialog.SelectedPath;
				LibraryPathText.Text = path.Length > 20 ? path.Substring(0, 17) + "..." : path;
				_settingsService?.SaveLibraryPath(path);
				AddLog($"✓ Библиотека: {path}", LogType.Success);
			}
		}

		private void LanguageComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (LanguageComboBox.SelectedItem is LanguageService.LanguageInfo languageInfo)
			{
				if (!languageInfo.IsInstalled)
				{
					InstallLanguageButton.Visibility = Visibility.Visible;
					AddLog($"⚠ Язык {languageInfo.DisplayName} не установлен", LogType.Warning);
				}
				else
				{
					InstallLanguageButton.Visibility = Visibility.Collapsed;
					_languageService?.SaveLanguage(languageInfo.Culture);
					
					// Перезапускаем распознавание, если оно активно
					if (_voiceService != null)
					{
						var wasListening = false;
						try
						{
							_voiceService.StopListening();
							wasListening = true;
						}
						catch { }
						
						if (wasListening)
						{
							try
							{
								_voiceService.StartListening();
								AddLog($"✓ Язык: {languageInfo.DisplayName}", LogType.Success);
							}
							catch (Exception ex)
							{
								AddLog($"✗ Ошибка: {ex.Message}", LogType.Error);
							}
						}
					}
				}
			}
		}

		private void InstallLanguageButton_Click(object sender, RoutedEventArgs e)
		{
			_languageService?.OpenLanguageSettings();
			AddLog("⚙ Открыты настройки Windows", LogType.Info);
		}

		private void ThemeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (ThemeComboBox.SelectedItem is System.Windows.Controls.ComboBoxItem item)
			{
				var themeName = item.Tag?.ToString();
				if (themeName == "Dark")
				{
					_themeService?.ApplyTheme(ThemeService.Theme.Dark);
				}
				else if (themeName == "Light")
				{
					_themeService?.ApplyTheme(ThemeService.Theme.Light);
				}
			}
		}

		private void EnableOverlayButton_Click(object sender, RoutedEventArgs e)
		{
			EnableOverlay();
		}

		private void DisableOverlayButton_Click(object sender, RoutedEventArgs e)
		{
			DisableOverlay();
		}

		private void EnableOverlay()
		{
			if (_overlayWindow == null)
			{
				_overlayWindow = new OverlayWindow();
				if (_settingsService != null)
				{
					var position = _settingsService.GetOverlayPosition();
					if (position.HasValue)
					{
						_overlayWindow.Left = position.Value.X;
						_overlayWindow.Top = position.Value.Y;
					}
				}
				_overlayWindow.Show();
				_overlayWindow.PositionChanged += OverlayWindow_PositionChanged;
			}

			EnableOverlayButton.IsEnabled = false;
			DisableOverlayButton.IsEnabled = true;
			_settingsService?.SaveOverlayEnabled(true);
		}

		private void DisableOverlay()
		{
			if (_overlayWindow != null)
			{
				_overlayWindow.PositionChanged -= OverlayWindow_PositionChanged;
				_overlayWindow.Close();
				_overlayWindow = null;
			}

			EnableOverlayButton.IsEnabled = true;
			DisableOverlayButton.IsEnabled = false;
			_settingsService?.SaveOverlayEnabled(false);
		}

		private void OverlayWindow_PositionChanged(object? sender, Point position)
		{
			_settingsService?.SaveOverlayPosition(position);
		}

		private void MinimizeButton_Click(object sender, RoutedEventArgs e)
		{
			Hide();
		}

		private void MacrosButton_Click(object sender, RoutedEventArgs e)
		{
			var macroWindow = new MacroWindow();
			macroWindow.Owner = this;
			macroWindow.ShowDialog();
		}

		protected override void OnClosed(EventArgs e)
		{
			_voiceService?.StopListening();
			DisableOverlay();
			base.OnClosed(e);
		}
	}
}
