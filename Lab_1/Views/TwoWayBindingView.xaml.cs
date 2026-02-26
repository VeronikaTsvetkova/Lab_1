using System.Windows.Controls;
using Lab_1.ViewModels;

namespace Lab_1.Views
{
    /// <summary>
    /// Interaction logic for TwoWayBindingView.xaml
    /// </summary>
    public partial class TwoWayBindingView : UserControl
    {
        public TwoWayBindingView()
        {
            InitializeComponent();
            DataContext = new TwoWayBindingViewModel();
        }
    }
}
