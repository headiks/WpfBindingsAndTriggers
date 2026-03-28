using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class TwoWayBindingView : UserControl
    {
        public TwoWayBindingView()
        {
            InitializeComponent();
            if (string.IsNullOrWhiteSpace(DirectEditorBox.Text))
            {
                DirectEditorBox.Text = LocalizationManager.Instance["LinkedTextSample"];
            }
        }
    }
}
