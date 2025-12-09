using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;
using System.Security.Claims;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class OnlineServicesController : Controller
    {
        private readonly SSMSAPDPContext _context;
        public OnlineServicesController(SSMSAPDPContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
          
            var services = _context.OnlineService.Include(o => o.Student).ThenInclude(s => s.User);

          
            if (User.IsInRole("Student"))
            {
                var username = User.Identity.Name;
                return View(await services.Where(s => s.Student.User.Username == username).ToListAsync());
            }
            return View(await services.ToListAsync());
        }

        [Authorize(Roles = "Student")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create(OnlineService onlineService)
        {
        
            var username = User.Identity.Name;
            var student = await _context.Student.Include(s => s.User).FirstOrDefaultAsync(s => s.User.Username == username);

            if (student != null)
            {
                onlineService.StudentId = student.StudentId;
                onlineService.Status = "Pending";
                onlineService.DateRequested = DateTime.Now;

                ModelState.Remove("Student");
                ModelState.Remove("StudentId");

                if (ModelState.IsValid)
                {
                    _context.Add(onlineService);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(onlineService);
        }


    }
}