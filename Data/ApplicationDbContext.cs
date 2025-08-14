using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Multi_Vendors_E_Commerce_API.Model.Domain;

namespace Multi_Vendors_E_Commerce_API.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var categories = new List<Category>()
            {
                new Category { Id = 1, Name = "Electronics", Description = "Devices, gadgets, and accessories" },
                new Category { Id = 2, Name = "Books", Description = "Various kinds of books and literature" },
                new Category { Id = 3, Name = "Clothing", Description = "Men's and Women's clothing" },
                new Category { Id = 4, Name = "Accessories", Description = "Men's and Women's accessories " }
            };

            builder.Entity<Category>().HasData(categories);

            var products = new List<Product>()
            {
                new Product
                {
                    Id = 1,
                    Name = "Wireless Mouse",
                    Description = "Ergonomic wireless mouse with USB receiver",
                    Price = 19.99,
                    CategoryId = 1 // Electronics
                },
                new Product
                {
                    Id = 2,
                    Name = "Mechanical Keyboard",
                    Description = "RGB backlit mechanical keyboard",
                    Price = 59.99,
                    CategoryId = 1 // Electronics
                },
                new Product
                {
                    Id = 3,
                    Name = "Smartphone",
                    Description = "Latest Android smartphone with AMOLED display",
                    Price = 699.99,
                    CategoryId = 1 // Electronics
                },
                new Product
                {
                    Id = 4,
                    Name = "Fiction Novel",
                    Description = "Bestselling mystery fiction novel",
                    Price = 14.99,
                    CategoryId = 2 // Books
                },
                new Product
                {
                    Id = 5,
                    Name = "Science Textbook",
                    Description = "Comprehensive high school science textbook",
                    Price = 39.99,
                    CategoryId = 2 // Books
                },
                new Product
                {
                    Id = 6,
                    Name = "Men's Jacket",
                    Description = "Waterproof winter jacket for men",
                    Price = 89.99,
                    CategoryId = 3 // Clothing
                },
                new Product
                {
                    Id = 7,
                    Name = "Women's T-Shirt",
                    Description = "Cotton casual t-shirt for women",
                    Price = 19.99,
                    CategoryId = 3 // Clothing
                },
                new Product
                {
                    Id = 8,
                    Name = "Leather Wallet",
                    Description = "Genuine leather bifold wallet",
                    Price = 29.99,
                    CategoryId = 4 // Accessories
                },
                new Product
                {
                    Id = 9,
                    Name = "Wrist Watch",
                    Description = "Analog wrist watch with stainless steel strap",
                    Price = 149.99,
                    CategoryId = 4 // Accessories
                }
            };

            builder.Entity<Product>().HasData(products);
        }
    }
}
