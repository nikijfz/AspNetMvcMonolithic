using AspNetMvcMonolithic.Models.DomainModels.PersonAggrigates;
using AspNetMvcMonolithic.Models.DomainModels.ProductAggrigates;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcMonolithic.Models
{
    public class ProjectDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=.;Initial Catalog=AspNetMvcMonolithicDb;Integrated Security=True;Persist Security Info=False;TrustServerCertificate=True;");
            }
        }

        public DbSet<Person> Person { get; set; }
        public DbSet<Product> Product { get; set; }
    }
}
