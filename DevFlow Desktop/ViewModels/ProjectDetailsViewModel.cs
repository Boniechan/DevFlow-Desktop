using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DevFlow_Desktop.ViewModels
{
    /// <summary>
    /// ViewModel for ProjectDetailsView
    /// </summary>
    public class ProjectDetailsViewModel : INotifyPropertyChanged
    {
        private string _projectName;
        private string _projectDescription;

        public string ProjectName
        {
            get { return _projectName; }
            set
            {
                if (_projectName != value)
                {
                    _projectName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ProjectDescription
        {
            get { return _projectDescription; }
            set
            {
                if (_projectDescription != value)
                {
                    _projectDescription = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}