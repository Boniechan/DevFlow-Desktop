using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DevFlow_Desktop.Components
{
    public partial class StatCard : UserControl
    {
        public StatCard()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(StatCard), new PropertyMetadata(""));
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(StatCard), new PropertyMetadata(""));
        public static readonly DependencyProperty CaptionProperty =
            DependencyProperty.Register(nameof(Caption), typeof(string), typeof(StatCard), new PropertyMetadata(""));
        public static readonly DependencyProperty GlyphProperty =
            DependencyProperty.Register(nameof(Glyph), typeof(string), typeof(StatCard), new PropertyMetadata("\uE8B7"));
        public static readonly DependencyProperty AccentProperty =
            DependencyProperty.Register(nameof(Accent), typeof(Brush), typeof(StatCard), new PropertyMetadata(Brushes.Cyan));
        public static readonly DependencyProperty CaptionBrushProperty =
            DependencyProperty.Register(nameof(CaptionBrush), typeof(Brush), typeof(StatCard), new PropertyMetadata(Brushes.Gray));

        public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
        public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
        public string Caption { get => (string)GetValue(CaptionProperty); set => SetValue(CaptionProperty, value); }
        public string Glyph { get => (string)GetValue(GlyphProperty); set => SetValue(GlyphProperty, value); }
        public Brush Accent { get => (Brush)GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
        public Brush CaptionBrush { get => (Brush)GetValue(CaptionBrushProperty); set => SetValue(CaptionBrushProperty, value); }
    }
}
