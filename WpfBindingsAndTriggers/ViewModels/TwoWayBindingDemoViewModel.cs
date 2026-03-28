using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace WpfBindingsAndTriggers.ViewModels
{
    public class TwoWayBindingDemoViewModel : ObservableObject
    {
        private string noteText = "Текст синхронизируется сразу в нескольких элементах.";
        private double accentSize = 22;

        public TwoWayBindingDemoViewModel()
        {
            ApplyPresetCommand = new RelayCommand(ApplyPreset);
        }

        public string NoteText
        {
            get => noteText;
            set => SetProperty(ref noteText, value);
        }

        public double AccentSize
        {
            get => accentSize;
            set => SetProperty(ref accentSize, value);
        }

        public IRelayCommand ApplyPresetCommand { get; }

        private void ApplyPreset()
        {
            NoteText = "Двусторонняя привязка обновляет и источник, и цель.";
            AccentSize = 28;
        }
    }
}
