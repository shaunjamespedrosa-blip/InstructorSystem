using System.ComponentModel.DataAnnotations;

namespace InstructorSystem.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course code is required.")]
        public string CourseCode { get; set; } = "";

        [Required(ErrorMessage = "Course name is required.")]
        public string CourseName { get; set; } = "";

        [Range(1, 6, ErrorMessage = "Units must be between 1 and 6.")]
        public int Units { get; set; }

        [Required(ErrorMessage = "Schedule is required.")]
        public string Schedule { get; set; } = "";
    }
}