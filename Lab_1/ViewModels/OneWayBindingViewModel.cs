using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации однонаправленной привязки (OneWay)
    /// </summary>
    public partial class OneWayBindingViewModel : BaseViewModel
    {

        /// <summary>
        /// Поле для исходного текста, который будет отображаться в интерфейсе
        /// </summary>
        [ObservableProperty]
      
        private string _sourceText = "Текст из ViewModel";

        /// <summary>
        /// Команда для изменения текстового значения
        /// </summary>
        [RelayCommand]
        private void ChangeText()
        {
            SourceText = $"HI VM";

          
        }

       
    }
}