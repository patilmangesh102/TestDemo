using Microsoft.EntityFrameworkCore;
namespace DBAPI.Models

{
    public class APDBContext : DbContext
    {
       
        public APDBContext(DbContextOptions<APDBContext> options) : base(options)
        {
            
        }

        public DbSet<Order> Orders { get; set; }
    }
}
