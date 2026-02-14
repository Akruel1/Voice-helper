using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using VoiceHelper.Services;
using System.Windows.Controls;

namespace VoiceHelper
{
	public partial class MacroWindow : Window
	{
		private MacroService? _macroService;
		private List<MacroService.Macro> _macros = new List<MacroService.Macro>();

		public MacroWindow()
		{
			InitializeComponent();
			_macroService = new MacroService();
			LoadMacros();
		}

		private void LoadMacros()
		{
			if (_macroService == null) return;
			_macros = _macroService.GetMacros();
			MacrosListBox.ItemsSource = _macros.Select(m => new MacroViewModel(m));
		}

		private void AddMacroButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var dialog = new AddMacroDialog();
				if (dialog.ShowDialog() == true && dialog.Macro != null)
				{
					_macroService?.AddMacro(dialog.Macro);
					LoadMacros();
				}
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Ошибка при добавлении макроса:\n{ex.Message}", 
					"Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private void DeleteMacroButton_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button button && button.Tag is string triggerWord)
			{
				_macroService?.RemoveMacro(triggerWord);
				LoadMacros();
			}
		}

		private void CloseButton_Click(object sender, RoutedEventArgs e)
		{
			Close();
		}

		private class MacroViewModel
		{
			public string TriggerWord { get; set; } = string.Empty;
			public string Type { get; set; } = string.Empty;
			public string DisplayText { get; set; } = string.Empty;

			public MacroViewModel(MacroService.Macro macro)
			{
				TriggerWord = macro.TriggerWord;
				Type = macro.Type == MacroService.MacroType.Launch ? "Запуск" : "Печать";
				DisplayText = macro.Type == MacroService.MacroType.Launch 
					? macro.ProgramPath 
					: (macro.SpecialKey.HasValue ? macro.SpecialKey.ToString() ?? string.Empty : macro.TextToType);
			}
		}
	}
}
