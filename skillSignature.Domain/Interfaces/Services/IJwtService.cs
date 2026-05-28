
using skillSignature.Domain.Entities;

namespace skillSignature.Domain.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        int? GetUserIdFromToken(string token);
    }

}
