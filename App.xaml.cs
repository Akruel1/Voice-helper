using System;
using System.Windows;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using WinForms = System.Windows.Forms;

namespace VoiceHelper
{
	public partial class App : System.Windows.Application
	{
		private NotifyIcon? _notifyIcon;
		private MainWindow? _mainWindow;

		protected override void OnStartup(StartupEventArgs e)
		{
			try
			{
				base.OnStartup(e);

				// Создаём иконку в трее
				_notifyIcon = new WinForms.NotifyIcon();
				_notifyIcon.Icon = SystemIcons.Application;
				_notifyIcon.Text = "Voice Helper";
				_notifyIcon.Visible = true;

				// Создаём контекстное меню
				var contextMenu = new WinForms.ContextMenuStrip();
				var showMenuItem = new WinForms.ToolStripMenuItem("Открыть настройки");
				showMenuItem.Click += ShowMenuItem_Click;
				var exitMenuItem = new WinForms.ToolStripMenuItem("Выход");
				exitMenuItem.Click += ExitMenuItem_Click;

				contextMenu.Items.Add(showMenuItem);
				contextMenu.Items.Add(exitMenuItem);
				_notifyIcon.ContextMenuStrip = contextMenu;

				_notifyIcon.DoubleClick += NotifyIcon_DoubleClick;

				// Обработка закрытия окна после загрузки
				this.Activated += App_Activated;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show($"Ошибка при запуске приложения:\n{ex.Message}\n\n{ex.StackTrace}", 
					"Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
				Shutdown();
			}
		}

		private void App_Activated(object? sender, EventArgs e)
		{
			if (_mainWindow == null && MainWindow is MainWindow mainWin)
			{
				_mainWindow = mainWin;
				_mainWindow.Closing += MainWindow_Closing;
				this.Activated -= App_Activated;
			}
		}

		private void NotifyIcon_DoubleClick(object? sender, EventArgs e)
		{
			ShowMainWindow();
		}

		private void ShowMenuItem_Click(object? sender, EventArgs e)
		{
			ShowMainWindow();
		}

		private void ShowMainWindow()
		{
			if (_mainWindow != null)
			{
				_mainWindow.Show();
				_mainWindow.WindowState = WindowState.Normal;
				_mainWindow.Activate();
			}
		}

		private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
		{
			e.Cancel = true;
			if (_mainWindow != null)
			{
				_mainWindow.Hide();
			}
		}

		private void ExitMenuItem_Click(object? sender, EventArgs e)
		{
			_notifyIcon?.Dispose();
			Shutdown();
		}

		protected override void OnExit(ExitEventArgs e)
		{
			_notifyIcon?.Dispose();
			base.OnExit(e);
		}
	}
}
