using System;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Threading.Tasks;

namespace VoiceHelper.Services
{
	public class VoiceService
	{
		private SpeechRecognitionEngine? _recognizer;
		private bool _isListening;
		private LanguageService? _languageService;

		public event EventHandler<string>? CommandRecognized;
		public event EventHandler<bool>? StatusChanged;

		public void SetLanguageService(LanguageService languageService)
		{
			_languageService = languageService;
		}

		public void StartListening()
		{
			if (_isListening)
				return;

			try
			{
				CultureInfo? targetCulture = null;

				// Используем LanguageService, если доступен
				if (_languageService != null)
				{
					targetCulture = _languageService.GetCurrentLanguage();
				}

				// Если LanguageService не установлен или не вернул язык, используем старую логику
				if (targetCulture == null)
				{
					var installedRecognizers = SpeechRecognitionEngine.InstalledRecognizers();
					
					// Пытаемся найти русский распознаватель
					foreach (RecognizerInfo recognizer in installedRecognizers)
					{
						if (recognizer.Culture.Name == "ru-RU" || recognizer.Culture.TwoLetterISOLanguageName == "ru")
						{
							targetCulture = recognizer.Culture;
							break;
						}
					}

					// Если русский не найден, используем первый доступный
					if (targetCulture == null)
					{
						if (installedRecognizers.Count == 0)
						{
							throw new Exception("Не установлены языковые пакеты распознавания речи. Установите русский языковой пакет через: Параметры Windows → Время и язык → Речь → Добавить язык");
						}
						targetCulture = installedRecognizers[0].Culture;
					}
				}

				_recognizer = new SpeechRecognitionEngine(targetCulture);

				// Создаём грамматику команд в зависимости от языка
				var choices = new Choices();
				bool isRussian = targetCulture.Name == "ru-RU" || targetCulture.TwoLetterISOLanguageName == "ru";

				if (isRussian)
				{
					// Русские команды
					var typeCommand = new GrammarBuilder("печатай");
					typeCommand.AppendDictation();
					choices.Add(typeCommand);

					var launchCommand = new GrammarBuilder("запусти");
					launchCommand.AppendDictation();
					choices.Add(launchCommand);

					choices.Add("открой браузер");
					choices.Add("выключись");
				}
				else
				{
					// Английские команды (fallback)
					var typeCommand = new GrammarBuilder("type");
					typeCommand.AppendDictation();
					choices.Add(typeCommand);

					var launchCommand = new GrammarBuilder("launch");
					launchCommand.AppendDictation();
					choices.Add(launchCommand);

					choices.Add("open browser");
					choices.Add("shutdown");
					choices.Add("exit");
				}

				var grammarBuilder = new GrammarBuilder(choices);
				var grammar = new Grammar(grammarBuilder);
				_recognizer.LoadGrammar(grammar);

				_recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
				_recognizer.SpeechRecognitionRejected += Recognizer_SpeechRecognitionRejected;

				_recognizer.SetInputToDefaultAudioDevice();
				_recognizer.RecognizeAsync(RecognizeMode.Multiple);

				_isListening = true;
				StatusChanged?.Invoke(this, true);
			}
			catch (Exception ex)
			{
				// Проверяем, если это ошибка отсутствия распознавателя
				if (ex.Message.Contains("No recognizer") || ex.Message.Contains("recognizer of the required ID"))
				{
					throw new Exception("Русский языковой пакет распознавания речи не установлен.\n\n" +
						"Для установки:\n" +
						"1. Откройте Параметры Windows\n" +
						"2. Перейдите в: Время и язык → Речь\n" +
						"3. Добавьте русский язык или установите языковой пакет\n\n" +
						$"Доступные языки: {GetAvailableLanguages()}", ex);
				}
				throw new Exception($"Ошибка инициализации распознавания речи: {ex.Message}", ex);
			}
		}

		private string GetAvailableLanguages()
		{
			try
			{
				var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
				if (recognizers.Count == 0)
					return "Нет установленных языков";

				return string.Join(", ", recognizers.Cast<RecognizerInfo>().Select(r => r.Culture.DisplayName));
			}
			catch
			{
				return "Не удалось определить";
			}
		}

		public void StopListening()
		{
			if (!_isListening)
				return;

			try
			{
				if (_recognizer != null)
				{
					_recognizer.RecognizeAsyncStop();
					_recognizer.SpeechRecognized -= Recognizer_SpeechRecognized;
					_recognizer.SpeechRecognitionRejected -= Recognizer_SpeechRecognitionRejected;
					_recognizer.Dispose();
					_recognizer = null;
				}

				_isListening = false;
				StatusChanged?.Invoke(this, false);
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка остановки распознавания речи: {ex.Message}", ex);
			}
		}

		private void Recognizer_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
		{
			var command = e.Result.Text;
			CommandRecognized?.Invoke(this, command);
		}

		private void Recognizer_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
		{
			// Игнорируем отклонённые результаты
		}
	}
}
