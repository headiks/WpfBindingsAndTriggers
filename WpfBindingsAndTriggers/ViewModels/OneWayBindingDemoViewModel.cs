using WpfBindingsAndTriggers.Infrastructure;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class OneWayBindingDemoViewModel : ViewModelBase
    {
        private double downloadProgress;
        private string statusMessage;

        public OneWayBindingDemoViewModel()
        {
            downloadProgress = 18;
            statusMessage = "Подготовка к загрузке";
            AdvanceProgressCommand = new RelayCommand(AdvanceProgress);
        }

        public double DownloadProgress
        {
            get { return downloadProgress; }
            set { SetProperty(ref downloadProgress, value); }
        }

        public string StatusMessage
        {
            get { return statusMessage; }
            set { SetProperty(ref statusMessage, value); }
        }

        public RelayCommand AdvanceProgressCommand { get; }

        private void AdvanceProgress()
        {
            DownloadProgress += 17;
            if (DownloadProgress > 100)
            {
                DownloadProgress = 100;
            }

            if (DownloadProgress >= 100)
            {
                StatusMessage = "Загрузка завершена";
            }
            else
            {
                StatusMessage = "Выполнено " + DownloadProgress.ToString("F0") + "%";
            }
        }
    }
}
