using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Multi_Vendors_E_Commerce_API.Migrations
{
    /// <inheritdoc />
    public partial class seedingdataintocategoriesandproducttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Devices, gadgets, and accessories", "Electronics" },
                    { 2, "Various kinds of books and literature", "Books" },
                    { 3, "Men's and Women's clothing", "Clothing" },
                    { 4, "Men's and Women's accessories ", "Accessories" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, "Ergonomic wireless mouse with USB receiver", null, "Wireless Mouse", 19.989999999999998, 0 },
                    { 2, 1, "RGB backlit mechanical keyboard", null, "Mechanical Keyboard", 59.990000000000002, 0 },
                    { 3, 1, "Latest Android smartphone with AMOLED display", null, "Smartphone", 699.99000000000001, 0 },
                    { 4, 2, "Bestselling mystery fiction novel", null, "Fiction Novel", 14.99, 0 },
                    { 5, 2, "Comprehensive high school science textbook", null, "Science Textbook", 39.990000000000002, 0 },
                    { 6, 3, "Waterproof winter jacket for men", null, "Men's Jacket", 89.989999999999995, 0 },
                    { 7, 3, "Cotton casual t-shirt for women", null, "Women's T-Shirt", 19.989999999999998, 0 },
                    { 8, 4, "Genuine leather bifold wallet", null, "Leather Wallet", 29.989999999999998, 0 },
                    { 9, 4, "Analog wrist watch with stainless steel strap", null, "Wrist Watch", 149.99000000000001, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
