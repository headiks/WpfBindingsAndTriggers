using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class DefaultBindingView : UserControl
    {
        public DefaultBindingView()
        {
            InitializeComponent();
            DirectNameBox.Text = ResourceDictionaryLocalizationManager.Instance.GetString("SampleUserName");
        }
    }
}
