using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DevFlow_Desktop.ViewModels
{
    /// <summary>
    /// ViewModel for DashboardView
    /// </summary>
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private string _title;

        public string Title
        {
            get { return _title; }
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        public DashboardViewModel()
        {
            Title = "Dashboard";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}