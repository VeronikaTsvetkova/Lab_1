using System;
using System.Globalization;
using System.Windows.Data;

namespace Lab_1.Localization
{
    /// <summary>
    /// Преобразователь значений для множественной привязки (IMultiValueConverter), используемый в демонстрации работы триггеров
    /// Объединяет два булевых значения и возвращает локализованное сообщение в зависимости от их комбинации
    /// </summary>
    public class TriggerTextConverter : IMultiValueConverter
    {
        /// <summary>
        /// Преобразование массива значений в локализованную строку
        /// </summary>
        /// /// <param name="values">Массив значений, где:
        /// values[0] - булево значение, указывающее, достигнуто ли значение 50 (IsValueFifty);
        /// values[1] - булево значение, указывающее, введено ли ключевое слово (IsTextTrigger)</param>
        /// <param name="targetType">Целевой тип</param>
        /// <param name="parameter">Параметр преобразователя</param>
        /// <param name="culture">Культура для преобразования</param>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo language)
        {
            if (values.Length < 2)
            {
                return LocalizationManager.Instance["Triggers_Instructions"];
            }

            var isValueFifty = values[0] is bool b1 && b1;
            var isTextTrigger = values[1] is bool b2 && b2;

            return isValueFifty && isTextTrigger
                ? LocalizationManager.Instance["Triggers_ActivatedMessage"]
                : LocalizationManager.Instance["Triggers_Instructions"];
        }

        /// <summary>
        /// Обратное преобразование не поддерживается
        /// </summary>
        /// <param name="value">Преобразованное значение</param>
        /// <param name="targetTypes">Целевые типы</param>
        /// <param name="parameter">Параметр преобразователя</param>
        /// <param name="culture">Культура для преобразования</param>
        /// <returns>Данный метод всегда выбрасывает исключение <see cref="NotSupportedException"/></returns>
        /// <exception cref="NotSupportedException">Выбрасывается при вызове метода, так как обратное преобразование не поддерживается</exception>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo language)
        {
            throw new NotSupportedException();
        }
    }
}
