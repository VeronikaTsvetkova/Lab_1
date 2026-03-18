using Lab_1.Localization;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Модель представления для демонстрации базовых привязок данных 
    /// </summary>
    public class DefaultBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для хранения значения свойства <see cref="TextValue"/>
        /// Инициализация локализованной строкой по умолчанию
        /// </summary>
        
        private string _textValue = LocalizationManager.Instance["DefaultBinding_DefaultText"];
        /// <summary>
        /// Поле для хранения значения свойства <see cref="NumberValue"/>
        /// </summary>
        private int _numberValue = 42;
        /// <summary>
        /// Поле для хранения значения свойства <see cref="IsChecked"/>
        /// </summary>
        private bool _isChecked = true;
        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="DefaultBindingViewModel"/>
        /// Подписка на событие изменения языка для обновления текстового свойства
        /// </summary>
        public DefaultBindingViewModel()
        {
            LocalizationManager.Instance.CultureChanged += (_, __) =>
            {
                TextValue = LocalizationManager.Instance["DefaultBinding_DefaultText"];
            };
        }
        /// <summary>
        /// Получает или задаёт текстовое значение, отображаемое в интерфейсе
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public string TextValue
        {
            get => _textValue;
            set => SetProperty(ref _textValue, value);
        }
        /// <summary>
        /// Получает или задаёт числовое значение
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public int NumberValue
        {
            get => _numberValue;
            set => SetProperty(ref _numberValue, value);
        }
        /// <summary>
        /// Получает или задаёт булево значение
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }
}
