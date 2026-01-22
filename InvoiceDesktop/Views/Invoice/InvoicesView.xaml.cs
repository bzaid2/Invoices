using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace InvoiceDesktop.Views.Invoice
{
    /// <summary>
    /// Lógica de interacción para InvoicesView.xaml
    /// </summary>
    public partial class InvoicesView : Window
    {
        public InvoicesView()
        {
            InitializeComponent();
            DataContext = App.Current.ServiceProvider.GetService<ViewModels.Invoices.InvoicesViewModel>();
        }
    }
}
