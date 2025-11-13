using API_JWT.Models;

namespace API_JWT.Services.IServices
{
    public interface ITokenService
    {
        string CreateJWT(AppUser user);
    }
}
