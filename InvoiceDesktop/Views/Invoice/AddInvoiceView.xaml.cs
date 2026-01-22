using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace InvoiceDesktop.Views.Invoice
{
    /// <summary>
    /// Lógica de interacción para AddInvoiceView.xaml
    /// </summary>
    public partial class AddInvoiceView : UserControl
    {
        public AddInvoiceView()
        {
            InitializeComponent();
            DataContext = App.Current.ServiceProvider.GetService<ViewModels.Invoices.AddInvoiceViewModel>();
        }
    }
}
