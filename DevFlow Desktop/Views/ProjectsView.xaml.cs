using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace DevFlow_Desktop.Views
{
    /// <summary>
    /// Interaction logic for ProjectsView.xaml
    /// </summary>
    public partial class ProjectsView : UserControl
    {
        private ObservableCollection<ProjectItemViewModel> _projects;

        public ProjectsView()
        {
            InitializeComponent();
            InitializeProjectsList();
        }

        private Brush Res(string key) => (Brush)FindResource(key);

        private void InitializeProjectsList()
        {
            _projects = new ObservableCollection<ProjectItemViewModel>
            {
                new ProjectItemViewModel
                {
                    ProjectName = "Website Redesign",
                    Manager = "Morgan Reed",
                    TeamCount = 4,
                    Progress = 75,
                    Status = "In Progress",
                    DueDate = new DateTime(2026, 12, 22)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "Mobile App Development",
                    Manager = "Alex Carter",
                    TeamCount = 6,
                    Progress = 45,
                    Status = "In Progress",
                    DueDate = new DateTime(2027, 1, 15)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "Marketing Campaign",
                    Manager = "Sarah Chen",
                    TeamCount = 3,
                    Progress = 100,
                    Status = "Completed",
                    DueDate = new DateTime(2026, 12, 10)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "CRM Integration",
                    Manager = "Jordan Lee",
                    TeamCount = 5,
                    Progress = 20,
                    Status = "On Hold",
                    DueDate = new DateTime(2027, 2, 5)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "API Refactoring",
                    Manager = "Chris Davis",
                    TeamCount = 4,
                    Progress = 60,
                    Status = "In Progress",
                    DueDate = new DateTime(2026, 12, 28)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "Security Audit",
                    Manager = "Taylor Kim",
                    TeamCount = 3,
                    Progress = 30,
                    Status = "On Hold",
                    DueDate = new DateTime(2027, 1, 20)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "Database Optimization",
                    Manager = "Morgan Reed",
                    TeamCount = 2,
                    Progress = 85,
                    Status = "In Progress",
                    DueDate = new DateTime(2026, 12, 25)
                },
                new ProjectItemViewModel
                {
                    ProjectName = "Documentation Update",
                    Manager = "Alex Carter",
                    TeamCount = 2,
                    Progress = 100,
                    Status = "Completed",
                    DueDate = new DateTime(2026, 12, 8)
                }
            };

            ProjectsList.ItemsSource = _projects;
        }

        private void CreateProject_Click(object sender, RoutedEventArgs e)
        {
            CreateProjectRequested?.Invoke();
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string filter)
            {
                ResetFilterButtons();

                switch (filter)
                {
                    case "All":
                        FilterAllBtn.Foreground = Res("CyanBrush");
                        break;
                    case "InProgress":
                        FilterInProgressBtn.Foreground = Res("CyanBrush");
                        break;
                    case "Completed":
                        FilterCompletedBtn.Foreground = Res("CyanBrush");
                        break;
                    case "OnHold":
                        FilterOnHoldBtn.Foreground = Res("CyanBrush");
                        break;
                    case "Archived":
                        FilterArchivedBtn.Foreground = Res("CyanBrush");
                        break;
                }

                ApplyFilter(filter);
            }
        }

        private void ResetFilterButtons()
        {
            var textSecondaryBrush = Res("TextSecondaryBrush");
            FilterAllBtn.Foreground = textSecondaryBrush;
            FilterInProgressBtn.Foreground = textSecondaryBrush;
            FilterCompletedBtn.Foreground = textSecondaryBrush;
            FilterOnHoldBtn.Foreground = textSecondaryBrush;
            FilterArchivedBtn.Foreground = textSecondaryBrush;
        }

        private void ApplyFilter(string filter)
        {
            var collectionView = CollectionViewSource.GetDefaultView(_projects);
            if (collectionView != null)
            {
                collectionView.Filter = filter switch
                {
                    "All" => _ => true,
                    "InProgress" => obj => obj is ProjectItemViewModel p && p.Status == "In Progress",
                    "Completed" => obj => obj is ProjectItemViewModel p && p.Status == "Completed",
                    "OnHold" => obj => obj is ProjectItemViewModel p && p.Status == "On Hold",
                    "Archived" => obj => obj is ProjectItemViewModel p && p.Status == "Archived",
                    _ => _ => true
                };
                collectionView.Refresh();
            }
        }

        private void ViewProject_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ProjectItemViewModel project)
                ViewProjectRequested?.Invoke(project);
        }

        private void EditProject_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ProjectItemViewModel project)
                EditProjectRequested?.Invoke(project);
        }

        private void MoreActions_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ProjectItemViewModel project)
            {
                MessageBox.Show($"More actions for: {project.ProjectName}", "Project Actions");
            }
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void ProjectSettings_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ProjectItemViewModel project)
                ProjectSettingsRequested?.Invoke(project);
        }

        public void AddProject(ProjectItemViewModel project)
        {
            _projects.Add(project);
        }

        public void RemoveProject(ProjectItemViewModel project)
        {
            _projects.Remove(project);
        }

        public void RefreshProjects()
        {
            ProjectsList.Items.Refresh();
        }

        public event Action? CreateProjectRequested;
        public event Action<ProjectItemViewModel>? ViewProjectRequested;
        public event Action<ProjectItemViewModel>? EditProjectRequested;
        public event Action<ProjectItemViewModel>? ProjectSettingsRequested;
    }

    public class ProjectItemViewModel
    {
        public string ProjectName { get; set; }
        public string Manager { get; set; }
        public int TeamCount { get; set; }
        public int Progress { get; set; }
        public string Status { get; set; }
        public DateTime DueDate { get; set; }
        public string ProjectDescription { get; set; } =
            "Redesign the company website to improve user experience, accessibility, and overall performance.";
        public string ProjectId { get; set; } = "PRJ-001";
        public string Category { get; set; } = "Web Development";
        public string Priority { get; set; } = "High";
        public DateTime StartDate { get; set; } = new DateTime(2026, 12, 1);
        public ObservableCollection<string> Members { get; set; } = new ObservableCollection<string>();
    }
}
