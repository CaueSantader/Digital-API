using API.Digital.Application.Dtos;
using API.Digital.Application.Interfaces;
using API.Digital.Domain.Entities;
using API.Digital.Domain.Interfaces;
using AutoMapper;
using static System.Net.Mime.MediaTypeNames;

namespace API.Digital.Application.Services
{
    public class ProductService(IProductRepository repository, IMapper mapper) : IProductService
    {
        public async Task<IEnumerable<Product>> GetAllProductAsync() => await repository.GetAllProductAsync();

        public async Task<ProductDto> GetProductByIdAsync(int id)
        {
            var product = await repository.GetProductByIdAsync(id)
                ?? throw new KeyNotFoundException($"Produto com ID {id} não encontrado");

            return mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
        {
            // Validações de negócio
            if (createProductDto.Price <= 0)
            {
                throw new InvalidOperationException("Preço deve ser maior que zero");
            }
            if (createProductDto.StockQuantity <= 0)
            {
                throw new InvalidOperationException("Quantidade deve ser maior que zero");
            }

            var product = mapper.Map<Product>(createProductDto);

            var createdProduct = await repository.CreateProductAsync(product);
            return mapper.Map<ProductDto>(createdProduct);
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
        {
            var existingProduct = await repository.GetProductByIdAsync(id)
                ?? throw new KeyNotFoundException($"Producto com ID {id} não encontrado");

            // Validações de negócio
            if (updateProductDto.Price <= 0)
            {
                throw new InvalidOperationException("Preço deve ser maior que zero");
            }

            if (updateProductDto.StockQuantity <= 0)
            {
                throw new InvalidOperationException("Quantidade deve ser maior que zero");
            }

            // Aplicar apenas os campos que foram enviados
            if (!string.IsNullOrWhiteSpace(updateProductDto.Name))
                existingProduct.Name = updateProductDto.Name;

            if (!string.IsNullOrWhiteSpace(updateProductDto.Description))
                existingProduct.Description = updateProductDto.Description;

            if (updateProductDto.Price.HasValue)
                existingProduct.Price = updateProductDto.Price.Value;

            if (updateProductDto.StockQuantity.HasValue)
                existingProduct.StockQuantity = updateProductDto.StockQuantity.Value;


            var updatedCourt = await repository.UpdateProductAsync(id, existingProduct);

            return mapper.Map<ProductDto>(updatedCourt);
        }

        public async Task DeleteProductAsync(int id)
        {
            var court = await repository.GetProductByIdAsync(id)
                ?? throw new KeyNotFoundException($"Produto com ID {id} não encontrada");

            await repository.DeleteProductAsync(id);
        }
    }
}
