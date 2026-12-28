using Flasha.ApiDemo.Data;
using Flasha.ApiDemo.Interfaces;
using Flasha.ApiDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace Flasha.ApiDemo.Services
{
    public class CourseService : ICourseService
    {
        //public  readonly List<Course> courses = new List<Course>
        //    {
        //        new Course  {Id=1, CourseName = "ASP.NET Course", DurationHours = 40 },
        //        new Course { Id=2, CourseName = "Artificial Intelligence", DurationHours = 24 },
        //        new Course{ Id=3, CourseName="CyberSecurity", DurationHours=60}
        //    };
        //private readonly AppDbContext _context;
        private readonly ICourseRepository _repository;

        //public CourseService(AppDbContext context) 
        //{
        //    _context = context;
        //}
        public CourseService(ICourseRepository repository)
        {
            _repository = repository;
        }
        //==========================================

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            //return await _context.Courses.ToListAsync();
            return await _repository.GetAllAsync();
        }
        //======================================

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            //return await _context.Courses.FindAsync(id);
            return await _repository.GetByIdAsync(id);

        }
        //==========================================

        public async Task<Course?> GetCourseWithEnrollmentsAsync(int id)
        {
            return await _repository.GetByIdWithEnrollmentsAsync(id);
        }
        //====================================================
        public async Task<Course> AddCourseAsync(Course newCourse)
        {
            //_context.Courses.Add(newCourse);
            //await _context.SaveChangesAsync();
            //return newCourse;

            return await _repository.AddAsync(newCourse);
        }
        //===========================================
        public async Task<Course?> UpdateCourseAsync(int id, Course updatedCourse)
        {
            //var existingCourse = await _context.Courses.FindAsync(id);
            var existingCourse = await _repository.GetByIdAsync(id);
           
            if (existingCourse == null)
                return null;

            existingCourse.CourseName = updatedCourse.CourseName;
            existingCourse.DurationHours = updatedCourse.DurationHours;

            //await _context.SaveChangesAsync();
            await _repository.UpdateAsync(existingCourse);
            return existingCourse;
        }
        //================================================
        public async Task<bool> DeleteCourseAsync(int id)
        {
            //var existingCourse = await _context.Courses.FindAsync(id);

            var existingCourse = await _repository.GetByIdAsync(id);

            if (existingCourse == null)
                return false;

            //_context.Courses.Remove(existingCourse);
            //await _context.SaveChangesAsync();
            await _repository.DeleteAsync(existingCourse);
            return true;
        }
//===================================================


    }
}
