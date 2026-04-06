namespace AuthService.Services
{
    using AuthService.DTOs;

    public interface IAuthService
    {
        string Register(RegisterDto dto);
        string Login(LoginDto dto);
    }
}
