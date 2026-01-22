using Invoice.Entities.Interfaces;
using System.Net.Http.Json;

namespace Invoices.Services
{
    public class InvoicesServices : IInvoice
    {
        public const string ENDPOINT = "invoices";

        HttpClient client = new HttpClient();
        public InvoicesServices()
        {
            client.BaseAddress = new Uri(LocalUrl.url);
        }
        public async Task<Invoice.Entities.Models.Invoice> CreateAsync(Invoice.Entities.Models.Invoice invoice)
        {
            var result = await client.PostAsJsonAsync<Invoice.Entities.Models.Invoice>(ENDPOINT, invoice);
            return result.Content.ReadFromJsonAsync<Invoice.Entities.Models.Invoice>().Result!;
        }

        public async Task<bool> DeleteAllByPersonAsync(int personId)
        {
            var result = await client.DeleteAsync(string.Concat(ENDPOINT, "/invoices/", personId));
            return result.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<Invoice.Entities.Models.Invoice>> FindAllByPersonAsync(int personId)
        {
            var result = await client.GetFromJsonAsync<List<Invoice.Entities.Models.Invoice>>(string.Concat(ENDPOINT, "/invoices/", personId));
            return result!;
        }
    }
}
