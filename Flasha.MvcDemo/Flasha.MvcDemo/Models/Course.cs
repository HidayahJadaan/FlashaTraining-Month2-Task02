using System.ComponentModel.DataAnnotations;

namespace Flasha.MvcDemo.Models
{
    public class Course
    {


        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; }
        public string Instructor { get; set; }
        [Range(10,500)]
        public int DurationHours { get; set; }
    }
}
