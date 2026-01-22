using Invoice.Entities.Interfaces;
using Microsoft.AspNetCore.Mvc;

// TODO: Lo ideal es crear DTOS para no exponer las entidades directamente.
namespace InvoiceApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly ILoggerManager _loggerService;
        private readonly IInvoice _invoiceService;

        public InvoicesController(ILoggerManager loggerService,
                                  IInvoice invoiceService)
        {
            this._loggerService = loggerService;
            this._invoiceService = invoiceService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvoice([FromBody] Invoice.Entities.Models.Invoice invoice)
        {
            invoice.CreatedAt = DateTime.Now;
            var createdInvoice = await _invoiceService.CreateAsync(invoice);
            return new OkObjectResult(createdInvoice);
        }
        // GET: /Invoices/{personId}
        [HttpGet("{personId:int}")]
        public async Task<IActionResult> GetAllByPerson(int personId)
        {
            var invoices = await _invoiceService.FindAllByPersonAsync(personId);
            return new OkObjectResult(invoices);
        }
        [HttpDelete("{personId:int}")]
        public async Task<IActionResult> DeleteAllByPerson(int personId)
        {
            var invoices = await _invoiceService.FindAllByPersonAsync(personId);
            if (invoices == null || !invoices.Any())
            {
                _loggerService.Information($"No invoices found for personId: {personId}.");
                return new NotFoundResult();
            }

            var result = await _invoiceService.DeleteAllByPersonAsync(personId);
            if (!result)
            {
                _loggerService.Error($"Failed to delete invoices for personId: {personId}.");
                return new StatusCodeResult(500);
            }

            return new OkResult();
        }
    }
}
