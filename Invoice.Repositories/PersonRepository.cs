using Invoice.Entities.Interfaces;
using Invoice.Entities.Models;
using LiteDB;

namespace Invoice.Repositories
{
    public class PersonRepository : IPerson
    {
        private const string TABLENAME = "people";
        public async Task<Person> CreateAsync(Person person)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Person>(TABLENAME);
                    col.Insert(person);
                    return person;
                });
            }
        }

        public async Task<bool> DeleteByIdentificationAsync(Person person)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Person>(TABLENAME);
                    return col.Delete(person.Id);
                });
            }
        }

        public async Task<IEnumerable<Person>> FindAllAsync()
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Person>(TABLENAME);
                    return col.FindAll();
                });
            }
        }

        public async Task<Person> FindByIdentificationAsync(string identification)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Person>(TABLENAME);
                    return col.FindOne(x => x.Identification.ToLower().Equals(identification.ToLower()));
                });
            }
        }

        public Person SelectedPerson { get; set; } = new Person();
    }
}
