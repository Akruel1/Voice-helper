using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace VoiceHelper.Services
{
	public class MacroService
	{
		private const string RegistryKey = @"Software\VoiceHelper\Macros";
		private List<Macro> _macros = new List<Macro>();

		public class Macro
		{
			public string TriggerWord { get; set; } = string.Empty;
			public MacroType Type { get; set; }
			public string ProgramPath { get; set; } = string.Empty;
			public string TextToType { get; set; } = string.Empty;
			public SpecialKey? SpecialKey { get; set; }
		}

		public enum MacroType
		{
			Launch,
			Type
		}

		public enum SpecialKey
		{
			Enter,
			Backspace,
			Tab,
			Escape,
			Space
		}

		public List<Macro> GetMacros()
		{
			LoadMacros();
			return _macros;
		}

		public void AddMacro(Macro macro)
		{
			try
			{
				// Проверяем, нет ли уже макроса с таким триггером
				var existing = _macros.FirstOrDefault(m => 
					m.TriggerWord.Equals(macro.TriggerWord, StringComparison.OrdinalIgnoreCase));
				if (existing != null)
				{
					_macros.Remove(existing);
				}
				_macros.Add(macro);
				SaveMacros();
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при добавлении макроса: {ex.Message}", ex);
			}
		}

		public void RemoveMacro(string triggerWord)
		{
			_macros.RemoveAll(m => m.TriggerWord == triggerWord);
			SaveMacros();
		}

		public Macro? FindMacro(string triggerWord)
		{
			return _macros.FirstOrDefault(m => 
				m.TriggerWord.Equals(triggerWord, StringComparison.OrdinalIgnoreCase));
		}

		private void LoadMacros()
		{
			try
			{
				_macros.Clear();
				using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegistryKey);
				if (key == null) return;

				var macroCount = key.GetValue("Count", 0);
				if (macroCount is int count && count > 0)
				{
					for (int i = 0; i < count; i++)
					{
						try
						{
							var macroJson = key.GetValue($"Macro_{i}") as string;
							if (!string.IsNullOrEmpty(macroJson))
							{
								var macro = JsonSerializer.Deserialize<Macro>(macroJson);
								if (macro != null)
								{
									_macros.Add(macro);
								}
							}
						}
						catch
						{
							// Игнорируем невалидные макросы
						}
					}
				}
			}
			catch (Exception)
			{
				// Игнорируем ошибки загрузки - просто начинаем с пустого списка
				_macros.Clear();
			}
		}

		private void SaveMacros()
		{
			try
			{
				using var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegistryKey, true);
				if (key == null) return;

				// Удаляем старые значения
				var valueNames = key.GetValueNames();
				foreach (var name in valueNames)
				{
					if (name.StartsWith("Macro_"))
					{
						try
						{
							key.DeleteValue(name, false);
						}
						catch
						{
							// Игнорируем ошибки удаления
						}
					}
				}

				key.SetValue("Count", _macros.Count, Microsoft.Win32.RegistryValueKind.DWord);

				for (int i = 0; i < _macros.Count; i++)
				{
					try
					{
						var options = new JsonSerializerOptions
						{
							WriteIndented = false,
							DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
						};
						var macroJson = JsonSerializer.Serialize(_macros[i], options);
						key.SetValue($"Macro_{i}", macroJson, Microsoft.Win32.RegistryValueKind.String);
					}
					catch (Exception ex)
					{
						// Логируем ошибку, но продолжаем сохранение остальных
						System.Diagnostics.Debug.WriteLine($"Ошибка сохранения макроса {i}: {ex.Message}");
					}
				}
			}
			catch (Exception ex)
			{
				throw new Exception($"Ошибка при сохранении макросов в реестр: {ex.Message}", ex);
			}
		}
	}
}
