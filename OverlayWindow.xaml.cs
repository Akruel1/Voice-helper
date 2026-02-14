using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using VoiceHelper.Services;

namespace VoiceHelper
{
	public partial class OverlayWindow : Window
	{
		private bool _isDragging;
		private Point _lastMousePosition;
		private Storyboard? _pulseAnimation;
		private Storyboard? _wave1Animation;
		private Storyboard? _wave2Animation;
		private Storyboard? _wave3Animation;
		private Storyboard? _rotatingRingAnimation;
		private Storyboard? _colorAnimation;

		public event EventHandler<Point>? PositionChanged;

		public OverlayWindow()
		{
			InitializeComponent();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			// Анимация появления
			var fadeIn = (Storyboard)Resources["FadeInAnimation"];
			fadeIn.Begin();
			
			// Получаем анимации
			_pulseAnimation = (Storyboard)Resources["PulseAnimation"];
			_wave1Animation = (Storyboard)Resources["Wave1Animation"];
			_wave2Animation = (Storyboard)Resources["Wave2Animation"];
			_wave3Animation = (Storyboard)Resources["Wave3Animation"];
			_rotatingRingAnimation = (Storyboard)Resources["RotatingRingAnimation"];
		}

		private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			_isDragging = true;
			_lastMousePosition = e.GetPosition(this);
			CaptureMouse();
		}

		private void Window_MouseMove(object sender, MouseEventArgs e)
		{
			if (_isDragging)
			{
				var currentPosition = e.GetPosition(this);
				var deltaX = currentPosition.X - _lastMousePosition.X;
				var deltaY = currentPosition.Y - _lastMousePosition.Y;

				Left += deltaX;
				Top += deltaY;

				PositionChanged?.Invoke(this, new Point(Left, Top));
				
				_lastMousePosition = currentPosition;
			}
		}

		private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			_isDragging = false;
			ReleaseMouseCapture();
		}

		public void SetListeningState()
		{
			Dispatcher.Invoke(() =>
			{
				var greenColor = Color.FromRgb(0x00, 0xFF, 0x88);
				AnimateColorChange(greenColor);
				UpdateWaveColors(greenColor);
				_pulseAnimation?.Begin();
				_wave1Animation?.Begin();
				_wave2Animation?.Begin();
				_wave3Animation?.Begin();
				_rotatingRingAnimation?.Stop();
				AIRing.Opacity = 0;
			});
		}

		public void SetIdleState()
		{
			Dispatcher.Invoke(() =>
			{
				var cyanColor = Color.FromRgb(0x00, 0xD9, 0xFF);
				AnimateColorChange(cyanColor);
				UpdateWaveColors(cyanColor);
				_pulseAnimation?.Stop();
				_wave1Animation?.Stop();
				_wave2Animation?.Stop();
				_wave3Animation?.Stop();
				_rotatingRingAnimation?.Stop();
				AIRing.Opacity = 0;
			});
		}

		public void SetErrorState()
		{
			Dispatcher.Invoke(() =>
			{
				var redColor = Color.FromRgb(0xFF, 0x33, 0x66);
				AnimateColorChange(redColor);
				UpdateWaveColors(redColor);
				_pulseAnimation?.Begin();
				_wave1Animation?.Begin();
				_wave2Animation?.Begin();
				_wave3Animation?.Begin();
				_rotatingRingAnimation?.Stop();
				AIRing.Opacity = 0;
			});
		}

		public void SetThinkingState()
		{
			Dispatcher.Invoke(() =>
			{
				var cyanColor = Color.FromRgb(0x00, 0xD9, 0xFF);
				AnimateColorChange(cyanColor);
				UpdateWaveColors(cyanColor);
				_pulseAnimation?.Begin();
				_wave1Animation?.Begin();
				_wave2Animation?.Begin();
				_wave3Animation?.Begin();
				AIRingBrush.Color = cyanColor;
				AIRing.Opacity = 1;
				_rotatingRingAnimation?.Begin();
			});
		}

		private void AnimateColorChange(Color targetColor)
		{
			_colorAnimation?.Stop();
			_colorAnimation = AnimationHelper.CreateColorAnimation(CircleStrokeBrush, targetColor, 0.3);
			_colorAnimation.Begin();
			
			// Обновляем glow эффект
			GlowEffect.Color = targetColor;
		}

		private void UpdateWaveColors(Color color)
		{
			Wave1Brush.Color = color;
			Wave2Brush.Color = color;
			Wave3Brush.Color = color;
		}
	}
}
