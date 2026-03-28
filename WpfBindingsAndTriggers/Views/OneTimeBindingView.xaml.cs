using System.Windows.Controls;
using WpfBindingsAndTriggers.Localization;

namespace WpfBindingsAndTriggers.Views
{
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
        {
            InitializeComponent();
            if (string.IsNullOrWhiteSpace(DirectSnapshotSource.Text))
            {
                DirectSnapshotSource.Text = LocalizationManager.Instance["FirstSnapshot"];
            }
        }
    }
}
