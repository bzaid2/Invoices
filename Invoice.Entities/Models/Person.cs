namespace Invoice.Entities.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string MiddleName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Identification { get; set; } = default!; // Imagen de identificación ??

        public override string ToString()
        {
            return string.Concat(Name, " ", MiddleName, " ", LastName);
        }
    }
}
