using Lab_1.ViewModels;
using System.Windows;
using System.Windows.Controls;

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
        }

        private void ChangeDirectSource_Click(object sender, RoutedEventArgs e)
        {
           
            DirectSourceTextBox.Text = "HI";       
        }
    }
}
