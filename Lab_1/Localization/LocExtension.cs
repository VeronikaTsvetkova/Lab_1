using System.Windows.Data;
using System.Windows.Markup;

namespace Lab_1.Localization
{
    /// <summary>
    /// Предоставляет расширение разметки XAML для привязки к локализованным строкам
    /// </summary>
    [MarkupExtensionReturnType(typeof(BindingExpression))]
    public class LocExtension : MarkupExtension
    {
        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="LocExtension"/> без указания ключа
        /// </summary>
        public LocExtension()
        {
        }

        /// <summary>
        /// Инициализация нового экземпляра класса <see cref="LocExtension"/> с указанием ключа ресурса
        /// </summary>
        public LocExtension(string key)
        {
            Key = key;
        }

        /// <summary>
        /// Получает или задаёт ключ локализованной строки
        /// </summary>
        [ConstructorArgument("key")]
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Возвращает объект, который может быть использован в качестве значения свойства в XAML
        /// Создание привязки к индексатору LocalizationManager.Instance с указанным ключом
        /// </summary>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                return string.Empty;
            }

            var binding = new Binding($"[{Key}]")
            {
                Source = LocalizationManager.Instance,
                Mode = BindingMode.OneWay
            };

            return binding.ProvideValue(serviceProvider);
        }
    }
}
