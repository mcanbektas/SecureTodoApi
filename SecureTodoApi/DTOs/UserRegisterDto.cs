using System.ComponentModel.DataAnnotations;

namespace SecureTodoApi.DTOs
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "Kullanıcı adı zorunludur!")]
        public string Username { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı!")] 
        public string Password { get; set; }
    }
}