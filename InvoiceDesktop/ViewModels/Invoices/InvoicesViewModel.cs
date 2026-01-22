using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Invoice.Entities.Interfaces;
using InvoiceDesktop.Messenger;

namespace InvoiceDesktop.ViewModels.Invoices
{
    internal partial class InvoicesViewModel : ObservableObject
    {
        private readonly ILoggerManager _loggerService;
        private readonly IPerson _personService;
        private readonly IInvoice _invoiceService;

        [ObservableProperty]
        private string _fullName = string.Empty;
        [ObservableProperty]
        private List<Invoice.Entities.Models.Invoice> _invoices = new List<Invoice.Entities.Models.Invoice>();

        public InvoicesViewModel(ILoggerManager loggerService,
                                 IPerson personService,
                                 IInvoice invoiceService)
        {
            this._loggerService = loggerService;
            this._personService = personService;
            this._invoiceService = invoiceService;
            Load();
            WeakReferenceMessenger.Default.Register<AddInvoiceChangedMessage>(this, (r, m) => AddInvoice(m.Value));
        }

        private void AddInvoice(Invoice.Entities.Models.Invoice value)
        {
            var invoicesList = Invoices;
            invoicesList.Add(value);
            Invoices = new List<Invoice.Entities.Models.Invoice>();
            Invoices = invoicesList;
        }

        private void Load()
        {
            FullName = _personService.SelectedPerson.ToString() ?? string.Empty;
            Task.Run(async () =>
            {
                _loggerService.Information("Cargando el listado de facturas de la base de datos");
                var result = await _invoiceService.FindAllByPersonAsync(_personService.SelectedPerson.Id);
                Invoices = result.ToList();
                _loggerService.Information(string.Concat("Se encontrarón: ", Invoices.Count(), " facturas del cliente"));
            });
        }
    }
}
