using Flasha.ApiDemo.Data;
using Flasha.ApiDemo.Interfaces;
using Flasha.ApiDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace Flasha.ApiDemo.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        //=============================================

        public async Task<List<Course>> GetAllAsync() 
        {
            return await _context.Courses.ToListAsync();
        }
        //============================================
        public async Task<Course?> GetByIdAsync(int id) 
        {
            return await _context.Courses.FirstOrDefaultAsync(course => course.Id == id);
        }

        //=================================================
        public async Task<Course?> GetByIdWithEnrollmentsAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

//===========================
public async Task<Course> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        //===============================
        public async Task<Course> UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }

     //==========================================
        public async Task DeleteAsync(Course course)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }


    }
}
