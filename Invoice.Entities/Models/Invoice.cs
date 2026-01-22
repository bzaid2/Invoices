namespace Invoice.Entities.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }
        public int PersonId { get; set; }
    }
}
