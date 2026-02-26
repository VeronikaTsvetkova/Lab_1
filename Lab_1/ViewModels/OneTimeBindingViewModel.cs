using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации одноразовой привязки
    /// Использует CommunityToolkit.MVVM с атрибутом [ObservableProperty]
    /// </summary>
    public partial class OneTimeBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для строкового значения
        /// </summary>
        [ObservableProperty]
        private string _initialValue = "Это значение загружается один раз";

        /// <summary>
        /// Поле для статического текста
        /// </summary>
        [ObservableProperty]
        private string _staticText = "Статический текст";

        /// <summary>
        /// Поле для начального числового значения
        /// </summary>
        [ObservableProperty]
        private int _initialNumber = 100;

        /// <summary>
        /// Команда для изменения всех значений свойств
        /// </summary>
        [RelayCommand]
        private void ChangeValues()
        {
            InitialValue = "Измененное значение";
            StaticText = "Новый статический текст";
            InitialNumber = 999;
        }
    }
}
