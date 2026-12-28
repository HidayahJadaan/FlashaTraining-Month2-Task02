using Flasha.ApiDemo.Interfaces;
using Flasha.ApiDemo.Models;
using Flasha.ApiDemo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Flasha.ApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        //public static readonly List<Course> courses = new List<Course>
        //    {
        //        new Course  {Id=1, CourseName = "ASP.NET Course", DurationHours = 40 },
        //        new Course { Id=2, CourseName = "Artificial Intelligence", DurationHours = 24 },
        //        new Course{ Id=3, CourseName="CyberSecurity", DurationHours=60}
        //    };
        private readonly ICourseService _courseService;
        public CoursesController(ICourseService courseService) 
        {
            _courseService = courseService;
        }

        //=======================================
        [HttpGet]
        public async Task <IActionResult> GetAll() 
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }
        //=============================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) 
        {
            //var course = courses.FirstOrDefault(course=> course.Id == id);
            var course =await _courseService.GetCourseByIdAsync(id);

            if (course == null) 
            {
                return NotFound(new { message = "Course with this id is not found"});
            }

            return Ok(course);
        }
        //==================================================
        // GET: /api/courses/1/enrollments 
        [HttpGet("{id}/enrollments")]
        public async Task<IActionResult> GetWithEnrollments(int id)
        {
            var course = await _courseService.GetCourseWithEnrollmentsAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course); 
        }



        //=========================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Course newCourse) 
        {

            if (newCourse == null) 
            {
                return BadRequest();
            }
            //newCourse.Id = courses.Count + 1;
            //courses.Add(newCourse);

            var addedCourse = await _courseService.AddCourseAsync(newCourse);
            return Ok(addedCourse);
        }
        //==============================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Course updatedCourse) 
        {
            var updated =await _courseService.UpdateCourseAsync(id, updatedCourse);

            if (updated == null) 
            {
                return NotFound();
            }
            return Ok(updated);
        
        }

        //=============================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) 
        {
            var deleted = await _courseService.DeleteCourseAsync(id);
            if (!deleted) 
            {
                return NotFound(new { message = $"Course with ID {id} not found." });
            }
            return NoContent();//204 no content
        }


    }
}
//=================

