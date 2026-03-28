using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class TwoWayBindingView : UserControl
    {
        public TwoWayBindingView()
        {
            InitializeComponent();
            DirectEditorBox.Text = ResourceDictionaryLocalizationManager.Instance.GetString("LinkedTextSample");
        }
    }
}
