using System;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;

namespace WpfBindingsAndTriggers.Localization
{
    public class LocalizationManager : ObservableObject
    {
        private readonly ResourceManager resourceManager = Properties.Resources.ResourceManager;
        private CultureInfo currentCulture = new CultureInfo("ru");

        public static LocalizationManager Instance { get; private set; }

        public LocalizationManager()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public string this[string key] => resourceManager.GetString(key, currentCulture) ?? "[" + key + "]";

        public CultureInfo CurrentCulture
        {
            get => currentCulture;
            private set => SetProperty(ref currentCulture, value);
        }

        public event EventHandler LanguageChanged;

        public void ChangeCulture(string cultureCode)
        {
            var culture = new CultureInfo(cultureCode);
            if (Equals(CurrentCulture, culture))
            {
                return;
            }

            CurrentCulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            OnPropertyChanged(new PropertyChangedEventArgs(string.Empty));
            LanguageChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
