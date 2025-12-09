using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;

namespace SSMSAPDP.Controllers
{
    [Authorize]
    public class FeedbacksController : Controller
    {
        private readonly SSMSAPDPContext _context;
        public FeedbacksController(SSMSAPDPContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var query = _context.Feedback.Include(f => f.User).Include(f => f.Target).AsQueryable();
            if (!User.IsInRole("Admin"))
            {
             
                query = query.Where(f => f.User.Username == User.Identity.Name);
            }
            return View(await query.ToListAsync());
        }

        public IActionResult Create()
        {
      
            var users = _context.User
                .Where(u => u.Username != User.Identity.Name) 
                .Select(u => new {
                    UserId = u.UserId,
                    FullName = u.FullName + " (" + u.Role + ")" 
                }).ToList();

     
            ViewData["TargetId"] = new SelectList(users, "UserId", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Feedback feedback)
        {
            var currentUser = await _context.User.FirstOrDefaultAsync(u => u.Username == User.Identity.Name);
            if (currentUser != null)
            {
                feedback.UserId = currentUser.UserId;
                feedback.DateCreated = DateTime.Now;
                ModelState.Remove("User");
                ModelState.Remove("UserId");
                ModelState.Remove("Target");

                if (ModelState.IsValid)
                {
                    _context.Add(feedback);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            var users = _context.User
                .Where(u => u.Username != User.Identity.Name)
                .Select(u => new { UserId = u.UserId, FullName = u.FullName + " (" + u.Role + ")" }).ToList();
            ViewData["TargetId"] = new SelectList(users, "UserId", "FullName", feedback.TargetId);

            return View(feedback);
        }
    }
}