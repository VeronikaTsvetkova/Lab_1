using System.ComponentModel;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации триггеров
    /// Без использования CommunityToolkit.MVVM
    /// </summary>
    public class TriggersViewModel : BaseViewModel
    {
        private bool _isEnabled = true;

        private string _text = string.Empty;

        private double _value = 0;

        /// <summary>
        /// Получает или устанавливает флаг, включающий или отключающий элемент управления
        /// </summary>
        public bool IsEnabled
        {
            get => _isEnabled;
            set => SetProperty(ref _isEnabled, value);
        }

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
