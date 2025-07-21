using Application.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTO.Request.Identity
{
    public class LoginUserRequestDTO
    {
        [EmailAddress]
        [RegularExpression(RegexPatterns.Email, ErrorMessage = "Username can only contain alphanumeric characters.")]
        public string Email { get; set; }
  
        [Required]
        [RegularExpression(@"^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$", ErrorMessage = "Password must meet requirements")]
        [MinLength(8), MaxLength(100)]
        public string Password { get; set; }
    }
    
}
