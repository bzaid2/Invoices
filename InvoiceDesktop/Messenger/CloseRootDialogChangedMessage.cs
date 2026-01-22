using CommunityToolkit.Mvvm.Messaging.Messages;

namespace InvoiceDesktop.Messenger
{
    internal class CloseRootDialogChangedMessage : 
        ValueChangedMessage<bool>
    {
        public CloseRootDialogChangedMessage(bool value) : base(value) { }
    }
}
