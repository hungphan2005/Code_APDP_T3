using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly SSMSAPDPContext _context;

        public EnrollmentsController(SSMSAPDPContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var enrollments = _context.Enrollment
                .Include(e => e.Course)
                .Include(e => e.Student).ThenInclude(s => s.User);

   
            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                return View(await enrollments.Where(e => e.Student.User.Username == username).ToListAsync());
            }

            return View(await enrollments.ToListAsync());
        }


        public IActionResult Create()
        {
            ViewData["CourseList"] = new SelectList(_context.Course, "CourseId", "Name");

      
            if (User.IsInRole("Admin"))
            {
                var students = _context.Student.Include(s => s.User)
                    .Select(s => new { s.StudentId, FullName = s.User.FullName + " (ID: " + s.StudentId + ")" });
                ViewData["StudentList"] = new SelectList(students, "StudentId", "FullName");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enrollment enrollment)
        {
      

       
            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                var student = await _context.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username == username);

                if (student != null)
                {
                    enrollment.StudentId = student.StudentId;
                }
                else
                {
                 
                    ModelState.AddModelError("", "Your student profile was not found..");
                
                    ViewData["CourseList"] = new SelectList(_context.Course, "CourseId", "Name", enrollment.CourseId);
                    return View(enrollment);
                }
            }
          
            else if (!User.IsInRole("Admin"))
            {
                
                return Forbid();
            }

            
            enrollment.EnrollDate = DateTime.Now;

         
            ModelState.Remove("Student");
            ModelState.Remove("Course");

            // Kiểm tra trùng lặp
            bool exists = await _context.Enrollment.AnyAsync(e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId);
            if (exists)
            {
                ModelState.AddModelError("", "You have already registered for this course!");
            }

            if (ModelState.IsValid)
            {
                _context.Add(enrollment);
                await _context.SaveChangesAsync();

                if (User.IsInRole("Student"))
                {
                    return RedirectToAction("MySchedule", "Schedules");
                }
                return RedirectToAction(nameof(Index));
            }

          
            ViewData["CourseList"] = new SelectList(_context.Course, "CourseId", "Name", enrollment.CourseId);

            if (User.IsInRole("Admin"))
            {
                var students = _context.Student.Include(s => s.User)
                    .Select(s => new { s.StudentId, FullName = s.User.FullName });
                ViewData["StudentList"] = new SelectList(students, "StudentId", "FullName", enrollment.StudentId);
            }

            return View(enrollment);
        }
    }
}