using System.ComponentModel.DataAnnotations;

namespace Flasha.ApiDemo.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; }
        [Range(1,500)]
        public int DurationHours { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
