using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class SchedulesController : Controller
    {
        private readonly SSMSAPDPContext _context;
        public SchedulesController(SSMSAPDPContext context) { _context = context; }

      
        public async Task<IActionResult> Index()
        {
    
            if (User.IsInRole("Student"))
            {
                return RedirectToAction(nameof(MySchedule));
            }
      

            var schedules = _context.Schedule.Include(s => s.Course);
            return View(await schedules.ToListAsync());
        }

  
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MySchedule()
        {
            var userName = User.Identity.Name;
            var student = await _context.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username == userName);
            if (student == null) return NotFound("No student information found.");
            var enrolledCourseIds = await _context.Enrollment
                .Where(e => e.StudentId == student.StudentId)
                .Select(e => e.CourseId)
                .ToListAsync();
            var mySchedules = await _context.Schedule
                .Include(s => s.Course)
                .Where(s => enrolledCourseIds.Contains(s.CourseId))
                .OrderBy(s => s.DayOfWeek)
                .ToListAsync();

            return View(mySchedules); 
        }

        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create()
        {
            ViewData["CourseId"] = new SelectList(_context.Course, "CourseId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                _context.Add(schedule);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CourseId"] = new SelectList(_context.Course, "CourseId", "Name", schedule.CourseId);
            return View(schedule);
        }
    }
}