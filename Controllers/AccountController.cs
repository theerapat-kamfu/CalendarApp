using CalendarApp.Data;
using CalendarApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace CalendarApp.Controllers
{
    public class AccountController : Controller
    {
        public readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(String username, string password)
        {
            var user = _context.users.FirstOrDefault(u => u.username == username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.password_hash))
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.username),
            new Claim(ClaimTypes.NameIdentifier, user.user_id.ToString()),
            new Claim(ClaimTypes.Role, user.role)
        };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Events");

        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Denied()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        
        [HttpPost]
        public IActionResult Register(string username, string password, string role)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "กรุณากรอกข้อมูลให้ครบ";
                return View();
            }

            if (_context.users.Any(u => u.username == username))
            {
                ViewBag.Error = "Username ถูกใช้งานแล้ว";
                return View();
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                username = username,
                password_hash = passwordHash,
                role = string.IsNullOrEmpty(role) ? "User" : role
            };

            _context.users.Add(newUser);
            _context.SaveChanges();

            ViewBag.Success = $"สร้าง User {username} สำเร็จ (Role: {newUser.role})";
            return View();
        }


    }
}