using System.Globalization;
using System.Windows;

namespace Lab_1.Localization
{
    /// <summary>
    /// Предоставление управления локализацией для приложения
    /// </summary>
    public static class LocalizationManager
    {
        /// <summary>
        /// Префикс, используемый для поиска файлов словарей ресурсов для различных культур
        /// </summary>
        private const string DictionaryPrefix = "Resources/Strings.";

        /// <summary>
        /// Возникновение при изменении текущего языка
        /// </summary>
        public static event EventHandler? CultureChanged;

        /// <summary>
        /// Применение указанного языка к приложению путем загрузки соответствующего словаря ресурсов
        /// </summary>
        public static void ApplyCulture(string cultureName)
        {
            var cultureCode = ResolveCultureCode(cultureName);
            var source = new Uri($"{DictionaryPrefix}{cultureCode}.xaml", UriKind.Relative);

            var mergedDictionaries = Application.Current.Resources.MergedDictionaries;
            var existing = mergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.StartsWith(DictionaryPrefix, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                mergedDictionaries.Remove(existing);
            }

            mergedDictionaries.Add(new ResourceDictionary { Source = source });
            CultureChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <summary>
        /// Возвращение локализованной строки для указанного ключа ресурса
        /// </summary>
        public static string GetString(string key)
        {
            return Application.Current.TryFindResource(key) as string ?? $"!{key}!";
        }

        /// <summary>
        /// по умолчанию возвращает "ru", если язык русский, иначе "en"
        /// Если входной параметр равен null или состоит из пробелов,по умолчанию возвращается "ru"
        /// </summary>
        private static string ResolveCultureCode(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
            {
                return "ru";
            }

            var culture = new CultureInfo(cultureName);
            return culture.TwoLetterISOLanguageName.Equals("ru", StringComparison.OrdinalIgnoreCase)
                ? "ru"
                : "en";
        }
    }
}
