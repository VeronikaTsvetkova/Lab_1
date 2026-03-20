using System.Windows.Controls;
using CodingSeb.Localization;
using Lab_1.ViewModels;

namespace Lab_1.Views
{
    /// <summary>
    /// Interaction logic for OneTimeBindingView.xaml
    /// </summary>
    public partial class OneTimeBindingView : UserControl
    {
        public OneTimeBindingView()
        {
            InitializeComponent();
            DataContext = new OneTimeBindingViewModel();
            UpdateLocalizedText();
            Loc.Instance.CurrentLanguageChanged += (_, __) => UpdateLocalizedText();
        }

        private void UpdateLocalizedText()
        {
            OneTimeSourceTextBox.Text = Loc.Tr("OneTime_TextBox_InitialValue");
        }
    }
}
