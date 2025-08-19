namespace WarehouseApp.Models
{
    public class ReceiptResource
    {
        public int Id { get; set; }
        public int DocumentReceiptId { get; set; }
        public DocumentReceipt DocumentReceipt { get; set; } = null!;

        public int ResourceId { get; set; }
        public Resource Resource { get; set; } = null!;

        public int UnitId { get; set; }
        public Unit Unit { get; set; } = null!;

        public decimal Quantity { get; set; }
    }

}
