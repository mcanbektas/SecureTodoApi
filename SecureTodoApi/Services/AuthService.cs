using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using SecureTodoApi.Data;
using System.IdentityModel.Tokens.Jwt; // JWT oluşturucu
using System.Security.Claims; // Token içine bilgi (Claim) gömmek için
using System.Text; // Encoding için
using Microsoft.IdentityModel.Tokens; // Şifreleme algoritmaları için
using Microsoft.Extensions.Configuration; // appsettings'i okumak için
using SecureTodoApi.DTOs;
using SecureTodoApi.Models;

namespace SecureTodoApi.Services
{
    public class AuthService : IAuthService
    {

        private readonly IConfiguration _configuration; 
        private readonly AppDbContext _context;
        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string> RegisterAsync(UserRegisterDto request)
        {
            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return "Bu kullanıcı adı zaten alınmış.";
            }
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Username = request.Username,
                PasswordHash = passwordHash,
                Role = "User"
            };
            _context.Add(user);
            await _context.SaveChangesAsync();
            return "Kayıt başarılı!";
        }
        public async Task<string> LoginAsync(UserLoginDto request)
        {
            
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

            
            if (user == null)
            {
                return "Kullanıcı bulunamadı.";
            }

            
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return "Şifre hatalı!";
            }
            string token = CreateToken(user);
            return token;
        }
        private string CreateToken(User user)
        {
            // 1. Token içinde tutulacak bilgiler (Claims)
            // Buraya koyduğun bilgilere herkes erişebilir, o yüzden ŞİFRE KOYMA!
            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ID'si
            new Claim(ClaimTypes.Name, user.Username), // Kullanıcı Adı
            new Claim(ClaimTypes.Role, user.Role) // Rolü (Admin/User)
         };

            // 2. Gizli Anahtarı Getir ve Şifrele
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration.GetSection("JwtSettings:SecretKey").Value!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            // 3. Token Ayarları (Ne zaman ölecek? Kim imzaladı?)
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1), // 1 Gün geçerli olsun
                signingCredentials: creds
            );

            // 4. Oluştur ve String olarak dön
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return jwt;
        }
    }
}
