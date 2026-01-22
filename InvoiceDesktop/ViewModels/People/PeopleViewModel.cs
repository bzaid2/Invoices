using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Invoice.Entities.Interfaces;
using Invoice.Entities.Models;
using InvoiceDesktop.Messenger;
using System.Windows.Input;

namespace InvoiceDesktop.ViewModels.People
{
    internal partial class PeopleViewModel : ObservableObject
    {
        private readonly ILoggerManager _loggerService;
        private readonly IPerson _personService;
        private readonly IInvoice _invoiceService;
        [ObservableProperty]
        private bool _isLoading = false;
        [ObservableProperty]
        private List<Person> _peopleList = new List<Person>();
        
        private Person _selectedPerson = new Person();

        public PeopleViewModel(ILoggerManager loggerService,
                               IPerson personService,
                               IInvoice invoiceService)
        {
            this._loggerService = loggerService;
            this._personService = personService;
            this._invoiceService = invoiceService;
            Load();
            WeakReferenceMessenger.Default.Register<AddPersonChangedMessage>(this, (r, m) => AddPerson(m.Value));
        }

        public ICommand DeleteCommand => new AsyncRelayCommand(DeleteAsync);

        private void AddPerson(Person person)
        {
            var peopleList = PeopleList;
            peopleList.Add(person);
            PeopleList = new List<Person>();
            PeopleList = peopleList;
        }

        private async Task DeleteAsync()
        {
            if (SelectedPerson == null || SelectedPerson.Id == 0)
            {
                WeakReferenceMessenger.Default.Send(new RootSnackBarChangedMessage("Seleccione una persona para eliminar."));
                return;
            }
            var invoicesDeleteResult = await _invoiceService.DeleteAllByPersonAsync(SelectedPerson.Id); // Puede no tener facturas. Implementar una consulta previa y solicitar confirmación.
            var result = await _personService.DeleteByIdentificationAsync(SelectedPerson);
            string message = result ? "Persona eliminada correctamente." : "Error al eliminar la persona.";
            WeakReferenceMessenger.Default.Send(new RootSnackBarChangedMessage(message));
            if (result) RemovePerson(SelectedPerson);
            SelectedPerson = new Person();
        }

        private void Load()
        {
            IsLoading = true;
            Task.Run(async () =>
            {
                _loggerService.Information("Cargando el listado de personas de la base de datos");
                var result = await _personService.FindAllAsync();
                PeopleList = result.ToList();
                _loggerService.Information(string.Concat("Se encontrarón: ", PeopleList.Count(), " personas"));
                IsLoading = false;
            });
        }

        private void RemovePerson(Person person)
        {
            var peopleList = PeopleList;
            peopleList.Remove(person);
            PeopleList = new List<Person>();
            PeopleList = peopleList;
        }

        public Person SelectedPerson
        { 
            get => _selectedPerson;
            set
            {
                _selectedPerson = value;
                SetProperty(ref _selectedPerson, value);
                _personService.SelectedPerson = value;
            }
        }
    }
}
