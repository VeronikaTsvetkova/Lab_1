using System.Windows;
using System.Windows.Controls;
using CodingSeb.Localization;
using Lab_1.ViewModels;

namespace Lab_1.Views
{
    /// <summary>
    /// Interaction logic for OneWayBindingView.xaml
    /// </summary>
    public partial class OneWayBindingView : UserControl
    {
        public OneWayBindingView()
        {
            InitializeComponent();
            DataContext = new OneWayBindingViewModel();
            UpdateLocalizedText();
            Loc.Instance.CurrentLanguageChanged += (_, __) => UpdateLocalizedText();
        }

        private void ChangeDirectSource_Click(object sender, RoutedEventArgs e)
        {
            DirectSourceTextBox.Text = Loc.Tr("OneWay_ChangedText");
        }

        private void UpdateLocalizedText()
        {
            DirectSourceTextBox.Text = Loc.Tr("OneWay_Direct_TextBox_InitialText");
        }
    }
}
