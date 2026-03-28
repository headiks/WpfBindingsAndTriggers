namespace WpfBindingsAndTriggers.Localization
{
    public class LanguageOption
    {
        public LanguageOption(string cultureCode, string displayName)
        {
            CultureCode = cultureCode;
            DisplayName = displayName;
        }

        public string CultureCode { get; }

        public string DisplayName { get; }
    }
}
