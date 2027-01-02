using DevFlow_Desktop.Components;
using DevFlow_Desktop.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DevFlow_Desktop.Views
{
    public partial class DashboardView : UserControl
    {
        // Master list of tasks (feeds both the "My tasks" border and the Kanban board)
        private List<TaskItem> _tasks = new List<TaskItem>();

        private ProjectsView _projectsView;
        private ProjectItemViewModel _selectedProject;

        public DashboardView()
        {
            InitializeComponent();

            // Skip sample data inside the Visual Studio designer
            if (!DesignerProperties.GetIsInDesignMode(this))
                LoadSampleData();
        }

        private Brush Res(string key) => (Brush)FindResource(key);

        // Replace this with real data from your API / database.
        private void LoadSampleData()
        {
            _tasks = new List<TaskItem>
            {
                new TaskItem { Title = "Finalize onboarding flow",     Project = "Mobile App Redesign", Priority = "High",   Status = "In Progress", Due = "Today" },
                new TaskItem { Title = "Build analytics event schema", Project = "Growth Dashboard",    Priority = "Medium", Status = "To Do",       Due = "Tomorrow" },
                new TaskItem { Title = "QA workspace permissions",     Project = "Platform Core",       Priority = "High",   Status = "To Do",       Due = "Oct 24", IsOverdue = true },
                new TaskItem { Title = "Publish sprint release notes", Project = "Developer Portal",    Priority = "Low",    Status = "Completed",   Due = "Oct 22" },
            };

            DeadlinesCard.Deadlines = new List<DeadlineItem>
            {
                new DeadlineItem { Day = "23", Month = "OCT", Priority = "High",   Title = "QA workspace permissions", Project = "Platform Core",
                                   Remaining = "2h overdue", Accent = Res("RedBrush"),  RemainingBrush = Res("RedBrush") },
                new DeadlineItem { Day = "23", Month = "OCT", Priority = "High",   Title = "Finalize onboarding flow", Project = "Mobile App Redesign",
                                   Remaining = "6h left",    Accent = Res("CyanBrush"), RemainingBrush = Res("TextMutedBrush") },
                new DeadlineItem { Day = "24", Month = "OCT", Priority = "Medium", Title = "Analytics event schema",   Project = "Growth Dashboard",
                                   Remaining = "Tomorrow",   Accent = Res("TextMutedBrush"), RemainingBrush = Res("TextMutedBrush") },
            };

            ProjectsCard.Projects = new List<ProjectItem>
            {
                new ProjectItem { Name = "Mobile App Redesign", Description = "Reimagining the core mobile experience for faster team collaboration.",
                                  Health = "On track", Progress = 72, Accent = Res("CyanBrush") },
                new ProjectItem { Name = "Growth Dashboard",    Description = "A unified analytics workspace for product and revenue signals.",
                                  Health = "At risk",  Progress = 45, Accent = Res("PurpleBrush") },
                new ProjectItem { Name = "Developer Portal",    Description = "Documentation, API keys, and integrations for external developers.",
                                  Health = "On track", Progress = 88, Accent = Res("CyanBrush") },
            };

            ActivityCard.Activities = new List<ActivityItem>
            {
                new ActivityItem { Initials = "JL", Actor = "Jamie Lee",   Action = "moved",        Target = "Finalize onboarding flow",     Detail = "to In Progress",              Time = "12 min ago", Glyph = "\uE72A" },
                new ActivityItem { Initials = "AN", Actor = "Alex Nguyen", Action = "commented on", Target = "Analytics event schema",       Detail = "\"Looks ready for review.\"", Time = "38 min ago", Glyph = "\uE90A" },
                new ActivityItem { Initials = "SK", Actor = "Sam Kim",     Action = "completed",    Target = "Publish sprint release notes", Detail = "Developer Portal",            Time = "1h ago",     Glyph = "\uE930" },
                new ActivityItem { Initials = "TH", Actor = "Taylor Hall", Action = "updated",      Target = "Growth Dashboard",             Detail = "Project timeline changed",    Time = "3h ago",     Glyph = "\uE916" },
            };

            // Sends _tasks to the tasks border AND the Kanban board
            RefreshTasks();
        }

        // Pushes the current task list to the tasks border and the Kanban board.
        private void RefreshTasks()
        {
            TasksCard.Tasks = _tasks.ToList();

            KanbanCard.Columns = new[] { "To Do", "In Progress", "Completed" }
                .Select(status => new KanbanColumn
                {
                    Title = status,
                    Items = _tasks.Where(t => t.Status == status).ToList()
                })
                .ToList();
        }

        private void Sidebar_NavigationRequested(object sender, string page)
        {
            object view = null;

            switch (page)
            {
                case "Projects":
                    _projectsView = new ProjectsView();
_projectsView.CreateProjectRequested += ShowCreateProjectForm;
_projectsView.ViewProjectRequested += ShowProjectDetails;
_projectsView.EditProjectRequested += ShowProjectForm;
_projectsView.ProjectSettingsRequested += ShowProjectSettings;
                    view = _projectsView;
                    break;
                case "MyTasks": view = new IssuesView(); break;
                case "Team": view = new MembersView(); break;
                case "Settings": view = new SettingsView(); break;
            }

            if (view != null)
            {
                PageHost.Content = view;
                PageHost.Visibility = Visibility.Visible;
                DashboardScroll.Visibility = Visibility.Collapsed;
                return;
            }

            PageHost.Visibility = Visibility.Collapsed;
            DashboardScroll.Visibility = Visibility.Visible;

            bool showBoard = page == "Board";
            BoardPanel.Visibility = showBoard ? Visibility.Visible : Visibility.Collapsed;
            DashboardPanel.Visibility = showBoard ? Visibility.Collapsed : Visibility.Visible;
        }

        private void CreateTask_Click(object sender, System.EventArgs e)
        {
            CreateTaskPopup.Show();   // pops in front of everything
        }

        private void CreateTaskPopup_TaskCreated(object sender, TaskCreatedEventArgs e)
        {
            _tasks.Insert(0, new TaskItem
            {
                Title = e.Title,
                Project = e.Project,
                Priority = e.Priority,
                Status = "To Do",
                Due = "No date"
            });
            RefreshTasks();
        }

        private void ViewAllTasks_Click(object sender, System.EventArgs e)
        {
            MessageBox.Show("View all tasks clicked.");
        }

        private void TopBarBorder_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void ShowProjectDetails(ProjectItemViewModel project)
        {
            _selectedProject = project;

            ProjectDetailsView detailsView = new ProjectDetailsView(project);
            detailsView.BackToProjectsRequested += BackToProjects;
            detailsView.EditProjectRequested += ShowProjectSettings;

            PageHost.Content = detailsView;
            PageHost.Visibility = Visibility.Visible;
            DashboardScroll.Visibility = Visibility.Collapsed;
        }

        private void ShowProjectForm(ProjectItemViewModel project)
        {
            _selectedProject = project;

            ProjectFormView formView = new ProjectFormView(project);
            formView.CancelRequested += ReturnToProjectDetails;
            formView.SaveRequested += SaveProject;

            PageHost.Content = formView;
            PageHost.Visibility = Visibility.Visible;
            DashboardScroll.Visibility = Visibility.Collapsed;
        }

        private void BackToProjects()
        {
            _projectsView.RefreshProjects();
            PageHost.Content = _projectsView;
            PageHost.Visibility = Visibility.Visible;
            DashboardScroll.Visibility = Visibility.Collapsed;
        }

        private void ReturnToProjectDetails()
        {
            if (_selectedProject != null)
                ShowProjectDetails(_selectedProject);
        }

        private void SaveProject(ProjectItemViewModel project)
        {
            _selectedProject = project;
            ShowProjectDetails(project);
        }

        private void ShowCreateProjectForm()
        {
            ProjectItemViewModel project = new ProjectItemViewModel
            {
                ProjectName = string.Empty,
                Manager = string.Empty,
                ProjectDescription = string.Empty,
                Status = "In Progress",
                DueDate = DateTime.Today
            };

            ProjectFormView formView = new ProjectFormView(project);
            formView.CancelRequested += BackToProjects;
            formView.SaveRequested += SaveNewProject;

            PageHost.Content = formView;
            PageHost.Visibility = Visibility.Visible;
            DashboardScroll.Visibility = Visibility.Collapsed;
        }

        private void SaveNewProject(ProjectItemViewModel project)
        {
            _projectsView.AddProject(project);
            BackToProjects();
        }

        private void ShowProjectSettings(ProjectItemViewModel project)
        {
            ProjectSettingsView settingsView = new ProjectSettingsView(project);
            settingsView.BackRequested += BackToProjects;
            settingsView.EditProjectRequested += ShowProjectForm;
            settingsView.DeleteProjectRequested += DeleteProject;

            PageHost.Content = settingsView;
            PageHost.Visibility = Visibility.Visible;
            DashboardScroll.Visibility = Visibility.Collapsed;
        }

        private void DeleteProject(ProjectItemViewModel project)
        {
            _projectsView.RemoveProject(project);
            BackToProjects();
        }
    }
}