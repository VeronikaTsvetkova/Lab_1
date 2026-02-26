using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации триггеров
    /// Использует CommunityToolkit.MVVM с атрибутом [ObservableProperty]
    /// </summary>
    public partial class TriggersViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для флага доступности элементов управления
        /// </summary>
        [ObservableProperty]
        private bool _isEnabled = true;

        /// <summary>
        /// Поле для хранения текстового значения
        /// </summary>
        private string _text = string.Empty;

        /// <summary>
        /// Поле для хранения числового значения
        /// </summary>
        private double _value = 0;

        /// <summary>
        /// Текстовое значение для демонстрации триггеров на основе текста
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
        /// Числовое значение для демонстрации триггеров на основе числовых условий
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
        /// Флаг, указывающий, что значение Value приблизительно равно 50
        /// </summary>
        public bool IsValueFifty => System.Math.Round(Value) == 50.0;

        /// <summary>
        /// Флаг, указывающий, что текст равен "Триггер"
        /// </summary>
        public bool IsTextTrigger => Text?.Trim() == "Триггер";
    }
}
