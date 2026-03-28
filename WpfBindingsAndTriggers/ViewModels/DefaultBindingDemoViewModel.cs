using WpfBindingsAndTriggers.Infrastructure;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class DefaultBindingDemoViewModel : ViewModelBase
    {
        private string userName;
        private double completion;

        public DefaultBindingDemoViewModel()
        {
            userName = "Анна";
            completion = 42;
            LoadSampleCommand = new RelayCommand(LoadSample);
        }

        public string UserName
        {
            get { return userName; }
            set { SetProperty(ref userName, value); }
        }

        public double Completion
        {
            get { return completion; }
            set { SetProperty(ref completion, value); }
        }

        public RelayCommand LoadSampleCommand { get; }

        private void LoadSample()
        {
            UserName = "Иван";
            Completion = 78;
        }
    }
}
