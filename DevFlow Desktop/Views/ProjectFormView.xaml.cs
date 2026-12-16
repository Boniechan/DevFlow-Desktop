using System;
using System.Windows;
using System.Windows.Controls;

namespace DevFlow_Desktop.Views
{
    public partial class ProjectFormView : UserControl
    {
        private readonly ProjectItemViewModel _project;

        public event Action CancelRequested;
        public event Action<ProjectItemViewModel> SaveRequested;

        public ProjectFormView()
            : this(new ProjectItemViewModel())
        {
        }

        public ProjectFormView(ProjectItemViewModel project)
        {
            InitializeComponent();
            _project = project;
            DataContext = project;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            CancelRequested?.Invoke();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveRequested?.Invoke(_project);
        }
    }
}
