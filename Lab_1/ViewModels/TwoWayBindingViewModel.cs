using System.Windows.Input;
using Lab_1.Localization;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Модель представления для демонстрации двусторонней привязки данных (TwoWay Binding)
    /// Содержит два текстовых поля, которые могут редактироваться пользователем,
    /// а также команды для обмена значений, очистки и установки примера
    /// Поддерживает локализацию и обновление при смене языка
    /// </summary>
    public class TwoWayBindingViewModel : BaseViewModel
    {
        private string _firstText = LocalizationManager.GetString("TwoWay_FirstText");
        private string _secondText = LocalizationManager.GetString("TwoWay_SecondText");

        /// <summary>
        /// Получает или задаёт первый текст
        /// При изменении вызов обновления свойств <see cref="DisplayText"/> и <see cref="CharacterCount"/>
        /// </summary>
        public string FirstText
        {
            get => _firstText;
            set
            {
                if (SetProperty(ref _firstText, value))
                {
                    OnPropertyChanged(nameof(DisplayText));
                    OnPropertyChanged(nameof(CharacterCount));
                }
            }
        }

        /// <summary>
        /// Получает или задаёт второй текст
        /// При изменении вызов обновления свойств <see cref="DisplayText"/> и <see cref="CharacterCount"/>
        /// </summary>
        public string SecondText
        {
            get => _secondText;
            set
            {
                if (SetProperty(ref _secondText, value))
                {
                    OnPropertyChanged(nameof(DisplayText));
                    OnPropertyChanged(nameof(CharacterCount));
                }
            }
        }

        /// <summary>
        /// Возвращает объединённую строку из <see cref="FirstText"/> и <see cref="SecondText"/> через пробел
        /// Используется для отображения в интерфейсе
        /// </summary>
        public string DisplayText => $"{FirstText} {SecondText}";

        /// <summary>
        /// Возвращает общее количество символов в <see cref="DisplayText"/>
        /// </summary>
        public int CharacterCount => DisplayText.Length;

        /// <summary>
        /// Команда для обмена значениями между <see cref="FirstText"/> и <see cref="SecondText"/>
        /// </summary>
        public ICommand SwapTextCommand { get; }

        /// <summary>
        /// Команда для очистки обоих текстовых полей
        /// </summary>
        public ICommand ClearCommand { get; }

        /// <summary>
        /// Команда для установки примера текста из локализованных ресурсов
        /// </summary>
        public ICommand SetExampleCommand { get; }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="TwoWayBindingViewModel"/>
        /// Создание команд и подписка на событие изменения языка для обновления текстов
        /// </summary>
        public TwoWayBindingViewModel()
        {
            SwapTextCommand = new RelayCommand(SwapText);
            ClearCommand = new RelayCommand(Clear);
            SetExampleCommand = new RelayCommand(SetExample);

            LocalizationManager.CultureChanged += (_, __) =>
            {
                FirstText = LocalizationManager.GetString("TwoWay_FirstText");
                SecondText = LocalizationManager.GetString("TwoWay_SecondText");
            };
        }

        /// <summary>
        /// Выполнение обмена значениями между <see cref="FirstText"/> и <see cref="SecondText"/>
        /// </summary>
        private void SwapText()
        {
            (FirstText, SecondText) = (SecondText, FirstText);
        }

        /// <summary>
        /// Очищает оба текстовых поля, устанавливая пустые строки
        /// </summary>
        private void Clear()
        {
            FirstText = string.Empty;
            SecondText = string.Empty;
        }

        /// <summary>
        /// Установка примера текста из локализованных ресурсов с использованием ключей "TwoWay_SetExample_First" и "TwoWay_SetExample_Second"
        /// </summary>
        private void SetExample()
        {
            FirstText = LocalizationManager.GetString("TwoWay_SetExample_First");
            SecondText = LocalizationManager.GetString("TwoWay_SetExample_Second");
        }
    }
}
