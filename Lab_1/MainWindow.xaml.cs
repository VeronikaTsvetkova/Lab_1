using System.Windows;
using System.Windows.Controls;
using Lab_1.Localization;

namespace Lab_1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LanguageCombo_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageCombo.SelectedItem is ComboBoxItem item && item.Tag is string cultureName)
            {
                LocalizationManager.Instance.SetCulture(cultureName);
            }
        }    
    }
}
