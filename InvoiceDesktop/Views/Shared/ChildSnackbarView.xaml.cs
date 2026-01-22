using CommunityToolkit.Mvvm.Messaging;
using InvoiceDesktop.Messenger;
using MaterialDesignThemes.Wpf;
using System.Windows.Controls;

namespace InvoiceDesktop.Views.Shared
{
    /// <summary>
    /// Lógica de interacción para ChildSnackbarView.xaml
    /// </summary>
    public partial class ChildSnackbarView : UserControl
    {
        public static Snackbar Snackbar = new();
        public ChildSnackbarView()
        {
            InitializeComponent();
            WeakReferenceMessenger.Default.Register<ChildSnackBarChangedMessage>(
                this, (r, m) => MainSnackbar.MessageQueue?.Enqueue(m.Value));

            Snackbar = MainSnackbar;
        }
    }
}
