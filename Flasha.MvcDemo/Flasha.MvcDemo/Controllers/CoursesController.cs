using Flasha.MvcDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace Flasha.MvcDemo.Controllers
{
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            var courses = new List<Course>
            {
                new Course  { CourseName = "ASP.NET Course", Instructor = "Emad Atieh", DurationHours = 40 },
                new Course { CourseName = "Artificial Intelligence", Instructor = "Sara Ahmad", DurationHours = 24 },
                new Course{ CourseName="CyberSecurity", Instructor="Waleed Alqadi", DurationHours=60}
            };



            return View(courses);
        }
    }
}
