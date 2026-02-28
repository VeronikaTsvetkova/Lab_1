using System.ComponentModel;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации привязки по умолчанию
    /// Без использования CommunityToolkit.MVVM
    /// </summary>
    public class DefaultBindingViewModel : BaseViewModel
    {
        private string _textValue = "Значение по умолчанию";

        private int _numberValue = 42;

        private bool _isChecked = true;

        /// <summary>
        /// Текстовое значение
        /// </summary>
        public string TextValue
        {
            get => _textValue;
            set => SetProperty(ref _textValue, value);
        }

        /// <summary>
        /// Числовое значение
        /// </summary>
        public int NumberValue
        {
            get => _numberValue;
            set => SetProperty(ref _numberValue, value);
        }

        /// <summary>
        /// Логический флаг
        /// </summary>
        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }
    }
}
