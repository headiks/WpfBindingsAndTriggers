using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;

namespace WpfBindingsAndTriggers.Localization
{
    public class ResourceDictionaryLocalizationManager
    {
        private const string DictionaryPrefix = "Resources/Localization/Strings.";

        public static ResourceDictionaryLocalizationManager Instance { get; } = new ResourceDictionaryLocalizationManager();

        public string CurrentCultureCode { get; private set; } = "ru";

        public void ApplyCulture(string cultureCode)
        {
            var app = Application.Current;
            if (app == null || string.Equals(CurrentCultureCode, cultureCode, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var dictionaries = app.Resources.MergedDictionaries;
            var oldDictionary = dictionaries.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains(DictionaryPrefix));
            if (oldDictionary != null)
            {
                dictionaries.Remove(oldDictionary);
            }

            var newDictionary = new ResourceDictionary
            {
                Source = new Uri("/WpfBindingsAndTriggers;component/Resources/Localization/Strings." + cultureCode + ".xaml", UriKind.Relative)
            };

            dictionaries.Insert(0, newDictionary);

            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CurrentCultureCode = cultureCode;
        }

        public string GetString(string key)
        {
            return Application.Current.TryFindResource(key) as string ?? "[" + key + "]";
        }
    }
}
