using System;
using System.IO;
using CodingSeb.Localization;
using CodingSeb.Localization.Loaders;

namespace Lab_1.Localization
{
    /// <summary>
    /// Предоставляет статический метод для инициализации локализации приложения
    /// </summary>
    public static class LocalizationSetup
    {
        /// <summary>
        /// Инициализация системы локализации: загрузка переводов из json-файлов и настройка параметров
        /// </summary>
        public static void Initialize()
        {
            LocalizationLoader.Instance.FileLanguageLoaders.Add(new JsonFileLoader());
            var localizationDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localization");
            if (Directory.Exists(localizationDirectory))
            {
                LocalizationLoader.Instance.AddDirectory(localizationDirectory);
            }

            Loc.Instance.CurrentLanguage = "ru";
        }
    }
}
