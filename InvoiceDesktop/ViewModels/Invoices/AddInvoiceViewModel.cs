using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FluentValidation;
using Invoice.Entities.Interfaces;
using InvoiceDesktop.Messenger;
using System.Windows.Input;

namespace InvoiceDesktop.ViewModels.Invoices
{
    internal partial class AddInvoiceViewModel : ObservableObject
    {
        private readonly ILoggerManager _loggerService;
        private readonly IPerson _personService;
        private readonly IInvoice _invoiceService;
        private readonly IValidator<Invoice.Entities.Models.Invoice> _invoiceValidator;

        [ObservableProperty]
        private decimal _total;

        public AddInvoiceViewModel(ILoggerManager loggerService,
                                   IPerson personService,
                                   IInvoice invoiceService,
                                   IValidator<Invoice.Entities.Models.Invoice> invoiceValidator)
        {
            this._loggerService = loggerService;
            this._personService = personService;
            this._invoiceService = invoiceService;
            this._invoiceValidator = invoiceValidator;
        }

        public ICommand AddCommand => new AsyncRelayCommand(AddAsync);

        private async Task AddAsync()
        {
            if (_personService.SelectedPerson == null) return;
            var invoice = new Invoice.Entities.Models.Invoice
            {
                CreatedAt = DateTime.Now,
                PersonId = _personService.SelectedPerson.Id,
                Total = Total
            };
            var validatorResult = await _invoiceValidator.ValidateAsync(invoice);
            if (!validatorResult.IsValid)
            {
                foreach (var err in validatorResult.Errors)
                {
                    _loggerService.Warning(string.Concat("Advertencia de validación al agregar una factura: ", err.ErrorMessage));
                    WeakReferenceMessenger.Default.Send(new ChildSnackBarChangedMessage(err.ErrorMessage));
                }
                return;
            }
            var result = await _invoiceService.CreateAsync(invoice);
            if (result.Id > 0)
            {
                WeakReferenceMessenger.Default.Send(new AddInvoiceChangedMessage(invoice));
                WeakReferenceMessenger.Default.Send(new ChildSnackBarChangedMessage($"Factura agregada exitosamente"));
                Total = 0;
            }
            else
                WeakReferenceMessenger.Default.Send(new ChildSnackBarChangedMessage("Ocurrió un error al registrar la factura."));
        }
    }
}
