# Invoices

El aplicativo posee dos modos de prueba, uno haciendo uso del API mediante REST y el otro directamente haciendo consultas a la base de datos local.

Se puede definir como patrón repositorio y patrón servicio, para acceder a esta configuración. Es necesario ir al proyecto "InvoiceDesktop/Setup" y en el apartado de los servicios se puede comentar si se desea utilizar una u otra implementación.

```c#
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
```

El proyecto contempla una situación real de escalabilidad, con procesos atomizados. Esto quiere decir que si en el futuro se desea cambiar el front, las clases bases pueden ser reutilizadas al 100%. 
