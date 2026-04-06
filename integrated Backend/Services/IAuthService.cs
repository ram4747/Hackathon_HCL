using Backend_HCL.DTOs;

namespace Backend_HCL.Services
{
    public interface IAuthService
    {
        string Register(RegisterDto dto);
        string Login(LoginDto dto);
    }
}
