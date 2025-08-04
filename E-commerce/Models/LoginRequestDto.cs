using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{ 
    public class LoginRequestDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
