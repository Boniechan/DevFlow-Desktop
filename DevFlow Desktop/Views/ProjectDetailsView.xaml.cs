using System;
using System.Windows;
using System.Windows.Controls;

namespace DevFlow_Desktop.Views
{
    /// <summary>
    /// Interaction logic for ProjectDetailsView.xaml
    /// </summary>
    public partial class ProjectDetailsView : UserControl
    {
        private readonly ProjectItemViewModel _project;

        public event Action BackToProjectsRequested;
        public event Action<ProjectItemViewModel> EditProjectRequested;

        public ProjectDetailsView()
            : this(new ProjectItemViewModel())
        {
        }

        public ProjectDetailsView(ProjectItemViewModel project)
        {
            InitializeComponent();
            _project = project;
            DataContext = project;
        }

        private void BackToProjects_Click(object sender, RoutedEventArgs e)
        {
            BackToProjectsRequested?.Invoke();
        }

        private void EditProject_Click(object sender, RoutedEventArgs e)
        {
            EditProjectRequested?.Invoke(_project);
        }
    }
}
