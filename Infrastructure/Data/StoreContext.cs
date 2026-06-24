using Core.Entities;
using Infrastructure.Config;
using Microsoft.EntityFrameworkCore; 

namespace Infrastructure.Data;

public class StoreContext (DbContextOptions<StoreContext> options) : DbContext(options)
{
   public DbSet<Product> Products { get; set; } // DbSet is a collection of entities that can be queried from the database. It represents a table in the database and allows you to perform CRUD operations on that table.


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly); // This line of code is used to apply all the entity configurations defined in the assembly where the ProductConfiguration class is located. It scans the assembly for any classes that implement the IEntityTypeConfiguration<T> interface and applies their configurations to the model builder. This allows you to centralize your entity configurations in separate classes and keep your DbContext class clean and organized.
    }
}