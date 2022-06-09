using Microsoft.EntityFrameworkCore;

namespace KMOManager
{
    public class Context : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Audience> Audiences { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = System.Environment.GetEnvironmentVariable("KMOMANAGER_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new System.InvalidOperationException("Set KMOMANAGER_CONNECTION_STRING before starting KMOManager.");

            optionsBuilder.UseSqlServer(connectionString);
        }

    }

}
