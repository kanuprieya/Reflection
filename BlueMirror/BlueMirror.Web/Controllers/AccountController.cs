using Microsoft.AspNetCore.Mvc;
using Reflection.DAL;
using Reflection.Models.Entities;
using Reflection.Models.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace Reflection.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register([Bind("Username,FirstName,LastName,MailId,Password")] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.Username == model.Username))
            {
                ViewData["Message"] = "Username already taken.";
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                FirstName = model.FirstName,
                LastName = model.LastName,
                MailId = model.MailId,
                PasswordHash = Hash(model.Password)
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            HttpContext.Session.SetString("FirstName", model.FirstName);
            TempData["Message"] = "Registered successfully. Please log in.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login([Bind("Username,Password")] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var hashed = Hash(model.Password);
            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == hashed);
            //user getting set as the object for Users if the username and password match.
            if (user == null)
            {
                ViewData["Message"] = "Invalid username or password.";
                return View(model);
            }

            HttpContext.Session.SetString("Username", model.Username);//Setting the Username for favs list

            HttpContext.Session.SetString("FirstName",user.FirstName);//Setting the Firstname for _Layout
            return RedirectToAction("Artists", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(bytes);
        }
    }
}
