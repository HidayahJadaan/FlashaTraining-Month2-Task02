using Flasha.MvcDemo.Data;
using Flasha.MvcDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Flasha.MvcDemo.Controllers
{
    public class CoursesController : Controller
    {
        private readonly MvcDbContext _context;
        public CoursesController(MvcDbContext context) 
        {
            _context = context;
        
        }
        public async Task<IActionResult> Index()
        {
            //var courses = new List<Course>
            //{
            //    new Course  { CourseName = "ASP.NET Course", Instructor = "Emad Atieh", DurationHours = 40 },
            //    new Course { CourseName = "Artificial Intelligence", Instructor = "Sara Ahmad", DurationHours = 24 },
            //    new Course{ CourseName="CyberSecurity", Instructor="Waleed Alqadi", DurationHours=60}
            //};

            var courses = await _context.Courses.ToListAsync();
            return View(courses);
        }
        //==========================================






    }
}
