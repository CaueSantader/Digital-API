using API.Digital.Application.Dtos;
using API.Digital.Domain.Entities;

namespace API.Digital.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductAsync();
        Task<Product> CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> UpdateProductAsync(int id, Product product);
        Task DeleteProductAsync(int id);
    }
}
