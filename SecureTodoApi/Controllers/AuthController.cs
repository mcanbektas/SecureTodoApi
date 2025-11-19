using Microsoft.AspNetCore.Mvc;
using SecureTodoApi.DTOs;
using SecureTodoApi.Services;

namespace SecureTodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        
        public async Task<IActionResult> Register(UserRegisterDto request)
        {
            var sonuc = await _authService.RegisterAsync(request);

            if (sonuc == "Kayıt başarılı!")
            {
                
                return Ok(new { message = sonuc });
            }            
            return BadRequest(new { message = sonuc });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto request)
        {
            var result = await _authService.LoginAsync(request);
            if(result == "Kullanıcı bulunamadı" || result == "Şifre hatalı!")
            {
                return BadRequest(new {message =result});
            }
            return Ok(new { token = result });
        }

    }
}