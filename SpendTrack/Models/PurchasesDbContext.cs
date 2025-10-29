using Microsoft.EntityFrameworkCore;

namespace SpendTrack.Models
{
    public class PurchasesDbContext : DbContext
    {
        public DbSet<Spending> Purchases { get; set; }

        public PurchasesDbContext(DbContextOptions<PurchasesDbContext> options) : base(options)
        {

        }
    }
}
