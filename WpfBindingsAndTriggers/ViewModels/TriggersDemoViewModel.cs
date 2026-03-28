using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class TriggersDemoViewModel : ObservableObject
    {
        private bool isHighlighted;
        private bool isBusy;
        private bool hasErrors;
        private string login = "student";

        public TriggersDemoViewModel()
        {
            ToggleHighlightCommand = new RelayCommand(() => IsHighlighted = !IsHighlighted);
            ToggleBusyCommand = new RelayCommand(() => IsBusy = !IsBusy);
            ToggleErrorsCommand = new RelayCommand(() => HasErrors = !HasErrors);
        }

        public bool IsHighlighted
        {
            get => isHighlighted;
            set => SetProperty(ref isHighlighted, value);
        }

        public bool IsBusy
        {
            get => isBusy;
            set => SetProperty(ref isBusy, value);
        }

        public bool HasErrors
        {
            get => hasErrors;
            set => SetProperty(ref hasErrors, value);
        }

        public string Login
        {
            get => login;
            set => SetProperty(ref login, value);
        }

        public IRelayCommand ToggleHighlightCommand { get; }

        public IRelayCommand ToggleBusyCommand { get; }

        public IRelayCommand ToggleErrorsCommand { get; }
    }
}
