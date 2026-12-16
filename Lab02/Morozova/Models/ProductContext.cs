using System.Data.Entity;

namespace Morozova.Models
{
    public class ProductContext : DbContext
    {
        public ProductContext() : base("name=Morozova")
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
