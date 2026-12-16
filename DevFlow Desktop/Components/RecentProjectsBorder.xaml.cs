using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DevFlow_Desktop.Models;

namespace DevFlow_Desktop.Components
{
    public partial class RecentProjectsBorder : UserControl
    {
        public static readonly DependencyProperty ProjectsProperty =
            DependencyProperty.Register(nameof(Projects), typeof(IEnumerable<ProjectItem>),
                typeof(RecentProjectsBorder), new PropertyMetadata(null));

        public IEnumerable<ProjectItem> Projects
        {
            get => (IEnumerable<ProjectItem>)GetValue(ProjectsProperty);
            set => SetValue(ProjectsProperty, value);
        }

        public event EventHandler AllProjectsClicked;

        public RecentProjectsBorder()
        {
            InitializeComponent();
        }

        private void AllProjects_Click(object sender, RoutedEventArgs e) =>
            AllProjectsClicked?.Invoke(this, EventArgs.Empty);
    }
}
