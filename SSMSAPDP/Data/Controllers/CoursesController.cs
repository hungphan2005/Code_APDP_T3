using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class CoursesController : Controller
    {
        private readonly SSMSAPDPContext _context;
        public CoursesController(SSMSAPDPContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
          
            var courses = _context.Course.Include(c => c.Teacher).ThenInclude(t => t.User);
            return View(await courses.ToListAsync());
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
       
            var teachers = _context.Teacher.Include(t => t.User).Select(t => new { t.TeacherId, FullName = t.User.FullName });
            ViewData["TeacherId"] = new SelectList(teachers, "TeacherId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Course course)
        {
            if (ModelState.IsValid) { _context.Add(course); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }

            var teachers = _context.Teacher.Include(t => t.User).Select(t => new { t.TeacherId, FullName = t.User.FullName });
            ViewData["TeacherId"] = new SelectList(teachers, "TeacherId", "FullName", course.TeacherId);
            return View(course);
        }

       
    }
}