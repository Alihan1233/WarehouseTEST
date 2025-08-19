namespace WarehouseApp.Models
{
    public class DocumentReceipt
    {
        public int Id { get; set; }
        public string Number { get; set; } = null!;
        public DateTime Date { get; set; }
        public List<ReceiptResource> ReceiptResources { get; set; } = new();
    }
}
