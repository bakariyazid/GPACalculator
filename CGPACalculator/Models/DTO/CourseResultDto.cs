using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CGPACalculator.Models.DTO
{
    public class CourseResultDto
    {
        public List<CourseDto> Courses { get; set; } = new();
        public decimal CGPA { get; set; }
    }
}