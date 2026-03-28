using System.Windows;
using WpfBindingsAndTriggers.ViewModels;

namespace WpfBindingsAndTriggers
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
