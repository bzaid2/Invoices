using CommunityToolkit.Mvvm.Messaging.Messages;
using Invoice.Entities.Models;

namespace InvoiceDesktop.Messenger
{
    internal class AddPersonChangedMessage : 
        ValueChangedMessage<Person>
    {
        public AddPersonChangedMessage(Person value) : base(value) { }
    }
}
