namespace WarehouseApp.Models
{
    public class Receipt
    {
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public DateTime Date { get; set; }

        public ICollection<ReceiptResource> Resources { get; set; } = new List<ReceiptResource>();
    }

}
