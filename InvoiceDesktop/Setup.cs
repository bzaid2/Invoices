using FluentValidation;
using Invoice.Entities.Interfaces;
using Invoice.Plugins;
using Invoice.Repositories;
using Invoice.Validator;
using Invoices.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace InvoiceDesktop
{
    internal class Setup
    {
        public static IServiceProvider ConfigureServices()
        {
            var sc = new ServiceCollection();

            // Services
            sc.AddSingleton<ILoggerManager, LoggerManager>();

            //sc.AddSingleton<IInvoice, InvoicesRepository>();
            //sc.AddSingleton<IPerson, PersonRepository>();
            // Alternar servicios y repositorios si se quiere probar el api
            sc.AddSingleton<IInvoice, InvoicesServices>();
            sc.AddSingleton<IPerson, PersonServices>();

            // Validations
            sc.AddValidatorsFromAssembly(Assembly.GetAssembly(typeof(InvoceValidations)));
            sc.AddValidatorsFromAssembly(Assembly.GetAssembly(typeof(PersonValidations)));

            // ViewModels
            sc.AddTransient<ViewModels.People.AddPersonViewModel>();
            sc.AddTransient<ViewModels.People.PeopleViewModel>();
            sc.AddTransient<ViewModels.Invoices.AddInvoiceViewModel>();
            sc.AddTransient<ViewModels.Invoices.InvoicesViewModel>();

            return sc.BuildServiceProvider();
        }
    }
}
