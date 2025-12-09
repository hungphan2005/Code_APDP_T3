using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SSMSAPDP.Data;
using SSMSAPDP.Models;
using SSMSAPDP.ViewModels;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SSMSAPDP.ViewModels;

namespace SSMSAPDP.Controllers
{
    public class AuthController : Controller
    {
        private readonly SSMSAPDPContext _context;

        public AuthController(SSMSAPDPContext context)
        {
            _context = context;
        }

    
        [HttpGet]
        public IActionResult Login()
        {
          
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
              
                var user = await _context.User.FirstOrDefaultAsync(u => u.Username == model.Username);

               
                if (user != null && user.PasswordHash == HashPassword(model.Password))
                {
                   
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, user.Role), 
                        new Claim("UserId", user.UserId.ToString()), 
                        new Claim("FullName", user.FullName ?? "User")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true, 
                        ExpiresUtc = DateTime.UtcNow.AddMinutes(60)
                    };

                    
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    
                    if (user.Role == "Admin") return RedirectToAction("Admin", "Dashboard");
                    if (user.Role == "Teacher") return RedirectToAction("Teacher", "Dashboard");
                    if (user.Role == "Student") return RedirectToAction("Student", "Dashboard");

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Incorrect username or password.");
            }
            return View(model);
        }

        // --- ĐĂNG KÝ ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                
                if (await _context.User.AnyAsync(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("Username", "This username is already in use.");
                    return View(model);
                }

                
                var user = new User
                {
                    Username = model.Username,
                    PasswordHash = HashPassword(model.Password),
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Role = model.Role
                };

              
                _context.Add(user);
                await _context.SaveChangesAsync();

                
                if (user.Role == "Student")
                {
                    _context.Student.Add(new Student
                    {
                        UserId = user.UserId,
                        Class = "Not updated yet",
                        Address = "Not updated yet",
                        DOB = DateTime.Now
                    });
                }
                else if (user.Role == "Teacher")
                {
                    _context.Teacher.Add(new Teacher
                    {
                        UserId = user.UserId,
                        Department = "Not updated yet"
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(model);
        }
   
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

   
        public IActionResult AccessDenied()
        {
            return View(); 
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}