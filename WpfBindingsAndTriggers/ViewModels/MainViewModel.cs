using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private LanguageOption selectedLanguage;

        public MainViewModel()
        {
            DefaultBinding = new DefaultBindingDemoViewModel();
            TwoWayBinding = new TwoWayBindingDemoViewModel();
            OneTimeBinding = new OneTimeBindingDemoViewModel();
            OneWayBinding = new OneWayBindingDemoViewModel();
            Triggers = new TriggersDemoViewModel();

            Languages = new ObservableCollection<LanguageOption>
            {
                new LanguageOption("ru", "Русский"),
                new LanguageOption("en", "English")
            };

            selectedLanguage = Languages.First();
            ShowLocalizedMessageCommand = new RelayCommand(ShowLocalizedMessage);
        }

        public DefaultBindingDemoViewModel DefaultBinding { get; }

        public TwoWayBindingDemoViewModel TwoWayBinding { get; }

        public OneTimeBindingDemoViewModel OneTimeBinding { get; }

        public OneWayBindingDemoViewModel OneWayBinding { get; }

        public TriggersDemoViewModel Triggers { get; }

        public ObservableCollection<LanguageOption> Languages { get; }

        public LanguageOption SelectedLanguage
        {
            get => selectedLanguage;
            set
            {
                if (SetProperty(ref selectedLanguage, value) && value != null)
                {
                    ResourceDictionaryLocalizationManager.Instance.ApplyCulture(value.CultureCode);
                }
            }
        }

        public IRelayCommand ShowLocalizedMessageCommand { get; }

        private void ShowLocalizedMessage()
        {
            MessageBox.Show(
                ResourceDictionaryLocalizationManager.Instance.GetString("RuntimeMessageBody"),
                ResourceDictionaryLocalizationManager.Instance.GetString("RuntimeMessageTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
