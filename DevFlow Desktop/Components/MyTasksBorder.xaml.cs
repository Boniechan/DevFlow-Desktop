using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DevFlow_Desktop.Models;

namespace DevFlow_Desktop.Components
{
    public partial class MyTasksBorder : UserControl
    {
        private string _filter = "All";

        public static readonly DependencyProperty TasksProperty =
            DependencyProperty.Register(nameof(Tasks), typeof(IEnumerable<TaskItem>), typeof(MyTasksBorder),
                new PropertyMetadata(null, (d, e) => ((MyTasksBorder)d).Refresh()));

        public IEnumerable<TaskItem> Tasks
        {
            get => (IEnumerable<TaskItem>)GetValue(TasksProperty);
            set => SetValue(TasksProperty, value);
        }

        public event EventHandler ViewAllClicked;

        public MyTasksBorder()
        {
            InitializeComponent();
            TabAll.IsChecked = true;
        }

        private void Refresh()
        {
            if (TaskList == null) return;

            var all = Tasks?.ToList() ?? new List<TaskItem>();

            AllCount.Text = all.Count.ToString();
            TodoCount.Text = all.Count(t => t.Status == "To Do").ToString();
            ProgressCount.Text = all.Count(t => t.Status == "In Progress").ToString();
            DoneCount.Text = all.Count(t => t.Status == "Completed").ToString();

            TaskList.ItemsSource = _filter == "All"
                ? all
                : all.Where(t => t.Status == _filter).ToList();
        }

        private void Tab_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb)
            {
                _filter = rb.Tag as string ?? "All";
                Refresh();
            }
        }

        private void ViewAll_Click(object sender, RoutedEventArgs e) =>
            ViewAllClicked?.Invoke(this, EventArgs.Empty);
    }
}
