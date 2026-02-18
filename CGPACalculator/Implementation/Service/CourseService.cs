using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CGPACalculator.Interface.Repository;
using CGPACalculator.Interface.Service;
using CGPACalculator.Models;
using CGPACalculator.Models.DTO;
using CGPACalculator.Models.Entity;

namespace CGPACalculator.Implementation.Service
{

        public class CourseService : ICourseService
        {
            private readonly ICourseRepository _courseRepository;

            public CourseService(ICourseRepository courseRepository)
            {
                _courseRepository = courseRepository;
            }

            public async Task AddCourseAsync(CourseDto dto)
            {
                // Map DTO to entity
                var course = new Course  
                {
                    Id = Guid.NewGuid(),      // generate new ID
                    CourseName = dto.CourseName,
                    CourseCode = dto.CourseCode,
                    CreditUnit = dto.CreditUnit,
                    Grade = dto.Grade
                };
                 if (course == null)
                    throw new ArgumentNullException(nameof(course));

                if (course.CreditUnit <= 0)
                    throw new ArgumentException("Credit unit must be greater than zero.");

                // Ensure Id exists
                if (course.Id == Guid.Empty)
                    course.Id = Guid.NewGuid();

                await _courseRepository.AddAsync(course);
               
            }

            public async Task<List<Course>> GetAllCoursesAsync()
            {
                return await _courseRepository.GetAllAsync();
            }

            public async Task RemoveCourseAsync(Guid id)
            {
                await _courseRepository.DeleteAsync(id);
            }

            public async Task ClearCoursesAsync()
            {
                await _courseRepository.ClearAsync();
            }

        public async Task<CourseResultDto> GetCourseWithCgpaAsync()
        {
                int totalCreditUnits = 0;
                double totalWeightedPoints = 0;

           var courses = await _courseRepository.GetAllAsync();
            if (courses == null || !courses.Any())
            {
                return new CourseResultDto
                {
                    Courses = new List<CourseDto>(),
                    CGPA = 0
                };
            }
           foreach (var course in courses)
           {

                if (course.CreditUnit <= 0)
                     throw new ArgumentException($"Course {course.CourseName} has invalid credit unit.");
                     var gradePoint = course.Grade.GetGradePoint();
                     totalWeightedPoints += gradePoint * course.CreditUnit;
                     totalCreditUnits += course.CreditUnit;
           }
           double cpga = totalCreditUnits == 0 ? 0 : totalWeightedPoints / totalCreditUnits;
           return new CourseResultDto
           {
                Courses = courses.Select(c => new CourseDto
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    CourseCode = c.CourseCode,
                    CreditUnit = c.CreditUnit,
                    Grade = c.Grade,
                }).ToList(),
                CGPA = Math.Round((decimal)cpga, 2)
           };
        }
    }

}