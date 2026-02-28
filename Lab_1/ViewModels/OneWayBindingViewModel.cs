using System.Windows.Input;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации однонаправленной привязки (OneWay)
    /// Без использования CommunityToolkit.MVVM
    /// </summary>
    public class OneWayBindingViewModel : BaseViewModel
    {
        private string _sourceText = "Текст из ViewModel";

        /// <summary>
        /// Получает или устанавливает текст, который служит источником данных для однонаправленной привязки
        /// </summary>
        public string SourceText
        {
            get => _sourceText;
            set => SetProperty(ref _sourceText, value);
        }

        /// <summary>
        /// Команда для изменения значения свойства <see cref="SourceText"/>
        /// При выполнении вызывает метод <see cref="ChangeText"/>
        /// </summary>
        public ICommand ChangeTextCommand { get; }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="OneWayBindingViewModel"/>
        /// Создание команды <see cref="ChangeTextCommand"/>, связанной с методом <see cref="ChangeText"/>
        /// </summary>
        public OneWayBindingViewModel()
        {
            ChangeTextCommand = new RelayCommand(ChangeText);
        }

        /// <summary>
        /// Изменяет текст свойства <see cref="SourceText"/> на новое значение ("HI VM")
        /// Метод вызывается командой <see cref="ChangeTextCommand"/>
        /// </summary>
        private void ChangeText()
        {
            SourceText = $"HI VM";
        }
    }
}