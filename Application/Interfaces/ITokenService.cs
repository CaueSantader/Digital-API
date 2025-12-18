namespace API.Digital.Application.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateToken();
        //string GenerateRefreshToken();
    }
}
