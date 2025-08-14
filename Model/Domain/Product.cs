using System.ComponentModel.DataAnnotations.Schema;

namespace Multi_Vendors_E_Commerce_API.Model.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public int Stock {  get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }

        // Navigation property for product category
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
    }
}
