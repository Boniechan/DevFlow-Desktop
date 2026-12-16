using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DevFlow_Desktop.Models;

namespace DevFlow_Desktop.Components
{
    public partial class UpcomingDeadlinesBorder : UserControl
    {
        public static readonly DependencyProperty DeadlinesProperty =
            DependencyProperty.Register(nameof(Deadlines), typeof(IEnumerable<DeadlineItem>),
                typeof(UpcomingDeadlinesBorder), new PropertyMetadata(null));

        public IEnumerable<DeadlineItem> Deadlines
        {
            get => (IEnumerable<DeadlineItem>)GetValue(DeadlinesProperty);
            set => SetValue(DeadlinesProperty, value);
        }

        public UpcomingDeadlinesBorder()
        {
            InitializeComponent();
        }
    }
}
