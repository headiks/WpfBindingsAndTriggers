using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class OneTimeBindingDemoViewModel : ObservableObject
    {
        private string snapshotText = "Снимок состояния №1";
        private DateTime generatedAt = DateTime.Now;
        private int version = 1;

        public OneTimeBindingDemoViewModel()
        {
            RefreshSnapshotCommand = new RelayCommand(RefreshSnapshot);
        }

        public string SnapshotText
        {
            get => snapshotText;
            set => SetProperty(ref snapshotText, value);
        }

        public DateTime GeneratedAt
        {
            get => generatedAt;
            set => SetProperty(ref generatedAt, value);
        }

        public IRelayCommand RefreshSnapshotCommand { get; }

        private void RefreshSnapshot()
        {
            version++;
            SnapshotText = "Снимок состояния №" + version;
            GeneratedAt = DateTime.Now;
        }
    }
}
