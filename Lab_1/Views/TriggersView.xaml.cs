using System.Windows.Controls;
using Lab_1.ViewModels;

namespace Lab_1.Views
{
    /// <summary>
    /// Interaction logic for TriggersView.xaml
    /// </summary>
    public partial class TriggersView : UserControl
    {
        public TriggersView()
        {
            InitializeComponent();
            DataContext = new TriggersViewModel();
        }
    }
}
