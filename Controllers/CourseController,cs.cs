using Microsoft.AspNetCore.Mvc;
using InstructorSystem.Models;

namespace InstructorSystem.Controllers
{
    public class CourseController : Controller
    {
        private static List<Course> _courses = new List<Course>
        {
            new Course
            {
                Id = 1,
                CourseCode = "IT314",
                CourseName = "System Integration and Architecture",
                Units = 3,
                Schedule = "MWF 9:00 AM"
            },
            new Course
            {
                Id = 2,
                CourseCode = "IT315",
                CourseName = "Web Development",
                Units = 3,
                Schedule = "TTH 1:00 PM"
            }
        };

        // GET: Course
        public IActionResult Index()
        {
            return View(_courses);
        }

        // GET: Course/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            if (!ModelState.IsValid)
            {
                return View(course);
            }

            course.Id = _courses.Count == 0
                ? 1
                : _courses.Max(c => c.Id) + 1;

            _courses.Add(course);

            TempData["SuccessMessage"] = "Course added successfully!";
            return RedirectToAction("Index");
        }

        // GET: Course/Edit/1
        public IActionResult Edit(int id)
        {
            Course? course = _courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Course/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Course course)
        {
            if (!ModelState.IsValid)
            {
                return View(course);
            }

            Course? existingCourse =
                _courses.FirstOrDefault(c => c.Id == course.Id);

            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.CourseCode = course.CourseCode;
            existingCourse.CourseName = course.CourseName;
            existingCourse.Units = course.Units;
            existingCourse.Schedule = course.Schedule;

            TempData["SuccessMessage"] = "Course updated successfully!";
            return RedirectToAction("Index");
        }

        // GET: Course/Delete/1
        public IActionResult Delete(int id)
        {
            Course? course = _courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Course/Delete/1
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            Course? course = _courses.FirstOrDefault(c => c.Id == id);

            if (course != null)
            {
                _courses.Remove(course);
            }

            TempData["SuccessMessage"] = "Course deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}