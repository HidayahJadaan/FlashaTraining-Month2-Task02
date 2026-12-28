using Flasha.ApiDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace Flasha.ApiDemo.Data
{
    public class AppDbContext : DbContext
    {


       public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {
        }
        //========================
        public DbSet<Course> Courses { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

    }
}
