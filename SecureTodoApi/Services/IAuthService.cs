using SecureTodoApi.DTOs; 

namespace SecureTodoApi.Services
{
    
    public interface IAuthService
    {       

        Task<string> RegisterAsync(UserRegisterDto request);

        Task<string> LoginAsync(UserLoginDto request);
    }
}