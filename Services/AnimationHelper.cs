using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;

namespace VoiceHelper.Services
{
	public static class AnimationHelper
	{
		/// <summary>
		/// Создаёт анимацию пульсации для элемента
		/// </summary>
		public static Storyboard CreatePulseAnimation(FrameworkElement element, double fromScale = 1.0, double toScale = 1.2, double durationSeconds = 1.0)
		{
			var storyboard = new Storyboard();
			storyboard.RepeatBehavior = RepeatBehavior.Forever;
			storyboard.AutoReverse = true;

			var scaleTransform = new ScaleTransform(1.0, 1.0);
			element.RenderTransform = scaleTransform;
			element.RenderTransformOrigin = new Point(0.5, 0.5);

			var scaleXAnimation = new DoubleAnimation
			{
				From = fromScale,
				To = toScale,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			var scaleYAnimation = new DoubleAnimation
			{
				From = fromScale,
				To = toScale,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			Storyboard.SetTarget(scaleXAnimation, scaleTransform);
			Storyboard.SetTargetProperty(scaleXAnimation, new PropertyPath(ScaleTransform.ScaleXProperty));
			Storyboard.SetTarget(scaleYAnimation, scaleTransform);
			Storyboard.SetTargetProperty(scaleYAnimation, new PropertyPath(ScaleTransform.ScaleYProperty));

			storyboard.Children.Add(scaleXAnimation);
			storyboard.Children.Add(scaleYAnimation);

			return storyboard;
		}

		/// <summary>
		/// Создаёт анимацию плавного изменения цвета
		/// </summary>
		public static Storyboard CreateColorAnimation(SolidColorBrush brush, Color toColor, double durationSeconds = 0.3)
		{
			var storyboard = new Storyboard();
			var colorAnimation = new ColorAnimation
			{
				To = toColor,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			Storyboard.SetTarget(colorAnimation, brush);
			Storyboard.SetTargetProperty(colorAnimation, new PropertyPath(SolidColorBrush.ColorProperty));
			storyboard.Children.Add(colorAnimation);

			return storyboard;
		}

		/// <summary>
		/// Создаёт анимацию появления (Fade In)
		/// </summary>
		public static Storyboard CreateFadeInAnimation(UIElement element, double durationSeconds = 0.3)
		{
			var storyboard = new Storyboard();
			var fadeAnimation = new DoubleAnimation
			{
				From = 0,
				To = 1,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			Storyboard.SetTarget(fadeAnimation, element);
			Storyboard.SetTargetProperty(fadeAnimation, new PropertyPath(UIElement.OpacityProperty));
			storyboard.Children.Add(fadeAnimation);

			return storyboard;
		}

		/// <summary>
		/// Создаёт анимацию исчезновения (Fade Out)
		/// </summary>
		public static Storyboard CreateFadeOutAnimation(UIElement element, double durationSeconds = 0.3)
		{
			var storyboard = new Storyboard();
			var fadeAnimation = new DoubleAnimation
			{
				From = 1,
				To = 0,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			Storyboard.SetTarget(fadeAnimation, element);
			Storyboard.SetTargetProperty(fadeAnimation, new PropertyPath(UIElement.OpacityProperty));
			storyboard.Children.Add(fadeAnimation);

			return storyboard;
		}

		/// <summary>
		/// Создаёт анимацию свечения (Glow)
		/// </summary>
		public static Storyboard CreateGlowAnimation(FrameworkElement element, double fromBlur = 10, double toBlur = 20, double durationSeconds = 1.0)
		{
			var storyboard = new Storyboard();
			storyboard.RepeatBehavior = RepeatBehavior.Forever;
			storyboard.AutoReverse = true;

			var dropShadow = new DropShadowEffect
			{
				Color = Colors.Cyan,
				BlurRadius = fromBlur,
				ShadowDepth = 0,
				Opacity = 0.8
			};
			element.Effect = dropShadow;

			var blurAnimation = new DoubleAnimation
			{
				From = fromBlur,
				To = toBlur,
				Duration = TimeSpan.FromSeconds(durationSeconds),
				EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
			};

			Storyboard.SetTarget(blurAnimation, dropShadow);
			Storyboard.SetTargetProperty(blurAnimation, new PropertyPath(DropShadowEffect.BlurRadiusProperty));
			storyboard.Children.Add(blurAnimation);

			return storyboard;
		}
	}
}
