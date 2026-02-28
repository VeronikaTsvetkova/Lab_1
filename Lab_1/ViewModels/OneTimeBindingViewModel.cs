using System.Windows.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации одноразовой привязки
    /// Без использования CommunityToolkit.MVVM
    /// </summary>
    public class OneTimeBindingViewModel : BaseViewModel
    {
        private string _initialValue = "Это значение загружается один раз";

        private string _staticText = "Статический текст";

        private int _initialNumber = 100;

        /// <summary>
        /// Получает или устанавливает начальное строковое значение, предназначенное для демонстрации одноразовой привязки
        /// </summary>
        public string InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        /// <summary>
        /// Получает или устанавливает статический текст
        /// </summary>
        public string StaticText
        {
            get => _staticText;
            set => SetProperty(ref _staticText, value);
        }

        /// <summary>
        /// Получает или устанавливает начальное числовое значение
        /// </summary>
        public int InitialNumber
        {
            get => _initialNumber;
            set => SetProperty(ref _initialNumber, value);
        }

        /// <summary>
        /// Команда для изменения всех свойств ViewModel.
        /// При выполнении заменяет текущие значения на новые, чтобы проверить, обновятся ли элементы интерфейса при одноразовой привязке
        /// </summary>
        public ICommand ChangeValuesCommand { get; }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="OneTimeBindingViewModel"/>
        /// Создание команды <see cref="ChangeValuesCommand"/>, которая вызывает метод <see cref="ChangeValues"/>
        /// </summary>
        public OneTimeBindingViewModel()
        {
            ChangeValuesCommand = new RelayCommand(ChangeValues);
        }

        /// <summary>
        /// Изменение значений всех свойств ViewModel на новые
        /// </summary>
        private void ChangeValues()
        {
            InitialValue = "Измененное значение";
            StaticText = "Новый статический текст";
            InitialNumber = 999;
        }
    }
}
