using System.Windows.Controls;
using Lab_1.ViewModels;

namespace Lab_1.Views
{
    /// <summary>
    /// Interaction logic for DefaultBindingView.xaml
    /// </summary>
    public partial class DefaultBindingView : UserControl
    {
        public DefaultBindingView()
        {
            InitializeComponent();
            DataContext = new DefaultBindingViewModel();
        }
    }
}
