using Flasha.ApiDemo.Models;

namespace Flasha.ApiDemo.Interfaces
{
    public interface ICourseService
    {

        public List<Course> GetAllCourses();
        public Course? GetCourseById(int id);
        public Course AddCourse(Course newCourse);


    }
}
