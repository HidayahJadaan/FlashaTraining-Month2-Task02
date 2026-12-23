using Flasha.MvcDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace Flasha.MvcDemo.Data
{
    public class MvcDbContext :DbContext

    {

        public MvcDbContext(DbContextOptions<MvcDbContext> options):base(options) 
        { 
        
        }

        public DbSet<Course> Courses { get; set; }


    }
}
