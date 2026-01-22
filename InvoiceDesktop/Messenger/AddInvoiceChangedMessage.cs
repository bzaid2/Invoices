using CommunityToolkit.Mvvm.Messaging.Messages;

namespace InvoiceDesktop.Messenger
{
    internal class AddInvoiceChangedMessage : 
        ValueChangedMessage<Invoice.Entities.Models.Invoice>
    {
        public AddInvoiceChangedMessage(Invoice.Entities.Models.Invoice value) : base(value) { }
    }
}
