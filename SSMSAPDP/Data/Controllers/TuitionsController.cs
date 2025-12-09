using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class TuitionsController : Controller
    {
        private readonly SSMSAPDPContext _context;

        public TuitionsController(SSMSAPDPContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var tuitions = _context.Tuition
                .Include(t => t.Course)
                .Include(t => t.Student).ThenInclude(s => s.User);

            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                return View(await tuitions.Where(t => t.Student.User.Username == username).ToListAsync());
            }

            return View(await tuitions.ToListAsync());
        }
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyTuition()
        {
            var username = User.Identity.Name;
            var student = await _context.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username == username);

            if (student == null) return NotFound("No student information found.");

            var myTuitions = await _context.Tuition
                .Include(t => t.Course)
                .Where(t => t.StudentId == student.StudentId)
                .OrderByDescending(t => t.PaymentDate)
                .ToListAsync();

            return View(myTuitions);
        }

        // GET: Tuitions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tuition = await _context.Tuition
                .Include(t => t.Student).ThenInclude(s => s.User)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.TuitionId == id);

            if (tuition == null) return NotFound();

            // Nếu là Student, chỉ cho xem tuition của chính mình
            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                var student = await _context.Student.Include(s => s.User)
                    .FirstOrDefaultAsync(s => s.User.Username == username);

                if (student == null || tuition.StudentId != student.StudentId)
                {
                    return Forbid();
                }
            }

            return View(tuition);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var students = _context.Student.Include(s => s.User)
                .Select(s => new {
                    StudentId = s.StudentId,
                    FullName = s.User.FullName + " (ID: " + s.StudentId + ")"
                }).ToList();

            var courses = _context.Course.Select(c => new { c.CourseId, c.Name }).ToList();

            ViewData["StudentId"] = new SelectList(students, "StudentId", "FullName");
            ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Tuition tuition)
        {
            ModelState.Remove("Student");
            ModelState.Remove("Course");

            if (!tuition.Paid)
            {
                tuition.PaymentDate = null;
            }

            if (ModelState.IsValid)
            {
                _context.Add(tuition);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var students = _context.Student.Include(s => s.User)
                .Select(s => new { StudentId = s.StudentId, FullName = s.User.FullName + " (ID: " + s.StudentId + ")" }).ToList();
            var courses = _context.Course.Select(c => new { c.CourseId, c.Name }).ToList();

            ViewData["StudentId"] = new SelectList(students, "StudentId", "FullName", tuition.StudentId);
            ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name", tuition.CourseId);
            return View(tuition);
        }

        // GET: Tuitions/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tuition = await _context.Tuition
                .Include(t => t.Student).ThenInclude(s => s.User)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.TuitionId == id);

            if (tuition == null) return NotFound();

            var students = _context.Student.Include(s => s.User)
                .Select(s => new {
                    StudentId = s.StudentId,
                    FullName = s.User.FullName + " (ID: " + s.StudentId + ")"
                }).ToList();

            var courses = _context.Course.Select(c => new { c.CourseId, c.Name }).ToList();

            ViewData["StudentId"] = new SelectList(students, "StudentId", "FullName", tuition.StudentId);
            ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name", tuition.CourseId);

            return View(tuition);
        }

        // POST: Tuitions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Tuition tuition)
        {
            if (id != tuition.TuitionId) return NotFound();

            ModelState.Remove("Student");
            ModelState.Remove("Course");

            if (!tuition.Paid)
            {
                tuition.PaymentDate = null;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tuition);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TuitionExists(tuition.TuitionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var students = _context.Student.Include(s => s.User)
                .Select(s => new { StudentId = s.StudentId, FullName = s.User.FullName + " (ID: " + s.StudentId + ")" }).ToList();
            var courses = _context.Course.Select(c => new { c.CourseId, c.Name }).ToList();

            ViewData["StudentId"] = new SelectList(students, "StudentId", "FullName", tuition.StudentId);
            ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name", tuition.CourseId);

            return View(tuition);
        }

        // GET: Tuitions/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tuition = await _context.Tuition
                .Include(t => t.Student).ThenInclude(s => s.User)
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.TuitionId == id);

            if (tuition == null) return NotFound();

            return View(tuition);
        }

        // POST: Tuitions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tuition = await _context.Tuition.FindAsync(id);
            if (tuition != null)
            {
                _context.Tuition.Remove(tuition);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TuitionExists(int id)
        {
            return _context.Tuition.Any(e => e.TuitionId == id);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student,Admin")]
        public async Task<IActionResult> Pay(int id)
        {
            var tuition = await _context.Tuition.FindAsync(id);
            if (tuition == null) return NotFound();
            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                var student = await _context.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username == username);
                if (student == null || tuition.StudentId != student.StudentId)
                {
                    return Forbid(); 
                }
            }
            tuition.Paid = true;
            tuition.PaymentDate = DateTime.Now;

            _context.Update(tuition);
            await _context.SaveChangesAsync();
            if (User.IsInRole("Student")) return RedirectToAction(nameof(MyTuition));
            return RedirectToAction(nameof(Index));
        }
    }
}