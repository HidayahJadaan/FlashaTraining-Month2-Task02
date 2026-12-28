using System.ComponentModel.DataAnnotations;

namespace Flasha.ApiDemo.Models
{
    public class Enrollment
    {

        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string StudentName { get; set; } = "";

        public int CourseId { get; set; }
    }
}
