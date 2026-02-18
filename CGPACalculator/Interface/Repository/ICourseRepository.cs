using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CGPACalculator.Models.Entity;

namespace CGPACalculator.Interface.Repository
{
    public interface ICourseRepository
    {
        Task AddAsync(Course course);
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(Guid id);
        Task DeleteAsync(Guid id);
        Task ClearAsync();
    }
}