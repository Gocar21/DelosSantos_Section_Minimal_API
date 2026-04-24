using Microsoft.EntityFrameworkCore;
using ProductAPI.Models;

namespace ProductAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product>  Products  { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Supplier> Suppliers  { get; set; }
        public DbSet<Customer> Customers  { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Hardware",        Description = "Tools and building materials" },
                new Category { CategoryId = 2, Name = "School Supplies", Description = "Notebooks, pens, and school items" },
                new Category { CategoryId = 3, Name = "Beverages",       Description = "Drinks and liquid refreshments" }
            );

            modelBuilder.Entity<Supplier>().HasData(
                new Supplier { SupplierId = 1, CompanyName = "Builders Depot PH", ContactPerson = "Carlo Mendoza",  Phone = "09171110001", Email = "carlo@buildersdepot.ph",  Address = "Quezon City, Metro Manila" },
                new Supplier { SupplierId = 2, CompanyName = "PaperMate Supplies", ContactPerson = "Liza Cruz",     Phone = "09282220002", Email = "liza@papermate.ph",        Address = "Makati City, Metro Manila" },
                new Supplier { SupplierId = 3, CompanyName = "CoolSip Trading",    ContactPerson = "Ramon Bautista", Phone = "09393330003", Email = "ramon@coolsip.ph",        Address = "Cebu City, Cebu" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Claw Hammer 16oz",       Description = "Steel head, rubber grip",       Price = 349.00m, Stock = 30, CategoryId = 1, SupplierId = 1, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { ProductId = 2, Name = "Measuring Tape 5m",      Description = "Retractable steel tape measure", Price = 189.00m, Stock = 15, CategoryId = 1, SupplierId = 1, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { ProductId = 3, Name = "Composition Notebook",   Description = "100 leaves, college ruled",      Price = 49.00m,  Stock = 80, CategoryId = 2, SupplierId = 2, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { ProductId = 4, Name = "Colored Pencil Set 12s", Description = "Assorted colors, wax-based",     Price = 95.00m,  Stock = 40, CategoryId = 2, SupplierId = 2, CreatedAt = new DateTime(2025, 1, 1) },
                new Product { ProductId = 5, Name = "Bottled Water 500ml",    Description = "Purified drinking water",        Price = 15.00m,  Stock = 200, CategoryId = 3, SupplierId = 3, CreatedAt = new DateTime(2025, 1, 1) }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, FirstName = "Maria",   LastName = "Santos",   Email = "maria.santos@email.com",   Phone = "09171234561", Address = "Naga City, Camarines Sur",    CreatedAt = new DateTime(2025, 1, 1) },
                new Customer { CustomerId = 2, FirstName = "Juan",    LastName = "dela Cruz", Email = "juan.delacruz@email.com",  Phone = "09282345672", Address = "Legazpi City, Albay",         CreatedAt = new DateTime(2025, 1, 1) },
                new Customer { CustomerId = 3, FirstName = "Ana",     LastName = "Reyes",    Email = "ana.reyes@email.com",      Phone = "09393456783", Address = "Iriga City, Camarines Sur",   CreatedAt = new DateTime(2025, 1, 1) }
            );
        }
    }
}
