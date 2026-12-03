using System.ComponentModel.DataAnnotations;

namespace InstructorSystem.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Please enter your instructor ID or email.")]
        public string EmailOrId { get; set; } = "";

        [Required(ErrorMessage = "Please enter your password.")]
        public string Password { get; set; } = "";
    }
}