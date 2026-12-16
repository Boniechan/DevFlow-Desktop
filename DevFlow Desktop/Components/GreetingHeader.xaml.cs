using System;
using System.Windows.Controls;

namespace DevFlow_Desktop.Components
{
    public partial class GreetingHeader : UserControl
    {
        private string _userName = "Morgan";
        private string _workspaceName = "Northstar";

        public GreetingHeader()
        {
            InitializeComponent();
            Refresh();
        }

        public string UserName
        {
            get => _userName;
            set { _userName = value; Refresh(); }
        }

        public string WorkspaceName
        {
            get => _workspaceName;
            set { _workspaceName = value; Refresh(); }
        }

        private void Refresh()
        {
            if (DateText == null) return;

            var now = DateTime.Now;
            string greeting = now.Hour < 12 ? "Good morning"
                            : now.Hour < 18 ? "Good afternoon"
                            : "Good evening";

            DateText.Text = now.ToString("dddd, MMMM d").ToUpper();
            GreetingText.Text = $"{greeting}, {_userName}";
            SubtitleText.Text = $"Here's what's happening across {_workspaceName} today.";
        }
    }
}
