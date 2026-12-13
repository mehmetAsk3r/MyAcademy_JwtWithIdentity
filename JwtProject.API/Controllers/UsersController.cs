using JwtProject.API.DTOs.UserDtos;
using JwtProject.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JwtProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserManager<AppUser> _userManager) : ControllerBase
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


        [HttpGet]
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
    }
}
