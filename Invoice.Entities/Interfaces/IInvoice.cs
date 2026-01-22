namespace Invoice.Entities.Interfaces
{
    public interface IInvoice
    {
        Task<Models.Invoice> CreateAsync(Models.Invoice invoice);
        Task<bool> DeleteAllByPersonAsync(int personId);
        Task<IEnumerable<Models.Invoice>> FindAllByPersonAsync(int personId);
    }
}
