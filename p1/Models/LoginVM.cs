using System.ComponentModel.DataAnnotations;

namespace project1MVC.Models
{
    public class LoginVM
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
