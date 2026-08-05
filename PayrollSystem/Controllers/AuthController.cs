using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using PayrollSystem.Models;
using PayrollSystem.Services;

namespace PayrollSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = _authService.Login(model);

            if (result == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            HttpContext.Session.SetString("JwtToken", result.Token ?? "");
            HttpContext.Session.SetString("UserName", result.FullName ?? "");
            HttpContext.Session.SetString("UserRole", result.Role ?? "");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,  result.FullName ?? ""),
                new Claim(ClaimTypes.Email, model.Email    ?? ""),
                new Claim(ClaimTypes.Role,  result.Role    ?? "Employee")
            };

            var identity = new ClaimsIdentity(claims, "CookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("CookieAuth", principal);

            TempData["Success"] = $"Welcome back, {result.FullName}!";
            return RedirectToAction("Index", "Employee");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            bool success = _authService.Register(model);

            if (success)
            {
                TempData["Success"] = "Account created! Please login.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Registration failed. Email may already exist.");
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}