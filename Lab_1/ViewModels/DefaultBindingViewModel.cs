using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации привязки по умолчанию
    /// Использует CommunityToolkit.MVVM с атрибутом [ObservableProperty]
    /// </summary>
    public partial class DefaultBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для текстового значения
        /// </summary>
        [ObservableProperty]
        private string _textValue = "Значение по умолчанию";

        /// <summary>
        /// Поле для числового значения
        /// </summary>
        [ObservableProperty]
        private int _numberValue = 42;

        /// <summary>
        /// Поле для логического значения (флаг)
        /// </summary>
        [ObservableProperty]
        private bool _isChecked = true;
    }
}
