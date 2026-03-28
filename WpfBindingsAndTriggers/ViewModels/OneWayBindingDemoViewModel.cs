using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class OneWayBindingDemoViewModel : ObservableObject
    {
        private double downloadProgress = 18;
        private string statusMessage = "Подготовка к загрузке";

        public OneWayBindingDemoViewModel()
        {
            AdvanceProgressCommand = new RelayCommand(AdvanceProgress);
        }

        public double DownloadProgress
        {
            get => downloadProgress;
            set => SetProperty(ref downloadProgress, value);
        }

        public string StatusMessage
        {
            get => statusMessage;
            set => SetProperty(ref statusMessage, value);
        }

        public IRelayCommand AdvanceProgressCommand { get; }

        private void AdvanceProgress()
        {
            DownloadProgress += 17;
            if (DownloadProgress > 100)
            {
                DownloadProgress = 100;
            }

            StatusMessage = DownloadProgress >= 100
                ? "Загрузка завершена"
                : "Выполнено " + DownloadProgress.ToString("F0") + "%";
        }
    }
}
