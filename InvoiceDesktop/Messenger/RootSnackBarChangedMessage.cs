using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceDesktop.Messenger
{
    internal class RootSnackBarChangedMessage :
        ValueChangedMessage<string>
    {
        public RootSnackBarChangedMessage(string value) : base(value) { }
    }
}
