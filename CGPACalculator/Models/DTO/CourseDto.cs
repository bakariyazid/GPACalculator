using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CGPACalculator.Models.Enums;


namespace CGPACalculator.Models.DTO
{
    public class CourseDto
    {
        public Guid Id {get; set;}
            [Required]
        [StringLength(100)]
        public string CourseName {get; set;}
        
           [Required]
        [StringLength(10)]
        public string CourseCode {get; set;}
            
            [Required]
            [Range(1, 6)]
        public int CreditUnit {get; set;}

        [Required]
        public Grade Grade {get; set;}
    }
}