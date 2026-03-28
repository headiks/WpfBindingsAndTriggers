using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
        {
            InitializeComponent();
            DirectSnapshotSource.Text = ResourceDictionaryLocalizationManager.Instance.GetString("FirstSnapshot");
        }
    }
}
