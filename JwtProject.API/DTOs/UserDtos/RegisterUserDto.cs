namespace JwtProject.API.DTOs.UserDtos
{
    public class RegisterUserDto
    {
        public string FirstName { get; set; }
        public string LasttName { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
