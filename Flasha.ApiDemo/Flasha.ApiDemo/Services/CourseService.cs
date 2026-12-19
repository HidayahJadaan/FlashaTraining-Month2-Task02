using Flasha.ApiDemo.Interfaces;
using Flasha.ApiDemo.Models;

namespace Flasha.ApiDemo.Services
{
    public class CourseService : ICourseService
    {
        public  readonly List<Course> courses = new List<Course>
            {
                new Course  {Id=1, CourseName = "ASP.NET Course", DurationHours = 40 },
                new Course { Id=2, CourseName = "Artificial Intelligence", DurationHours = 24 },
                new Course{ Id=3, CourseName="CyberSecurity", DurationHours=60}
            };

        public List<Course> GetAllCourses() 
        {
            return (courses);
        }
        //===================
        public Course? GetCourseById(int id) 
        {
            return courses.FirstOrDefault(course => course.Id == id);
        }
        //================
        public Course AddCourse(Course newCourse) 
        {

            newCourse.Id = courses.Count + 1;
            courses.Add(newCourse);

            return (newCourse);

        }





    }
}
