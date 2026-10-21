using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DevFlow_Desktop.ViewModels
{
    /// <summary>
    /// ViewModel for ProjectsView
    /// </summary>
    public class ProjectsViewModel : INotifyPropertyChanged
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

        public ProjectsViewModel()
        {
            Title = "Projects";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}