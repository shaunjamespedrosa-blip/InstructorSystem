using System.ComponentModel.DataAnnotations;

namespace InstructorSystem.Models
{
    public class InstructorEditModel
    {
        [Required]
        public string InstructorId { get; set; } = "";

        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; } = "";

        public string ContactNumber { get; set; } = "";
        public string Gender { get; set; } = "";

        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        public string BachelorDegree { get; set; } = "";
        public string Designation { get; set; } = "";
        public string Majorship { get; set; } = "";

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = "";

    }
}
