using CommunityToolkit.Mvvm.Messaging;
using InvoiceDesktop.Messenger;
using MaterialDesignThemes.Wpf;
using System.Windows;

namespace InvoiceDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Snackbar Snackbar = new();
        public MainWindow()
        {
            InitializeComponent();
            WeakReferenceMessenger.Default.Register<CloseRootDialogChangedMessage>(
                this, (r, m) =>
                {
                    try
                    {
                        DialogHost.Close("RootDialog");
                    }
                    catch { }
                });
            WeakReferenceMessenger.Default.Register<RootSnackBarChangedMessage>(
                this, (r, m) => MainSnackbar.MessageQueue?.Enqueue(m.Value));

            Snackbar = MainSnackbar;
        }
    }
}