using JwtProject.API.Entities;

namespace JwtProject.API.Services
{
    public interface IJwtServices
    {//Burada Token oluşturuyoruz.
       Task<string> GenerateTokenAsync(AppUser user);

    }
}
