using System.Windows.Input;
using Lab_1.Localization;

namespace Lab_1.ViewModels
{
    /// <summary>
    /// Модель представления для демонстрации однонаправленной привязки (OneWay Binding)
    /// Содержит свойство SourceText, которое обновляется через команду
    /// </summary>
    public class OneWayBindingViewModel : BaseViewModel
    {
        /// <summary>
        /// Поле для хранения значения свойства <see cref="SourceText"/>
        /// </summary>
        private string _sourceText = LocalizationManager.Instance["OneWay_SourceText"];
        /// <summary>
        /// Получает или задаёт исходный текст, используемый для демонстрации однонаправленной привязки
        /// При изменении вызов события PropertyChanged
        /// </summary>
        public string SourceText
        {
            get => _sourceText;
            set => SetProperty(ref _sourceText, value);
        }
        /// <summary>
        /// Команда, выполняющая метод <see cref="ChangeText"/> для изменения значения <see cref="SourceText"/>
        /// </summary>
        public ICommand ChangeTextCommand { get; }
        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="OneWayBindingViewModel"/>
        /// Создание команды <see cref="ChangeTextCommand"/> и подписка на событие изменения культуры для обновления локализованного текста
        /// </summary>
        public OneWayBindingViewModel()
        {
            ChangeTextCommand = new RelayCommand(ChangeText);
            LocalizationManager.Instance.CultureChanged += (_, __) =>
            {
                SourceText = LocalizationManager.Instance["OneWay_SourceText"];
            };
        }
        /// <summary>
        /// Изменение значения <see cref="SourceText"/> на новую локализованную строку
        /// </summary>
        private void ChangeText()
        {
            SourceText = LocalizationManager.Instance["OneWay_ChangedText"];
        }
    }
}
