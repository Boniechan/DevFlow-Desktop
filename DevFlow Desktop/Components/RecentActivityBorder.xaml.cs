using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DevFlow_Desktop.Models;

namespace DevFlow_Desktop.Components
{
    public partial class RecentActivityBorder : UserControl
    {
        public static readonly DependencyProperty ActivitiesProperty =
            DependencyProperty.Register(nameof(Activities), typeof(IEnumerable<ActivityItem>),
                typeof(RecentActivityBorder), new PropertyMetadata(null));

        public IEnumerable<ActivityItem> Activities
        {
            get => (IEnumerable<ActivityItem>)GetValue(ActivitiesProperty);
            set => SetValue(ActivitiesProperty, value);
        }

        public RecentActivityBorder()
        {
            InitializeComponent();
        }
    }
}
