using DevFlow_Desktop.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DevFlow_Desktop
{
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoginContent.Content = new Views.LoginView();
        }
        public void NavigateTo(UserControl view)
        {
            LoginContent.Content = view;
            DashboardView dashboardView = new DashboardView();
        }


        // Enable window drag on custom title bar
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        // Close button handler
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}