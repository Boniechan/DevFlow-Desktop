using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DevFlow_Desktop.Views
{
    public partial class CreateWorkspace : UserControl
    {
        private static readonly Brush ActiveBar = new SolidColorBrush(Color.FromRgb(0x22, 0xD3, 0xEE));
        private static readonly Brush InactiveBar = new SolidColorBrush(Color.FromRgb(0x2A, 0x30, 0x38));

        private bool _syncing;

        public CreateWorkspace()
        {
            InitializeComponent();
        }

        // ---------- Navigation ----------

        private void BackToSignIn_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mainWindow)
            {
                mainWindow.NavigateTo(new LoginView());
            }
        }

        private void Terms_Click(object sender, RoutedEventArgs e)
        {
            // TODO: open your Terms page, e.g.
            // Process.Start(new ProcessStartInfo("https://yoursite.com/terms") { UseShellExecute = true });
            MessageBox.Show("Terms clicked.");
        }

        private void Privacy_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Privacy Policy clicked.");
        }

        // ---------- Password field ----------

        private string CurrentPassword =>
            ShowPasswordToggle.IsChecked == true ? PasswordVisibleBox.Text : PasswordBox.Password;

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_syncing) return;
            UpdatePasswordUi();
        }

        private void PasswordVisibleBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_syncing) return;
            UpdatePasswordUi();
        }

        private void ShowPassword_Changed(object sender, RoutedEventArgs e)
        {
            _syncing = true;

            if (ShowPasswordToggle.IsChecked == true)
            {
                PasswordVisibleBox.Text = PasswordBox.Password;
                PasswordVisibleBox.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordVisibleBox.Focus();
                PasswordVisibleBox.CaretIndex = PasswordVisibleBox.Text.Length;
            }
            else
            {
                PasswordBox.Password = PasswordVisibleBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisibleBox.Visibility = Visibility.Collapsed;
                PasswordBox.Focus();
            }

            _syncing = false;
            UpdatePasswordUi();
        }

        private void UpdatePasswordUi()
        {
            string pwd = CurrentPassword;

            PasswordPlaceholder.Visibility = string.IsNullOrEmpty(pwd)
                ? Visibility.Visible
                : Visibility.Collapsed;

            int score = 0;
            if (pwd.Length >= 8) score++;
            if (pwd.Any(char.IsDigit)) score++;
            if (pwd.Length >= 12 || pwd.Any(c => !char.IsLetterOrDigit(c))) score++;
            if (pwd.Length > 0 && score == 0) score = 1;

            Strength1.Background = score >= 1 ? ActiveBar : InactiveBar;
            Strength2.Background = score >= 2 ? ActiveBar : InactiveBar;
            Strength3.Background = score >= 3 ? ActiveBar : InactiveBar;
        }

        // ---------- Continue ----------

        private void Continue_Click(object sender, RoutedEventArgs e)
        {
            string pwd = CurrentPassword;

            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) ||
                string.IsNullOrWhiteSpace(LastNameBox.Text) ||
                string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Please fill in your name and email.");
                return;
            }

            if (!EmailBox.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (pwd.Length < 8 || !pwd.Any(char.IsDigit))
            {
                MessageBox.Show("Password must be at least 8 characters and include a number.");
                return;
            }

            if (AgreeCheckBox.IsChecked != true)
            {
                MessageBox.Show("You need to agree to the Terms and Privacy Policy.");
                return;
            }

            // TODO: go to step 2, e.g.
            // if (Window.GetWindow(this) is MainWindow mw) mw.NavigateTo(new CreateWorkspaceStep2());
            MessageBox.Show("Step 1 complete!");
        }
    }
}
