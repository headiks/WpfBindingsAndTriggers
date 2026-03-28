using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class DefaultBindingDemoViewModel : ObservableObject
    {
        private string userName = "Анна";
        private double completion = 42;

        public DefaultBindingDemoViewModel()
        {
            LoadSampleCommand = new RelayCommand(LoadSample);
        }

        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }

        public double Completion
        {
            get => completion;
            set => SetProperty(ref completion, value);
        }

        public IRelayCommand LoadSampleCommand { get; }

        private void LoadSample()
        {
            UserName = "Иван";
            Completion = 78;
        }
    }
}
