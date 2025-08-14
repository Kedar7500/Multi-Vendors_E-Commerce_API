namespace Multi_Vendors_E_Commerce_API.Model.Domain
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        // Navigation property for products
        // one category can have multiple products 
        public ICollection<Product> Products { get; set; }

    }
}
