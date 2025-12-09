using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class GradesController : Controller
    {
        private readonly SSMSAPDPContext _context;

        public GradesController(SSMSAPDPContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var gradesQuery = _context.Grade
                .Include(g => g.Course)
                .Include(g => g.Student).ThenInclude(s => s.User)
                .AsQueryable();

            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                gradesQuery = gradesQuery.Where(g => g.Student.User.Username == username);
            }

            return View(await gradesQuery.ToListAsync());
        }

        // GET: Grades/MyGrades - Xem điểm của Student
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyGrades()
        {
            var username = User.Identity.Name;
            var student = await _context.Student
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.User.Username == username);

            if (student == null)
            {
                return NotFound("Không tìm thấy thông tin sinh viên.");
            }

            var myGrades = await _context.Grade
                .Include(g => g.Course)
                .Include(g => g.Student).ThenInclude(s => s.User)
                .Where(g => g.StudentId == student.StudentId)
                .OrderByDescending(g => g.GradeId)
                .ToListAsync();

            return View(myGrades);
        }


        [Authorize(Roles = "Admin,Teacher")]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Create(Grade grade)
        {
            ModelState.Remove("Student");
            ModelState.Remove("Course");

            if (ModelState.IsValid)
            {
                bool exists = await _context.Grade.AnyAsync(g => g.StudentId == grade.StudentId && g.CourseId == grade.CourseId);
                if (exists)
                {
                    ModelState.AddModelError("", "This student already has a score for this subject!");
                }
                else
                {
                    _context.Add(grade);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            LoadDropdowns(grade.StudentId, grade.CourseId);
            return View(grade);
        }


        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _context.Grade.FindAsync(id);
            if (grade == null) return NotFound();

            LoadDropdowns(grade.StudentId, grade.CourseId);
            return View(grade);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Edit(int id, Grade grade)
        {
            if (id != grade.GradeId) return NotFound();

          
            ModelState.Remove("Student");
            ModelState.Remove("Course");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grade);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Grade.Any(e => e.GradeId == grade.GradeId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            LoadDropdowns(grade.StudentId, grade.CourseId);
            return View(grade);
        }

  
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var grade = await _context.Grade
                .Include(g => g.Course)
                .Include(g => g.Student).ThenInclude(s => s.User)
                .FirstOrDefaultAsync(m => m.GradeId == id);

            if (grade == null) return NotFound();

            return View(grade);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grade = await _context.Grade.FindAsync(id);
            if (grade != null)
            {
                _context.Grade.Remove(grade);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        private void LoadDropdowns(int? selectedStudent = null, int? selectedCourse = null)
        {
            var students = _context.Student.Include(s => s.User)
                .Select(s => new { StudentId = s.StudentId, FullName = s.User.FullName + " (Code: " + s.StudentId + ")" }).ToList();
            var courses = _context.Course.Select(c => new { c.CourseId, c.Name }).ToList();

            ViewData["StudentId"] = new SelectList(students, "StudentId", "FullName", selectedStudent);
            ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name", selectedCourse);
        }
    }
}