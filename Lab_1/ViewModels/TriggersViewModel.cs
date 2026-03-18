using Lab_1.Localization;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Модель представления для демонстрации работы триггеров данных в WPF
    /// Содержит свойства, значения которых используются для активации триггеров, а также вычисляемые свойства для проверки условий
    /// </summary>
    public class TriggersViewModel : BaseViewModel
    {
        private bool _isEnabled = true;
        private string _text = string.Empty;
        private double _value = 0;
        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="TriggersViewModel"/>
        /// Подписка на событие изменения языка для обновления вычисляемого свойства <see cref="IsTextTrigger"/>, которое зависит от локализованной строки
        /// </summary>
        public TriggersViewModel()
        {
            LocalizationManager.Instance.CultureChanged += (_, __) =>
            {
                OnPropertyChanged(nameof(IsTextTrigger));
            };
        }
        /// <summary>
        /// Получает или задаёт флаг, определяющий доступность элемента управления
        /// Используется для демонстрации триггера, реагирующего на состояние "включено/выключено"
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }
        /// <summary>
        /// Получает или задаёт текст, введённый пользователем
        /// При изменении вызов обновления свойства <see cref="IsTextTrigger"/>, чтобы триггер мог отреагировать на совпадение с ключевым словом
        /// </summary>
        public string Text
        {
            get => _text;
            set
            {
                if (SetProperty(ref _text, value))
                {
                    OnPropertyChanged(nameof(IsTextTrigger));
                }
            }
        }
        /// <summary>
        /// Получает или задаёт числовое значение (например, положение ползунка)
        /// При изменении вызов обновления свойства <see cref="IsValueFifty"/>, чтобы триггер мог сработать при достижении значения 50
        /// </summary>
        public double Value
        {
            get => _value;
            set
            {
                if (SetProperty(ref _value, value))
                {
                    OnPropertyChanged(nameof(IsValueFifty));
                }
            }
        }
        /// <summary>
        /// Возвращает true, если округлённое значение <see cref="Value"/> равно 50
        /// Используется в качестве условия для триггера данных
        /// </summary>
        public bool IsValueFifty => System.Math.Round(Value) == 50.0;
        /// <summary>
        /// Возвращает true, если текст <see cref="Text"/> после удаления пробелов совпадает с ключевым словом, определённым в локализованных ресурсах ("Triggers_TriggerWord")
        /// </summary>
        public bool IsTextTrigger => Text?.Trim() == LocalizationManager.Instance["Triggers_TriggerWord"];
    }
}
