using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CGPACalculator.Models.Entity;


namespace CGPACalculator.Persistence.Context
{
    public class CGPAContext : DbContext
    {
        public CGPAContext(DbContextOptions<CGPAContext> options) : base(options){}
        public DbSet<Course> Courses{get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Course>()
            .Property(c => c.Grade)
            .HasConversion<string>();
        }
    }
}