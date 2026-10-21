using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DevFlow_Desktop.ViewModels
{
    /// <summary>
    /// ViewModel for IssueDetailsView
    /// </summary>
    public class IssueDetailsViewModel : INotifyPropertyChanged
    {
        private string _issueName;
        private string _issueDescription;

        public string IssueName
        {
            get { return _issueName; }
            set
            {
                if (_issueName != value)
                {
                    _issueName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string IssueDescription
        {
            get { return _issueDescription; }
            set
            {
                if (_issueDescription != value)
                {
                    _issueDescription = value;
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