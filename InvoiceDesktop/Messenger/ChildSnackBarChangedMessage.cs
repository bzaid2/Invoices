using CommunityToolkit.Mvvm.Messaging.Messages;

namespace InvoiceDesktop.Messenger
{
    internal class ChildSnackBarChangedMessage :
        ValueChangedMessage<string>
    {
        public ChildSnackBarChangedMessage(string value) : base(value){}
    }
}
