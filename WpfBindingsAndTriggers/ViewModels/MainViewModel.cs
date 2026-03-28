namespace WpfBindingsAndTriggers.ViewModels
{
    public class MainViewModel
    {
        public MainViewModel()
        {
            DefaultBinding = new DefaultBindingDemoViewModel();
            TwoWayBinding = new TwoWayBindingDemoViewModel();
            OneTimeBinding = new OneTimeBindingDemoViewModel();
            OneWayBinding = new OneWayBindingDemoViewModel();
            Triggers = new TriggersDemoViewModel();
        }

        public DefaultBindingDemoViewModel DefaultBinding { get; }

        public TwoWayBindingDemoViewModel TwoWayBinding { get; }

        public OneTimeBindingDemoViewModel OneTimeBinding { get; }

        public OneWayBindingDemoViewModel OneWayBinding { get; }

        public TriggersDemoViewModel Triggers { get; }
    }
}
