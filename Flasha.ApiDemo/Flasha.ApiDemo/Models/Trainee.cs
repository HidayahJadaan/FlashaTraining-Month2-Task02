using System.ComponentModel.DataAnnotations;

namespace Flasha.ApiDemo.Models
{
    public class Trainee
    {
        [Key]
        public int id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

    }
}
