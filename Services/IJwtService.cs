using CVMasterDetails.Models;

namespace CVMasterDetails.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
