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
        public ActionResult<List<Course>> GetAll() 
        {
            var courses = _courseService.GetAllCourses();
            return Ok(courses);
        }
        //=============================================
        [HttpGet("{id}")]
        public ActionResult<Course> GetById(int id) 
        {
            //var course = courses.FirstOrDefault(course=> course.Id == id);
            var course =_courseService.GetCourseById(id);

            if (course == null) 
            {
                return NotFound(new { message = "Course with this id is not found"});
            }

            return Ok(course);
        }
        //==================================================
        [HttpPost]
        public ActionResult<Course> Create([FromBody] Course newCourse) 
        {

            if (newCourse == null) 
            {
                return BadRequest();
            }
            //newCourse.Id = courses.Count + 1;
            //courses.Add(newCourse);

            var addedCourse = _courseService.AddCourse(newCourse);
            return Ok(addedCourse);
        }


    }
}
//=================

