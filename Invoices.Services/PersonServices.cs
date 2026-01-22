using Invoice.Entities.Interfaces;
using Invoice.Entities.Models;
using System.Net.Http.Json;

namespace Invoices.Services
{
    public class PersonServices : IPerson
    {
        public const string ENDPOINT = "person";
        public Person SelectedPerson { get; set; }

        HttpClient client = new HttpClient();

        public PersonServices()
        {
            client.BaseAddress = new Uri(LocalUrl.url);
        }

        public async Task<Person> CreateAsync(Person person)
        {
            var result = await client.PostAsJsonAsync<Person>(ENDPOINT, person);
            return result.Content.ReadFromJsonAsync<Person>().Result!;
        }

        public async Task<bool> DeleteByIdentificationAsync(Person person)
        {
            var result = await client.DeleteAsync(string.Concat(ENDPOINT,"/",person.Id));
            return result.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<Person>> FindAllAsync()
        {
            return await client.GetFromJsonAsync<List<Person>>(ENDPOINT);
        }

        public async Task<Person> FindByIdentificationAsync(string identification)
        {
            var result = await client.GetFromJsonAsync<Person>(string.Concat(ENDPOINT,"/",identification));
            return result!;
        }
    }
}
