using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации двухсторонней привязки
    /// Использует CommunityToolkit.MVVM с атрибутом [ObservableProperty]
    /// </summary>
    public partial class TwoWayBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для первого текстового значения
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayText))]
        [NotifyPropertyChangedFor(nameof(CharacterCount))]
  
        private string _firstText = "Привет";

        /// <summary>
        /// Поле для второго текстового значения
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DisplayText))]
        [NotifyPropertyChangedFor(nameof(CharacterCount))]
 
        private string _secondText = "Мир";

        /// <summary>
        /// Вычисляемое свойство, объединяющее два текстовых значения
        /// </summary>
        public string DisplayText => $"{FirstText} {SecondText}";

        /// <summary>
        /// Вычисляемое свойство, возвращающее длину объединенного текста
        /// </summary>
        public int CharacterCount => DisplayText.Length;


        /// <summary>
        /// Команда для обмена текстовых значений местами
        /// </summary>
        [RelayCommand]
        private void SwapText()
        {
            (FirstText, SecondText) = (SecondText, FirstText);
          
        }

        /// <summary>
        /// Команда для очистки текстовых полей
        /// </summary>
        [RelayCommand]
        private void Clear()
        {
            FirstText = string.Empty;
            SecondText = string.Empty;
        
        }

        /// <summary>
        /// Команда для установки примера текста
        /// </summary>
        [RelayCommand]
        private void SetExample()
        {
            FirstText = "Завершение";
            SecondText = "работы";
 
        }

    }
}
