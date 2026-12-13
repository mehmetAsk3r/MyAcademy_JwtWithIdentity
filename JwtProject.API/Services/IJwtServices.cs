using JwtProject.API.Entities;

namespace JwtProject.API.Services
{
    public interface IJwtServices
    {//Burada Token oluşturuyoruz.
       Task<string> GenerateToken(AppUser user);
    }
}
