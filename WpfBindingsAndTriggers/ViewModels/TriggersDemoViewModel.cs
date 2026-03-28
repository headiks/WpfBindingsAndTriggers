using WpfBindingsAndTriggers.Infrastructure;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class TriggersDemoViewModel : ViewModelBase
    {
        private bool isHighlighted;
        private bool isBusy;
        private bool hasErrors;
        private string login;

        public TriggersDemoViewModel()
        {
            login = "student";
            ToggleHighlightCommand = new RelayCommand(ToggleHighlight);
            ToggleBusyCommand = new RelayCommand(ToggleBusy);
            ToggleErrorsCommand = new RelayCommand(ToggleErrors);
        }

        public bool IsHighlighted
        {
            get { return isHighlighted; }
            set { SetProperty(ref isHighlighted, value); }
        }

        public bool IsBusy
        {
            get { return isBusy; }
            set { SetProperty(ref isBusy, value); }
        }

        public bool HasErrors
        {
            get { return hasErrors; }
            set { SetProperty(ref hasErrors, value); }
        }

        public string Login
        {
            get { return login; }
            set { SetProperty(ref login, value); }
        }

        public RelayCommand ToggleHighlightCommand { get; }

        public RelayCommand ToggleBusyCommand { get; }

        public RelayCommand ToggleErrorsCommand { get; }

        private void ToggleHighlight()
        {
            IsHighlighted = !IsHighlighted;
        }

        private void ToggleBusy()
        {
            IsBusy = !IsBusy;
        }

        private void ToggleErrors()
        {
            HasErrors = !HasErrors;
        }
    }
}
