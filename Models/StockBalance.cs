namespace WarehouseApp.Models
{
    public class StockBalance
    {
        public int Id { get; set; }

        public int ResourceId { get; set; }
        public Resource Resource { get; set; }

        public int UnitId { get; set; }
        public Unit Unit { get; set; }

        public double Quantity { get; set; }
    }
}
