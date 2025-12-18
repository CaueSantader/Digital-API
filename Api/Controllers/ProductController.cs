using API.Digital.Application.Dtos;
using API.Digital.Application.Interfaces;
using API.Digital.Domain.Entities;
using API.Digital.Domain.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace API.Digital.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductController(IProductRepository producRepository, IProductService productService, IMapper mapper) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAllProductAsync()
        {
            try
            {
                var product = await producRepository.GetAllProductAsync();
                return Ok(mapper.Map<IEnumerable<ProductDto>>(product));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar produtos", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await productService.GetProductByIdAsync(id);
                return Ok(product);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar produto", error = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto product)
        {
            try
            {
                var result = await productService.CreateProductAsync(product);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto updateProductDto)
        {
            try
            {
                var product = await productService.UpdateProductAsync(id, updateProductDto);
                return Ok(product);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao atualizar Produto", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]    
        public async Task<IActionResult> DeleteCourt(int id)
        {
            try
            {
                await productService.DeleteProductAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao deletar produto", error = ex.Message });
            }
        }


    }
}
