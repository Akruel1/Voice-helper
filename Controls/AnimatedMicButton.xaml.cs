using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace VoiceHelper.Controls
{
	public partial class AnimatedMicButton : UserControl
	{
		private Storyboard? _pulseAnimation;
		private Storyboard? _wave1Animation;
		private Storyboard? _wave2Animation;

		public static readonly DependencyProperty IsListeningProperty =
			DependencyProperty.Register(nameof(IsListening), typeof(bool), typeof(AnimatedMicButton),
				new PropertyMetadata(false, OnIsListeningChanged));

		public bool IsListening
		{
			get => (bool)GetValue(IsListeningProperty);
			set => SetValue(IsListeningProperty, value);
		}

		public AnimatedMicButton()
		{
			InitializeComponent();
			_pulseAnimation = (Storyboard)Resources["PulseAnimation"];
			_wave1Animation = (Storyboard)Resources["Wave1Animation"];
			_wave2Animation = (Storyboard)Resources["Wave2Animation"];
		}

		private static void OnIsListeningChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is AnimatedMicButton control)
			{
				control.UpdateState((bool)e.NewValue);
			}
		}

		private void UpdateState(bool isListening)
		{
			if (isListening)
			{
				// Зелёный цвет при прослушивании
				var greenColor = Color.FromRgb(0x00, 0xFF, 0x88);
				CircleStrokeBrush.Color = greenColor;
				GlowEffect.Color = greenColor;
				Wave1Brush.Color = greenColor;
				Wave2Brush.Color = greenColor;
				
				_pulseAnimation?.Begin();
				_wave1Animation?.Begin();
				_wave2Animation?.Begin();
			}
			else
			{
				// Голубой цвет в покое
				var cyanColor = Color.FromRgb(0x00, 0xD9, 0xFF);
				CircleStrokeBrush.Color = cyanColor;
				GlowEffect.Color = cyanColor;
				Wave1Brush.Color = cyanColor;
				Wave2Brush.Color = cyanColor;
				
				_pulseAnimation?.Stop();
				_wave1Animation?.Stop();
				_wave2Animation?.Stop();
			}
		}

		public void SetErrorState()
		{
			var redColor = Color.FromRgb(0xFF, 0x33, 0x66);
			CircleStrokeBrush.Color = redColor;
			GlowEffect.Color = redColor;
			_pulseAnimation?.Begin();
		}
	}
}
