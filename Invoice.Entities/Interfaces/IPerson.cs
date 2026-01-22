using Invoice.Entities.Models;

namespace Invoice.Entities.Interfaces
{
    public interface IPerson
    {
        Person SelectedPerson { get; set; }
        Task<Person> FindByIdentificationAsync(string identification);
        Task<IEnumerable<Person>> FindAllAsync();
        Task<Person> CreateAsync(Person person);
        Task<bool> DeleteByIdentificationAsync(Person person);
    }
}
