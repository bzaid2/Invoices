using InvoiceDesktop.Views.Invoice;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls;

namespace InvoiceDesktop.Views.People
{
    /// <summary>
    /// Lógica de interacción para PeopleView.xaml
    /// </summary>
    public partial class PeopleView : UserControl
    {
        public PeopleView()
        {
            InitializeComponent();
            DataContext = App.Current.ServiceProvider.GetService<ViewModels.People.PeopleViewModel>();
        }

        private void AddPerson_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            DialogHost.Show(
                new AddPersonView(),
                "RootDialog",
                null,
                null,
                null);
        }

        private void dtg_personas_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var invoiceWindow = new InvoicesView();
            invoiceWindow.ShowDialog();
        }
    }
}
