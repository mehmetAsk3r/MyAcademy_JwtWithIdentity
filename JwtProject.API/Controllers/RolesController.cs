using JwtProject.API.DTOs.RoleDtos;
using JwtProject.API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JwtProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController(RoleManager<AppRole> _roleManager,
                                 UserManager<AppUser> _userManager) : ControllerBase
    {
        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole(CreateRoleDto roleDto)
        {
            var result = await _roleManager.CreateAsync(new AppRole
            {
                Name = roleDto.Name
            });

            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Rol Başarılı Oluşturuldu");
        }

        [HttpPost("AssingRole")]
        public async Task<IActionResult> AssingRole(AssingRoleDto roleDto)
        {
            var user = await _userManager.FindByNameAsync(roleDto.UserName);

            if(user is null)
            {
                return BadRequest("Kullanıcı bulunamadı");
            }

            var result = await _userManager.AddToRoleAsync(user, roleDto.RoleName);

            if(!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("Kullanıcıya rol atandı");
        }



    }
}
