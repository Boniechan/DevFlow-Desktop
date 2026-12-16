using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DevFlow_Desktop.Components
{
    public partial class SidebarBorder : UserControl
    {
        /// <summary>Raised with the page key: Dashboard, Projects, MyTasks, Board, Team, Notifications, Settings.</summary>
        public event EventHandler<string> NavigationRequested;
        public event EventHandler WorkspaceSwitcherClicked;

        public SidebarBorder()
        {
            InitializeComponent();
        }

        public string UserName
        {
            get => UserNameText.Text;
            set => UserNameText.Text = value;
        }

        public string UserEmail
        {
            get => UserEmailText.Text;
            set => UserEmailText.Text = value;
        }

        public int NotificationCount
        {
            get => int.TryParse(NotificationBadge.Text, out var n) ? n : 0;
            set => NotificationBadge.Text = value.ToString();
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb)
                NavigationRequested?.Invoke(this, rb.Name);
        }

        private void WorkspaceSwitcher_Click(object sender, MouseButtonEventArgs e)
        {
            WorkspaceSwitcherClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
