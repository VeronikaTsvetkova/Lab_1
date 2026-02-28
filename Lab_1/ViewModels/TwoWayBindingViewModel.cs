using System.Windows.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации двухсторонней привязки
    /// Без использования CommunityToolkit.MVVM
    /// </summary>
    public class TwoWayBindingViewModel : BaseViewModel
    {
        private string _firstText = "Привет";

        private string _secondText = "Мир";

        /// <summary>
        /// Получает или устанавливает первое текстовое значение
        /// При изменении вызывает уведомление об изменении свойств <see cref="DisplayText"/> и <see cref="CharacterCount"/>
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
        /// Получает или устанавливает второе текстовое значение
        /// При изменении вызывает уведомление об изменении свойств <see cref="DisplayText"/> и <see cref="CharacterCount"/>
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
        /// Получает объединённую строку из <see cref="FirstText"/> и <see cref="SecondText"/>, разделённых пробелом
        /// </summary>
        public string DisplayText => $"{FirstText} {SecondText}";

        /// <summary>
        /// Получает количество символов в <see cref="DisplayText"/>
        /// </summary>
        public int CharacterCount => DisplayText.Length;

        /// <summary>
        /// Команда для обмена значениями между <see cref="FirstText"/> и <see cref="SecondText"/>
        /// При выполнении вызывает метод <see cref="SwapText"/>
        /// </summary>
        public ICommand SwapTextCommand { get; }

        /// <summary>
        /// Команда для очистки обоих текстовых полей
        /// При выполнении вызывает метод <see cref="Clear"/>
        /// </summary>
        public ICommand ClearCommand { get; }

        /// <summary>
        /// Команда для установки примера текста в оба поля
        /// При выполнении вызывает метод <see cref="SetExample"/>
        /// </summary>
        public ICommand SetExampleCommand { get; }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="TwoWayBindingViewModel"/>
        /// Создание команд <see cref="SwapTextCommand"/>, <see cref="ClearCommand"/> и <see cref="SetExampleCommand"/>
        /// </summary>
        public TwoWayBindingViewModel()
        {
            SwapTextCommand = new RelayCommand(SwapText);
            ClearCommand = new RelayCommand(Clear);
            SetExampleCommand = new RelayCommand(SetExample);
        }

        /// <summary>
        /// Обменивает значения свойств <see cref="FirstText"/> и <see cref="SecondText"/>
        /// Использует кортеж для одновременного присваивания
        /// </summary>
        private void SwapText()
        {
            (FirstText, SecondText) = (SecondText, FirstText);
        }

        /// <summary>
        /// Очищает оба текстовых поля, устанавливая <see cref="FirstText"/> и <see cref="SecondText"/> в пустую строку
        /// </summary>
        private void Clear()
        {
            FirstText = string.Empty;
            SecondText = string.Empty;
        }

        /// <summary>
        /// Устанавливает пример текста: <see cref="FirstText"/> = "Завершение", <see cref="SecondText"/> = "работы"
        /// </summary>
        private void SetExample()
        {
            FirstText = "Завершение";
            SecondText = "работы";
        }

    }
}
