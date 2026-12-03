using System.ComponentModel.DataAnnotations;

namespace InstructorSystem.Models
{
    public class UserAccount
    {
        [Key]
        [Required(ErrorMessage = "Instructor ID is required.")]
        public string InstructorId { get; set; } = "";

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";
    }
}
