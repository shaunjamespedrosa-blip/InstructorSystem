using System.ComponentModel.DataAnnotations;

namespace InstructorSystem.Models
{
    public class InstructorProfileInput
    {
        [Required(ErrorMessage = "Instructor ID is required.")]
        public string InstructorId { get; set; } = "";

        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = "";

        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        public string Address { get; set; } = "";

        public string Designation { get; set; } = "";

        public string Gender { get; set; } = "";

        public string ContactNumber { get; set; } = "";

        public string Majorship { get; set; } = "";

        public string BachelorDegree { get; set; } = "";

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = "";
    }
}
