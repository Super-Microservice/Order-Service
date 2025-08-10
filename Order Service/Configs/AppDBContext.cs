using Microsoft.EntityFrameworkCore;
using Order_Service.Model;

namespace Order_Service.Configs
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLineItems> OrderLineItems { get; set; }
    }
}
