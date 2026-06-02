using LB12.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LB12.Controllers
{
    public class AccountController : Controller
    {
        private readonly MyDbContext _context;
        private readonly PasswordHasher<object> _passwordHasher;

        public AccountController(MyDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<object>();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string login, string password)
        {
            var user = await _context.Employees
                .FirstOrDefaultAsync(u => u.Login == login);

            if (user != null)
            {
                var verificationResult = _passwordHasher.VerifyHashedPassword(
                    null,
                    user.Password,
                    password
                );
                if (verificationResult != PasswordVerificationResult.Failed)
                {
                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim("EmployeeID", user.IdEmployee.ToString())
                };

                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "Home");
                }

            }
            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        ////UpdatePasswordsToHash
        //public async Task<IActionResult> UpdatePasswordsToHash()
        //{
        //    var users = await _context.Employees.ToListAsync();
        //    int count = 0;

        //    foreach (var user in users)
        //    {
        //        // Сохраняем старый пароль (он пока в открытом виде)
        //        var plainPassword = user.Password;

        //        // Хешируем его
        //        user.Password = _passwordHasher.HashPassword(null, plainPassword);
        //        count++;
        //    }

        //    await _context.SaveChangesAsync();

        //    return Content($"Обновлено {count} паролей!");
        //}
    }
}