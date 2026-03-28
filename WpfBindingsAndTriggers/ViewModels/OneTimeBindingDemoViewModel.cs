using System;
using WpfBindingsAndTriggers.Infrastructure;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class OneTimeBindingDemoViewModel : ViewModelBase
    {
        private string snapshotText;
        private DateTime generatedAt;
        private int version;

        public OneTimeBindingDemoViewModel()
        {
            version = 1;
            snapshotText = "Снимок состояния №1";
            generatedAt = DateTime.Now;
            RefreshSnapshotCommand = new RelayCommand(RefreshSnapshot);
        }

        public string SnapshotText
        {
            get { return snapshotText; }
            set { SetProperty(ref snapshotText, value); }
        }

        public DateTime GeneratedAt
        {
            get { return generatedAt; }
            set { SetProperty(ref generatedAt, value); }
        }

        public RelayCommand RefreshSnapshotCommand { get; }

        private void RefreshSnapshot()
        {
            version++;
            SnapshotText = "Снимок состояния №" + version;
            GeneratedAt = DateTime.Now;
        }
    }
}
