using API.Digital.Application.Dtos;
using API.Digital.Domain.Entities;
using API.Digital.Domain.Interfaces;
using API.Digital.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace API.Digital.Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        public async Task<IEnumerable<Product>> GetAllProductAsync()
        {
            var product = await context.Product.ToListAsync() ?? throw new Exception("Nenhum produto encontrado");
            return product;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            await context.Product.AddAsync(product);
            await context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await context.Product.FindAsync(id);
        }

        public async Task<Product> UpdateProductAsync(int id, Product product)
        {
            var existingProduct = await context.Product.FindAsync(id)
                ?? throw new KeyNotFoundException($"Product com ID {id} não encontrada");

            product.Id = id;
            context.Entry(existingProduct).CurrentValues.SetValues(product);
            await context.SaveChangesAsync();
            return existingProduct;
        }
        public async Task DeleteProductAsync(int id)
        {
            var product = await context.Product.FindAsync(id)
                ?? throw new KeyNotFoundException($"Product com ID {id} não encontrada");

            context.Product.Remove(product);
            await context.SaveChangesAsync();
        }
    }
}
