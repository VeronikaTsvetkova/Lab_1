using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace Lab_1.Localization
{
    /// <summary>
    /// Предоставление управления локализацией для приложения 
    /// Реализует интерфейс INotifyPropertyChanged для уведомления об изменении языка и локализованных строк
    /// </summary>
    public sealed class LocalizationManager : INotifyPropertyChanged
    {
        /// <summary>
        /// Единственный экземпляр класса LocalizationManager 
        /// </summary>
        private static readonly LocalizationManager _instance = new();

        /// <summary>
        /// Менеджер ресурсов для доступа к локализованным строкам 
        /// </summary>
        private static readonly ResourceManager ResourceManager = new("Lab_1.Resources.Strings", typeof(LocalizationManager).Assembly);

        /// <summary>
        /// Текущий язык приложения
        /// По умолчанию установлен русский язык
        /// </summary>
        private CultureInfo _language = new("ru-RU");

        /// <summary>
        /// Получение единственного экземпляра класса LocalizationManager
        /// </summary>
        public static LocalizationManager Instance => _instance;

        /// <summary>
        /// Событие, возникающее при изменении значения свойства
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Событие, возникающее при изменении текущей культуры
        /// </summary>
        public event EventHandler? CultureChanged;

        /// <summary>
        /// Получает или задаёт текущий язык приложения
        /// </summary>
        public CultureInfo Language
        {
            get => _language;
            set
            {
                if (Equals(_language, value))
                {
                    return;
                }

                _language = value;
                Thread.CurrentThread.CurrentCulture = value;
                Thread.CurrentThread.CurrentUICulture = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
                CultureChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Индексатор для получения локализованной строки по ключу
        /// </summary>
        public string this[string key]
            => ResourceManager.GetString(key, _language) ?? $"!{key}!";

        /// <summary>
        /// Установка нового языка по его имени
        /// </summary>
        public void SetCulture(string cultureName)
        {
            if (string.IsNullOrWhiteSpace(cultureName))
            {
                return;
            }

            Language = new CultureInfo(cultureName);
        }
    }
}