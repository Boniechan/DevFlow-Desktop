using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DevFlow_Desktop.Components
{
    public class TaskCreatedEventArgs : EventArgs
    {
        public string Title { get; set; } = "";
        public string Project { get; set; } = "";
        public string Priority { get; set; } = "Medium";
    }

    public partial class CreateTaskDialog : UserControl
    {
        private List<string> _projects = new List<string>
        {
            "Mobile App Redesign", "Growth Dashboard", "Developer Portal", "Platform Core"
        };

        /// <summary>Raised when the user presses "Create task" with a valid title.</summary>
        public event EventHandler<TaskCreatedEventArgs> TaskCreated;

        public CreateTaskDialog()
        {
            InitializeComponent();

            ProjectBox.ItemsSource = _projects;
            PriorityBox.ItemsSource = new[] { "High", "Medium", "Low" };
            ResetForm();
        }

        /// <summary>Project names shown in the dropdown.</summary>
        public IEnumerable<string> Projects
        {
            get => _projects;
            set
            {
                _projects = (value ?? Enumerable.Empty<string>()).ToList();
                ProjectBox.ItemsSource = _projects;
                if (_projects.Count > 0) ProjectBox.SelectedIndex = 0;
            }
        }

        // ---------- Show / hide ----------

        public void Show()
        {
            ResetForm();
            Visibility = Visibility.Visible;

            ((Storyboard)Resources["ShowAnim"]).Begin(this);

            Dispatcher.BeginInvoke(new Action(() =>
            {
                TitleBox.Focus();
                Keyboard.Focus(TitleBox);
            }), DispatcherPriority.Input);
        }

        public void Hide()
        {
            Visibility = Visibility.Collapsed;
        }

        private void ResetForm()
        {
            TitleBox.Text = "";
            ErrorText.Visibility = Visibility.Collapsed;
            if (ProjectBox.Items.Count > 0) ProjectBox.SelectedIndex = 0;
            PriorityBox.SelectedIndex = 1; // Medium
        }

        private void Submit()
        {
            string title = TitleBox.Text.Trim();
            if (title.Length == 0)
            {
                ErrorText.Visibility = Visibility.Visible;
                TitleBox.Focus();
                return;
            }

            TaskCreated?.Invoke(this, new TaskCreatedEventArgs
            {
                Title = title,
                Project = ProjectBox.SelectedItem as string ?? "",
                Priority = PriorityBox.SelectedItem as string ?? "Medium"
            });

            Hide();
        }

        // ---------- Events ----------

        private void Create_Click(object sender, RoutedEventArgs e) => Submit();
        private void Cancel_Click(object sender, RoutedEventArgs e) => Hide();
        private void Close_Click(object sender, RoutedEventArgs e) => Hide();

        private void Backdrop_MouseDown(object sender, MouseButtonEventArgs e) => Hide();
        private void Card_MouseDown(object sender, MouseButtonEventArgs e) => e.Handled = true; // don't close when clicking the card

        private void TitleBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ErrorText != null && TitleBox.Text.Length > 0)
                ErrorText.Visibility = Visibility.Collapsed;
        }

        private void TitleBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { Submit(); e.Handled = true; }
        }

        private void Root_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape) { Hide(); e.Handled = true; }
        }
    }
}
