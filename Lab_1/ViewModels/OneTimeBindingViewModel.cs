using System.Windows.Input;
using Lab_1.Localization;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Модель представления для демонстрации режима однократной привязки 
    /// Содержит свойства, значения которых устанавливаются при инициализации, но могут быть изменены
    /// с помощью команды, поддерживает обновление локализованных строк при смене языка
    /// </summary>
    public class OneTimeBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для хранения значения свойства <see cref="InitialValue"/>
        /// </summary>
        private string _initialValue = LocalizationManager.GetString("OneTime_InitialValue");

        /// <summary>
        /// Поле для хранения значения свойства <see cref="StaticText"/>
        /// </summary>
        private string _staticText = LocalizationManager.GetString("OneTime_StaticText");

        /// <summary>
        /// Поле для хранения значения свойства <see cref="InitialNumber"/>
        /// </summary>
        private int _initialNumber = 100;

        /// <summary>
        /// Получает или задаёт начальное строковое значение, которое используется для демонстрации однократной привязки
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public string InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        /// <summary>
        /// Получает или задаёт статический текст, который также участвует в привязке одноратной привязке
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public string StaticText
        {
            get => _staticText;
            set => SetProperty(ref _staticText, value);
        }

        /// <summary>
        /// Получает или задаёт начальное числовое значение для демонстрации привязки
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public int InitialNumber
        {
            get => _initialNumber;
            set => SetProperty(ref _initialNumber, value);
        }

        /// <summary>
        /// Команда для изменения значений свойств
        /// Выполняет метод <see cref="ChangeValues"/>
        /// </summary>
        public ICommand ChangeValuesCommand { get; }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="OneTimeBindingViewModel"/>
        /// Создание команды <see cref="ChangeValuesCommand"/> и подписка на событие изменения языка для обновления локализованных строк
        /// </summary>
        public OneTimeBindingViewModel()
        {
            ChangeValuesCommand = new RelayCommand(ChangeValues);
            LocalizationManager.CultureChanged += (_, __) =>
            {
                InitialValue = LocalizationManager.GetString("OneTime_InitialValue");
                StaticText = LocalizationManager.GetString("OneTime_StaticText");
            };
        }

        /// <summary>
        /// Изменение значений свойств на новые, демонстрируя обновление данных 
        /// даже при использовании OneTime Binding (обновление в ViewModel не приводит
        /// к автоматическому обновлению в представлении, если привязка была OneTime)
        /// </summary>
        private void ChangeValues()
        {
            InitialValue = LocalizationManager.GetString("OneTime_ChangedValue");
            StaticText = LocalizationManager.GetString("OneTime_NewStaticText");
            InitialNumber = 999;
        }
    }
}
