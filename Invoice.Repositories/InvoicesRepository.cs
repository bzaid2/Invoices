using Invoice.Entities.Interfaces;
using LiteDB;

namespace Invoice.Repositories
{
    public class InvoicesRepository : IInvoice
    {
        private const string TABLENAME = "invoices";
        public async Task<Entities.Models.Invoice> CreateAsync(Entities.Models.Invoice invoice)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Entities.Models.Invoice>(TABLENAME);
                    col.Insert(invoice);
                    return invoice;
                });
            }
        }

        public async Task<bool> DeleteAllByPersonAsync(int personId)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var col = db.GetCollection<Entities.Models.Invoice>(TABLENAME);
                    return col.DeleteMany(x => x.PersonId == personId) > 0;
                });
            }
        }

        public async Task<IEnumerable<Entities.Models.Invoice>> FindAllByPersonAsync(int personId)
        {
            using (var db = new LiteDatabase(LocalData.fileDb))
            {
                return await Task.Run(() =>
                {
                    var result = db.GetCollection<Entities.Models.Invoice>(TABLENAME);
                    return result.Find(x => x.PersonId == personId);
                });
            }
        }
    }
}
