using System.Windows;
using System.Windows.Controls;

namespace VoiceHelper.Controls
{
	public partial class GlassPanel : UserControl
	{
		public static new readonly DependencyProperty ContentProperty =
			DependencyProperty.Register(nameof(Content), typeof(object), typeof(GlassPanel));

		public new object Content
		{
			get => GetValue(ContentProperty);
			set => SetValue(ContentProperty, value);
		}

		public GlassPanel()
		{
			InitializeComponent();
		}
	}
}
