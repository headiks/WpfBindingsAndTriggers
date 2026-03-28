using System.Globalization;
using System.Threading;
using WPFLocalizeExtension.Engine;
using WPFLocalizeExtension.Providers;

namespace WpfBindingsAndTriggers.Localization
{
    public class ExternalLibraryLocalizationManager
    {
        public static ExternalLibraryLocalizationManager Instance { get; } = new ExternalLibraryLocalizationManager();

        public void Initialize()
        {
            ResxLocalizationProvider.Instance.FallbackAssembly = "WpfBindingsAndTriggers";
            ResxLocalizationProvider.Instance.FallbackDictionary = "Resources";
            LocalizeDictionary.Instance.SetCurrentThreadCulture = true;
            LocalizeDictionary.Instance.IncludeInvariantCulture = false;
            LocalizeDictionary.Instance.Culture = new CultureInfo("ru");
        }

        public void ChangeCulture(string cultureCode)
        {
            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            LocalizeDictionary.Instance.Culture = culture;
        }

        public string GetString(string key)
        {
            return ResxLocalizationProvider.Instance.GetLocalizedObject(key, null, LocalizeDictionary.Instance.Culture)?.ToString() ?? "[" + key + "]";
        }
    }
}
