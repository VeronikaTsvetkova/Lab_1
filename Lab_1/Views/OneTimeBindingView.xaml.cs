using System.Windows.Controls;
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
        }
    }
}
