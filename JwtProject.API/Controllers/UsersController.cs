using JwtProject.API.DTOs.UserDtos;
using JwtProject.API.Entities;
using JwtProject.API.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserManager<AppUser> _userManager,
                                 IJwtServices _jwtService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> register( RegisterUserDto model)
        {
            var user = new AppUser
            {
                FirstName = model.FirstName,
                LastName = model.LasttName,
                Email = model.Email,
                UserName = model.UserName
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("User registered successfully");
        }

        [HttpGet]//bunu ben yaptım 
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userManager.Users
                .Select(x => new ResultUserDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                UserName = x.UserName,
                Email = x.Email
            })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.UserNameOrEmail);

            if(user is null)
            {
                user = await _userManager.FindByNameAsync(model.UserNameOrEmail);
                if(user is null)
                {
                    return BadRequest("Böyle bir Kullanıcı bulunmamadı.");
                }
            }

            var result = await _userManager.CheckPasswordAsync(user, model.Password);

            if (!result)
            {
                return BadRequest("Email/Kullancı adı veya Şifre hatalı");
            }

            var token = await _jwtService.GenerateTokenAsync(user);

            return Ok(new { token=token });//içinde Object bir deger donuyor bu yüzden Direk token ı yazmadık.


        }





    }
}
