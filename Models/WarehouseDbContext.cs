using Microsoft.EntityFrameworkCore;

namespace WarehouseApp.Models
{
    public class WarehouseDbContext : DbContext
    {
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<DocumentReceipt> DocumentReceipts { get; set; }
        public DbSet<ReceiptResource> ReceiptResources { get; set; }
        public DbSet<StockBalance> StockBalances { get; set; }

        public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
            : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Resource>().HasIndex(r => r.Name).IsUnique();
            modelBuilder.Entity<Unit>().HasIndex(u => u.Name).IsUnique();
            modelBuilder.Entity<DocumentReceipt>().HasIndex(r => r.Number).IsUnique();

            modelBuilder.Entity<ReceiptResource>()
                .HasOne(rr => rr.DocumentReceipt)
                .WithMany(r => r.ReceiptResources)
                .HasForeignKey(rr => rr.DocumentReceiptId);

            modelBuilder.Entity<StockBalance>()
                .HasIndex(b => new { b.ResourceId, b.UnitId }).IsUnique();
        }
    }

}
