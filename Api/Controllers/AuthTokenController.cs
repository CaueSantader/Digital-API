using API.Digital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Digital.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthTokenController(ITokenService tokenService) : ControllerBase
    {
        [HttpGet("AuthToken")]
        public async Task<IActionResult> GenerateToken()
        {
            try
            {
                var token = await tokenService.GenerateToken();
                return Ok(token);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar Token", error = ex.Message });
            }
        }
    }
}
