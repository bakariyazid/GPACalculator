using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CGPACalculator.Models.Enums;

namespace CGPACalculator.Models.Entity
{
    public class Course
    {
        public Guid Id {get; set;}
        public string CourseName {get; set;}
        public string CourseCode {get; set;}
        public int CreditUnit {get; set;}
        public Grade Grade {get; set;}
       
    }
}