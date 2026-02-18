using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
 using Microsoft.EntityFrameworkCore;
 using CGPACalculator.Interface.Repository;
 using CGPACalculator.Persistence.Context;
using CGPACalculator.Models.Entity;

namespace CGPACalculator.Implementation.Repository
{
    public class CourseRepository : ICourseRepository
    {
            private readonly CGPAContext _cgpaContext;

            public CourseRepository(CGPAContext cgpaContext)
            {
                _cgpaContext = cgpaContext;
            }

            public async Task AddAsync(Course course)
            {
                await _cgpaContext.Courses.AddAsync(course);
                await _cgpaContext.SaveChangesAsync();
            }

            public async Task<List<Course>> GetAllAsync()
            {
                return await _cgpaContext.Courses.ToListAsync();
            }

            public async Task<Course?> GetByIdAsync(Guid id)
            {
                return await _cgpaContext.Courses.FirstOrDefaultAsync(c => c.Id == id);
            }

            public async Task DeleteAsync(Guid id)
            {
                var course = await _cgpaContext.Courses.FindAsync(id);
                if (course != null)
                {
                    _cgpaContext.Courses.Remove(course);
                    await _cgpaContext.SaveChangesAsync();
                }
            }

            public async Task ClearAsync()
            {
                _cgpaContext.Courses.RemoveRange(_cgpaContext.Courses);
                await _cgpaContext.SaveChangesAsync();
            }


    }
}