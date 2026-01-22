using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace InvoiceDesktop.Views.People
{
    /// <summary>
    /// Lógica de interacción para AddPersonView.xaml
    /// </summary>
    public partial class AddPersonView : UserControl
    {
        public AddPersonView()
        {
            InitializeComponent();
            DataContext = App.Current.ServiceProvider.GetService<ViewModels.People.AddPersonViewModel>();
        }
    }
}
