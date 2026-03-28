using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class DefaultBindingView : UserControl
    {
        public DefaultBindingView()
        {
            InitializeComponent();
            if (string.IsNullOrWhiteSpace(DirectNameBox.Text))
            {
                DirectNameBox.Text = LocalizationManager.Instance["SampleUserName"];
            }
        }
    }
}
