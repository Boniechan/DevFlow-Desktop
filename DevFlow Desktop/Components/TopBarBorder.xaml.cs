using System;
using System.Windows;
using System.Windows.Controls;

namespace DevFlow_Desktop.Components
{
    public partial class TopBarBorder : UserControl
    {
        public event EventHandler CreateTaskClicked;
        public event EventHandler NotificationsClicked;
        public event EventHandler<string> SearchTextChanged;

        public TopBarBorder()
        {
            InitializeComponent();
        }

        private void CreateTask_Click(object sender, RoutedEventArgs e) =>
            CreateTaskClicked?.Invoke(this, EventArgs.Empty);

        private void Bell_Click(object sender, RoutedEventArgs e) =>
            NotificationsClicked?.Invoke(this, EventArgs.Empty);

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) =>
            SearchTextChanged?.Invoke(this, SearchBox.Text);
    }
}
