using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FluentValidation;
using Invoice.Entities.Interfaces;
using Invoice.Entities.Models;
using InvoiceDesktop.Messenger;
using System.Windows.Input;

namespace InvoiceDesktop.ViewModels.People
{
    internal partial class AddPersonViewModel : ObservableObject
    {
        private readonly ILoggerManager _loggerService;
        private readonly IPerson _personService;
        private readonly IValidator<Person> _personValidatorService;

        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private string _middleName = string.Empty;
        [ObservableProperty]
        private string _lastName = string.Empty;
        [ObservableProperty]
        private string _identification = string.Empty;

        public AddPersonViewModel(ILoggerManager loggerService,
                                  IPerson personService,
                                  IValidator<Person> personValidatorService)
        {
            _loggerService = loggerService;
            _personService = personService;
            _personValidatorService = personValidatorService;
        }

        public ICommand AddCommand => new RelayCommand(Add);

        private async void Add()
        {
            var person = new Person
            {
                Identification = Identification,
                LastName = LastName,
                MiddleName = MiddleName,
                Name = Name
            };
            var validatorResult = await _personValidatorService.ValidateAsync(person);
            if (!validatorResult.IsValid)
            {
                foreach (var err in validatorResult.Errors)
                {
                    _loggerService.Warning(string.Concat("Advertencia de validación al agregar una persona: ", err.ErrorMessage));
                    WeakReferenceMessenger.Default.Send(new ChildSnackBarChangedMessage(err.ErrorMessage));
                }
                return;
            }
            var result = await _personService.CreateAsync(person);
            if (result.Id > 0)
            {
                WeakReferenceMessenger.Default.Send(new AddPersonChangedMessage(person));
                WeakReferenceMessenger.Default.Send(new CloseRootDialogChangedMessage(true));
                WeakReferenceMessenger.Default.Send(new RootSnackBarChangedMessage($"Persona '{person.Name}' agregada exitosamente"));
            }
            else
                WeakReferenceMessenger.Default.Send(new ChildSnackBarChangedMessage("Ocurrió un error al registrar la persona"));
        }
    }
}
