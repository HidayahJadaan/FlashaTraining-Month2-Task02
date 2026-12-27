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
        public IActionResult Create()
        {
            return View();
        }
        //===================================
        [HttpPost]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid) 
            {
                return View(course);
            }
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        //===========================================
        public  async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
        //===========================================
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid) 
            {
                return View(course);
            }

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        //=======================================
        // DELETE: GET (Confirmation page)
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }
        //====================================================
        // DELETE: Remove the course after user confirms
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
               await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }


    }
}
//===========================================================