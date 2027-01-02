using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DevFlow_Desktop.Views
{
    public partial class ProjectSettingsView : UserControl
    {
        private readonly ProjectItemViewModel _project;

        public event Action? BackRequested;
        public event Action<ProjectItemViewModel>? EditProjectRequested;
        public event Action<ProjectItemViewModel>? DeleteProjectRequested;

        public ProjectSettingsView(ProjectItemViewModel project)
        {
            InitializeComponent();

            _project = project;
            DataContext = project;

            if (_project.Members.Count == 0 && !string.IsNullOrWhiteSpace(_project.Manager))
            {
                _project.Members.Add(_project.Manager);

                for (int index = 2; index <= _project.TeamCount; index++)
                    _project.Members.Add($"Team member {index}");
            }

            MembersList.ItemsSource = _project.Members;
            UpdateMemberCount();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }

        private void AddMember_Click(object sender, RoutedEventArgs e)
        {
            AddMember();
        }

        private void NewMemberTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddMember();
        }

        private void AddMember()
        {
            string memberName = NewMemberTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(memberName))
                return;

            foreach (string member in _project.Members)
            {
                if (string.Equals(member, memberName, StringComparison.OrdinalIgnoreCase))
                {
                    NewMemberTextBox.Clear();
                    return;
                }
            }

            _project.Members.Add(memberName);
            _project.TeamCount = _project.Members.Count;
            NewMemberTextBox.Clear();
            UpdateMemberCount();
        }

        private void RemoveMember_Click(object sender, RoutedEventArgs e)
        {
            if (MembersList.SelectedItem is not string member)
                return;

            _project.Members.Remove(member);
            _project.TeamCount = _project.Members.Count;
            UpdateMemberCount();
        }

        private void EditProject_Click(object sender, RoutedEventArgs e)
        {
            EditProjectRequested?.Invoke(_project);
        }

        private void DeleteProject_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                $"Delete '{_project.ProjectName}'? This cannot be undone.",
                "Delete Project",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
                DeleteProjectRequested?.Invoke(_project);
        }

        private void UpdateMemberCount()
        {
            MemberCountText.Text = $"{_project.Members.Count} members";
        }
    }
}