using API.Digital.Application.Dtos;
using API.Digital.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace API.Digital.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductAsync();
        Task<ProductDto> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto product);
        Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto updateCourtDto);
        Task DeleteProductAsync(int id);
    }
}
