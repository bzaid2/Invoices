using Invoice.Entities.Interfaces;
using Microsoft.AspNetCore.Mvc;

// TODO: Lo ideal es crear DTOS para no exponer las entidades directamente.
namespace InvoiceApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly ILoggerManager _loggerService;
        private readonly IPerson _personService;
        private readonly IInvoice _invoiceService;

        public PersonController(ILoggerManager loggerService,
                                IPerson personService,
                                IInvoice invoiceService)
        {
            this._loggerService = loggerService;
            this._personService = personService;
            this._invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson([FromBody] Invoice.Entities.Models.Person person)
        {
            var createdPerson = await _personService.CreateAsync(person);
            return new OkObjectResult(createdPerson);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPersons()
        {
            var persons = await _personService.FindAllAsync();
            return new OkObjectResult(persons);
        }

        [HttpGet("{identification}")]
        public async Task<IActionResult> GetPersonByIdentification(string identification)
        {
            var person = await _personService.FindByIdentificationAsync(identification);
            if (person == null)
            {
                _loggerService.Information($"Person with identification: {identification} not found.");
                return new NotFoundResult();
            }
            return new OkObjectResult(person);
        }

        [HttpDelete("{identification}")]
        public async Task<IActionResult> DeletePersonByIdentification(string identification)
        {
            var person = await _personService.FindByIdentificationAsync(identification);
            if (person == null)
            {
                _loggerService.Information($"Person with identification: {identification} not found.");
                return new NotFoundResult();
            }
            var invoices = await _invoiceService.DeleteAllByPersonAsync(person.Id);
            var result = await _personService.DeleteByIdentificationAsync(person);
            if (!result)
            {
                _loggerService.Error($"Failed to delete person with identification: {identification}.");
                return new StatusCodeResult(500);
            }
            return new OkResult();
        }
    }
}
