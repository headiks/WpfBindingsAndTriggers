using System.Windows;
using WpfBindingsAndTriggers.Localization;
using WpfBindingsAndTriggers.ViewModels;

namespace WpfBindingsAndTriggers
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            ExternalLibraryLocalizationManager.Instance.Initialize();
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
