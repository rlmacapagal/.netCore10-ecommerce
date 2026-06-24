namespace Core.Interfaces;
using Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


public interface IProductRepository
{
        Task<IReadOnlyList<Product>> GetProductsAsync(string? brand = null, string? type = null, string? sort = null); //IReadOnlyList is used to return a read-only collection of products, ensuring that the caller cannot modify the list directly.
        Task<Product?> GetProductByIdAsync(int id); // Returns a product by its ID, or null if not found thru the use of nullable reference types (Product?).
        
        Task<IReadOnlyList<string>>GetBrandsAsync(); // Retrieves a read-only list of unique product brands from the repository.
        Task<IReadOnlyList<string>> GetTypesAsync(); // Retrieves a read-only list of unique product types from the repository.
        void AddProduct(Product product); // Adds a new product to the repository.
        void UpdateProduct(Product product); // Updates an existing product in the repository.
        void DeleteProduct(Product product); // Deletes a product from the repository.
        bool ProductExists(int id); // Checks if a product with the specified ID exists in the repository.
        Task<bool> SaveChangesAsync(); // Saves changes made to the repository asynchronously, returning true if successful.

}
