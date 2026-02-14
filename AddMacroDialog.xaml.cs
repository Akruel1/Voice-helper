using System;
using System.Windows;
using Microsoft.Win32;
using VoiceHelper.Services;

namespace VoiceHelper
{
	public partial class AddMacroDialog : Window
	{
		public MacroService.Macro? Macro { get; private set; }

		public AddMacroDialog()
		{
			InitializeComponent();
			
			// Устанавливаем начальный выбор типа команды и показываем соответствующую панель
			if (TypeComboBox != null && TypeComboBox.Items.Count > 0)
			{
				TypeComboBox.SelectedIndex = 0;
				// Показываем панель Launch по умолчанию (уже установлено в XAML)
			}
			
			// Устанавливаем начальное состояние
			if (TextRadioButton != null && TextRadioButton.IsChecked == true)
			{
				if (TextToTypeTextBox != null)
					TextToTypeTextBox.IsEnabled = true;
				if (SpecialKeyComboBox != null)
					SpecialKeyComboBox.IsEnabled = false;
			}
		}

		private void TypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
		{
			if (TypeComboBox?.SelectedItem is System.Windows.Controls.ComboBoxItem item)
			{
				var tag = item.Tag?.ToString();
				if (tag == "Launch")
				{
					if (LaunchPanel != null)
						LaunchPanel.Visibility = Visibility.Visible;
					if (TypePanel != null)
						TypePanel.Visibility = Visibility.Collapsed;
				}
				else if (tag == "Type")
				{
					if (LaunchPanel != null)
						LaunchPanel.Visibility = Visibility.Collapsed;
					if (TypePanel != null)
						TypePanel.Visibility = Visibility.Visible;
				}
			}
		}

		private void TextRadioButton_Checked(object sender, RoutedEventArgs e)
		{
			if (TextToTypeTextBox != null)
				TextToTypeTextBox.IsEnabled = true;
			if (SpecialKeyComboBox != null)
				SpecialKeyComboBox.IsEnabled = false;
		}

		private void SpecialKeyRadioButton_Checked(object sender, RoutedEventArgs e)
		{
			if (TextToTypeTextBox != null)
				TextToTypeTextBox.IsEnabled = false;
			if (SpecialKeyComboBox != null)
				SpecialKeyComboBox.IsEnabled = true;
		}

		private void BrowseProgramButton_Click(object sender, RoutedEventArgs e)
		{
			var dialog = new OpenFileDialog
			{
				Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*",
				Title = "Выберите программу"
			};

			if (dialog.ShowDialog() == true)
			{
				ProgramPathTextBox.Text = dialog.FileName;
			}
		}

		private void AddButton_Click(object sender, RoutedEventArgs e)
		{
			if (TriggerWordTextBox == null)
			{
				System.Windows.MessageBox.Show("Ошибка инициализации формы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			var triggerWord = TriggerWordTextBox.Text.Trim();
			if (string.IsNullOrEmpty(triggerWord))
			{
				System.Windows.MessageBox.Show("Введите слово-триггер", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (TypeComboBox?.SelectedItem is System.Windows.Controls.ComboBoxItem typeItem)
			{
				var macro = new MacroService.Macro
				{
					TriggerWord = triggerWord
				};

				var tag = typeItem.Tag?.ToString();
				if (tag == "Launch")
				{
					if (ProgramPathTextBox == null)
					{
						System.Windows.MessageBox.Show("Ошибка инициализации формы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
						return;
					}
					var programPath = ProgramPathTextBox.Text.Trim();
					if (string.IsNullOrEmpty(programPath))
					{
						System.Windows.MessageBox.Show("Укажите путь к программе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
						return;
					}
					macro.Type = MacroService.MacroType.Launch;
					macro.ProgramPath = programPath;
				}
				else if (tag == "Type")
				{
					macro.Type = MacroService.MacroType.Type;
					
					if (TextRadioButton != null && TextRadioButton.IsChecked == true)
					{
						if (TextToTypeTextBox != null)
							macro.TextToType = TextToTypeTextBox.Text;
					}
					else if (SpecialKeyRadioButton != null && SpecialKeyRadioButton.IsChecked == true)
					{
						if (SpecialKeyComboBox?.SelectedItem is System.Windows.Controls.ComboBoxItem keyItem)
						{
							var keyTag = keyItem.Tag?.ToString();
							if (Enum.TryParse<MacroService.SpecialKey>(keyTag, out var specialKey))
							{
								macro.SpecialKey = specialKey;
							}
						}
					}
				}

				Macro = macro;
				DialogResult = true;
				Close();
			}
			else
			{
				System.Windows.MessageBox.Show("Выберите тип команды", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}

		private void CancelButton_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
			Close();
		}
	}
}
