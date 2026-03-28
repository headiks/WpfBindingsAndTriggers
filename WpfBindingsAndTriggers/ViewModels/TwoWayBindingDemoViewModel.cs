using WpfBindingsAndTriggers.Infrastructure;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class TwoWayBindingDemoViewModel : ViewModelBase
    {
        private string noteText;
        private double accentSize;

        public TwoWayBindingDemoViewModel()
        {
            noteText = "Текст синхронизируется сразу в нескольких элементах.";
            accentSize = 22;
            ApplyPresetCommand = new RelayCommand(ApplyPreset);
        }

        public string NoteText
        {
            get { return noteText; }
            set { SetProperty(ref noteText, value); }
        }

        public double AccentSize
        {
            get { return accentSize; }
            set { SetProperty(ref accentSize, value); }
        }

        public RelayCommand ApplyPresetCommand { get; }

        private void ApplyPreset()
        {
            NoteText = "Двусторонняя привязка обновляет и источник, и цель.";
            AccentSize = 28;
        }
    }
}
