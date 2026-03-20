using CodingSeb.Localization;
using CodingSeb.Localization.Loaders;

namespace Lab_1.Localization
{
    /// <summary>
    /// Предоставляет статический метод для инициализации локализации приложения
    /// Добавление всех локализованных строк для русского и английского языков
    /// </summary>
    public static class LocalizationSetup
    {
        /// <summary>
        /// Инициализация системы локализации: добавление всех переводов и настройка параметров
        /// </summary>
        public static void Initialize()
        {
            // MainWindow.xaml
            Add("MainWindow_Title", "Лабораторная работа 1", "Lab Work 1");
            Add("MainWindow_Tab_DefaultBinding", "Привязка по умолчанию", "Default Binding");
            Add("MainWindow_Tab_TwoWayBinding", "Двухсторонняя привязка", "Two-way Binding");
            Add("MainWindow_Tab_OneTimeBinding", "Одноразовая привязка", "One-time Binding");
            Add("MainWindow_Tab_OneWayBinding", "Односторонняя привязка", "One-way Binding");
            Add("MainWindow_Tab_Triggers", "Триггеры", "Triggers");
            Add("MainWindow_LanguageLabel", "Язык:", "Language:");
            Add("MainWindow_Language_Russian", "Русский", "Russian");
            Add("MainWindow_Language_English", "Английский", "English");
            Add("MainWindow_ShowMessageButton", "Показать сообщение", "Show message");
            Add("MainWindow_MessageTitle", "Сообщение", "Message");
            Add("MainWindow_MessageBody", "Переключение языка работает динамически.", "Language switching works dynamically.");

            //DefaultBindingView.xaml
            Add("DefaultBinding_Title", "Привязка по умолчанию", "Default Binding");
            Add("DefaultBinding_Example1_Title", "Пример 1: Прямая привязка к элементам интерфейса", "Example 1: Direct binding to UI elements");
            Add("DefaultBinding_Label_TextBox", "Текстовое поле:", "TextBox:");
            Add("DefaultBinding_Label_LabelBound", "Метка (привязана к TextBox):", "Label (bound to TextBox):");
            Add("DefaultBinding_Example2_Title", "Пример 2: Привязка через ViewModel", "Example 2: Binding via ViewModel");
            Add("DefaultBinding_Label_TextBoxInt", "Текстовое поле (int):", "TextBox (int):");
            Add("DefaultBinding_Label_CheckBox", "Флажок:", "CheckBox:");
            Add("DefaultBinding_Label_ValuesHeader", "Отображение значений:", "Displayed values:");
            Add("DefaultBinding_Value_TextLabel", "Текст:", "Text:");
            Add("DefaultBinding_Value_NumberLabel", "Число:", "Number:");
            Add("DefaultBinding_Value_IsCheckedLabel", "Выбрано:", "Checked:");

            //OneTimeBindingView.xaml
            Add("OneTime_Title", "Одноразовая привязка", "One-time Binding");
            Add("OneTime_Description", "Одноразовая привязка загружает значение только один раз при инициализации и не обновляется при изменении источника.", "One-time binding loads a value only once during initialization and does not update when the source changes.");
            Add("OneTime_Example1_Title", "Пример 1: Прямая одноразовая привязка", "Example 1: Direct one-time binding");
            Add("OneTime_Label_TextBox", "Текстовое поле:", "TextBox:");
            Add("OneTime_TextBox_InitialValue", "Начальное значение", "Initial value");
            Add("OneTime_Label_LabelOneTime", "Метка (OneTime):", "Label (OneTime):");
            Add("OneTime_Note_TextBoxNoUpdate", "Если изменить значение в TextBox, Label не изменится.", "If you change the value in the TextBox, the Label will not change.");
            Add("OneTime_Example2_Title", "Пример 2: Одноразовая привязка через ViewModel", "Example 2: One-time binding via ViewModel");
            Add("OneTime_Button_ChangeValues", "Изменить значения в ViewModel", "Change values in ViewModel");
            Add("OneTime_Note_NoUpdate", "Элементы с OneTime привязкой не обновятся!", "Elements with OneTime binding will not update!");
            //OneWayBindingView.xaml
            Add("OneWay_Title", "Односторонняя привязка", "One-way Binding");
            Add("OneWay_Description", "Сравнение двух подходов: прямая привязка между элементами и привязка через ViewModel.", "Comparison of two approaches: direct binding between elements and binding via ViewModel.");
            Add("OneWay_Group_DirectBinding", "1. Прямая привязка", "1. Direct binding");
            Add("OneWay_Direct_Description", "Привязка напрямую от одного элемента UI к другому через ElementName.", "Binding directly from one UI element to another via ElementName.");
            Add("OneWay_Label_TextBox", "Текстовое поле:", "TextBox:");
            Add("OneWay_Label_TextBlock", "Текстовый блок:", "TextBlock:");
            Add("OneWay_Direct_TextBox_InitialText", "Прямой текст", "Direct text");
            Add("OneWay_Button_ChangeInCode", "Изменить в коде", "Change in code");
            Add("OneWay_Group_MvvmBinding", "2. Привязка через MVVM", "2. Binding via MVVM");
            Add("OneWay_Button_ChangeViaViewModel", "Изменить через ViewModel", "Change via ViewModel");

            //TwoWayBindingView.xaml
            Add("TwoWay_Title", "Двухсторонняя привязка", "Two-way Binding");
            Add("TwoWay_Description", "Двухсторонняя привязка позволяет синхронизировать данные в обе стороны.", "Two-way binding allows you to synchronize data in both directions.");
            Add("TwoWay_Example1_Title", "Пример 1: Прямая двусторонняя привязка между элементами", "Example 1: Direct two-way binding between elements");
            Add("TwoWay_Label_TextBox1", "Текстовое поле 1:", "TextBox 1:");
            Add("TwoWay_Label_TextBox2TwoWay", "Текстовое поле 2 (TwoWay привязка):", "TextBox 2 (TwoWay binding):");
            Add("TwoWay_Example2_Title", "Пример 2: Двухсторонняя привязка через ViewModel", "Example 2: Two-way binding via ViewModel");
            Add("TwoWay_Group_TextBox1", "Текстовое поле 1", "TextBox 1");
            Add("TwoWay_Group_TextBox2", "Текстовое поле 2", "TextBox 2");
            Add("TwoWay_Group_CombinedText", "Объединенный текст", "Combined text");
            Add("TwoWay_Button_Swap", "Поменять местами", "Swap");
            Add("TwoWay_Button_Clear", "Очистить", "Clear");
            Add("TwoWay_Button_FillExample", "Заполнить примером", "Fill with example");

            //Triggers.xaml
            Add("Triggers_Title", "Триггеры", "Triggers");
            Add("Triggers_Description", "Триггеры позволяют изменять свойства элементов при определенных условиях...", "Triggers allow you to change element properties under certain conditions...");
            Add("Triggers_Section_PropertyTrigger", "1. Триггеры свойства", "1. Property trigger");
            Add("Triggers_Button_HoverCursor", "Навести курсор", "Hover cursor");
            Add("Triggers_Section_DataTrigger", "2. Триггеры данных", "2. Data trigger");
            Add("Triggers_Checkbox_EnableButton", "Включить кнопку", "Enable button");
            Add("Triggers_Button_Button", "Кнопка", "Button");
            Add("Triggers_Section_MultiTrigger", "3. Множественный триггер", "3. Multi trigger");
            Add("Triggers_Button_HoverFocus", "Навести + Фокус", "Hover + Focus");
            Add("Triggers_Section_EventTrigger", "4. Триггеры события", "4. Event trigger");
            Add("Triggers_Section_MultiDataTrigger", "5. Множественный триггер данных", "5. Multi-data trigger");
            Add("Triggers_Label_Value", "Значение:", "Value:");
            Add("Triggers_Label_Text", "Текст:", "Text:");
            Add("Triggers_Instructions", "Установите Slider на 50 и введите 'Триггер' в TextBox.", "Set the Slider to 50 and type 'Trigger' in the TextBox.");
            Add("Triggers_ActivatedMessage", "✓ ТРИГГЕР АКТИВИРОВАН! Оба условия выполнены!", "✓ TRIGGER ACTIVATED! Both conditions are met!");
            Add("Triggers_TriggerWord", "Триггер", "Trigger");

            //Для VM
            Add("DefaultBinding_DefaultText", "Значение по умолчанию", "Default value");
            Add("OneTime_InitialValue", "Это значение загружается один раз", "This value is loaded once");
            Add("OneTime_StaticText", "Статический текст", "Static text");
            Add("OneTime_ChangedValue", "Измененное значение", "Changed value");
            Add("OneTime_NewStaticText", "Новый статический текст", "New static text");
            Add("OneWay_SourceText", "Текст из ViewModel", "Text from ViewModel");
            Add("OneWay_ChangedText", "Привет", "Hello");
            Add("TwoWay_FirstText", "Привет", "Hello");
            Add("TwoWay_SecondText", "Мир", "World");
            Add("TwoWay_SetExample_First", "Завершение", "Completion");
            Add("TwoWay_SetExample_Second", "работы", "work");

            Loc.Instance.FallbackLanguage = "ru";
            Loc.Instance.UseFallbackLanguage = true;
            Loc.Instance.CurrentLanguage = "ru";
        }

        /// <summary>
        /// Добавление перевода строки для русского и английского языка
        /// </summary>
        /// <param name="key">Уникальный ключ строки</param>
        /// <param name="ru">Текст на русском языке</param>
        /// <param name="en">Текст на английском языке</param>
        private static void Add(string key, string ru, string en)
        {
            LocalizationLoader.Instance.AddTranslation(key, "ru", ru);
            LocalizationLoader.Instance.AddTranslation(key, "en", en);
        }
    }
}
