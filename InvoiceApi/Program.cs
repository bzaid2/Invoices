using FluentValidation;
using Invoice.Validator;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddScoped<Invoice.Entities.Interfaces.ILoggerManager, Invoice.Plugins.LoggerManager>();
builder.Services.AddScoped<Invoice.Entities.Interfaces.IInvoice, Invoice.Repositories.InvoicesRepository>();
builder.Services.AddScoped<Invoice.Entities.Interfaces.IPerson, Invoice.Repositories.PersonRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
