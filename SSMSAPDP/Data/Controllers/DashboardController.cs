using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly SSMSAPDPContext _context;

        public DashboardController(SSMSAPDPContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Admin() => View();

        [Authorize(Roles = "Teacher")]
        public IActionResult Teacher() => View();

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Student()
        {
            
            var username = User.Identity.Name;
            var student = await _context.Student
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.Username == username);

            if (student != null)
            {
                
                var grades = await _context.Grade
                    .Where(g => g.StudentId == student.StudentId)
                    .ToListAsync();

                var enrollmentCount = await _context.Enrollment
                    .CountAsync(e => e.StudentId == student.StudentId);

                
                ViewBag.CourseCount = enrollmentCount; 

                
                if (grades.Any())
                {
                    double avgScore = (double)grades.Average(g => g.Score);
                    ViewBag.GPA = Math.Round(avgScore, 2); 
                    ViewBag.FailedCourses = grades.Count(g => g.Score < 5); 
                }
                else
                {
                    ViewBag.GPA = 0;
                    ViewBag.FailedCourses = 0;
                }
            }

            return View();
        }
    }
}