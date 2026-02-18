using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using CGPACalculator.Models.DTO;
using CGPACalculator.Interface.Service;
using CGPACalculator.Models.Entity;

namespace CGPACalulator.Controllers
{
   

    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: /Course
        public async Task<IActionResult> Index()
        {
            // var courses = await _courseService.GetAllCoursesAsync();
            // var cgpa = _courseService.CalculateCGPA(courses);
            // ViewBag.CGPA = cgpa;
            // return View(courses);
            CourseResultDto result = await _courseService.GetCourseWithCgpaAsync();
            return View (result);
        }

        // GET: /Course/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Course/Add
       [HttpPost]
        public async Task<IActionResult> Add(CourseDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields correctly.";
                return View(dto); // keeps form data
            }

            // Call service
            await _courseService.AddCourseAsync(dto);

            TempData["SuccessMessage"] = "Course added successfully!";
            return RedirectToAction("Index");
        }

            // GET: /Course/Delete/{id}
            public async Task<IActionResult> Delete(Guid id)
            {
                if (id == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Invalid course ID.";
                    return RedirectToAction("Index");
                }

                var courses = await _courseService.GetAllCoursesAsync();
                var course = courses.FirstOrDefault(c => c.Id == id);

                if (course == null)
                {
                    TempData["ErrorMessage"] = "Course not found.";
                    return RedirectToAction("Index");
                }

                return View(course); // show a confirmation view
            }

            // POST: /Course/DeleteConfirmed/{id}
            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(Guid id)
            {
                if (id == Guid.Empty)
                {
                    TempData["ErrorMessage"] = "Invalid course ID.";
                    return RedirectToAction("Index");
                }

                await _courseService.RemoveCourseAsync(id);
                TempData["SuccessMessage"] = "Course deleted successfully!";
                return RedirectToAction("Index");
            }

                // GET: /Course/Clear
                public async Task<IActionResult> Clear()
                {
                    await _courseService.ClearCoursesAsync();
                    TempData["SuccessMessage"] = "All courses cleared!";
                    return RedirectToAction("Index");
                }

    }

}