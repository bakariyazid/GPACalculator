using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CGPACalculator.Models.DTO;
using CGPACalculator.Models.Entity;

namespace CGPACalculator.Interface.Service
{
    public interface ICourseService
    {
            Task AddCourseAsync(CourseDto dto);
            Task<List<Course>> GetAllCoursesAsync();
            Task RemoveCourseAsync(Guid id);
            Task ClearCoursesAsync();
            // decimal CalculateCGPA(List<Course> courses);
            Task<CourseResultDto> GetCourseWithCgpaAsync();
    }
}