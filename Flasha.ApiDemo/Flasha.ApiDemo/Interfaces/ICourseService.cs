using Flasha.ApiDemo.Models;

namespace Flasha.ApiDemo.Interfaces
{
    public interface ICourseService
    {

        Task<List<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);
        Task<Course?> GetCourseWithEnrollmentsAsync(int id);
        Task<Course> AddCourseAsync(Course newCourse);
        Task<Course?> UpdateCourseAsync(int id, Course updatedCourse);
        Task<bool> DeleteCourseAsync(int id);


    }
}
