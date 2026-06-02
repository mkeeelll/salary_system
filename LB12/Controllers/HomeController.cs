using LB12.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LB12.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly MyDbContext _context;

        public HomeController(MyDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // ѕолучаем ID текущего пользовател€ из claims
            var employeeIdClaim = User.FindFirst("EmployeeID")?.Value;

            if (employeeIdClaim != null && int.TryParse(employeeIdClaim, out int employeeId))
            {
                // ѕолучаем данные текущего сотрудника
                var currentEmployee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.IdEmployee == employeeId);

                if (currentEmployee != null)
                {
                    ViewBag.UserFullName = currentEmployee.NameEmp;
                }
                else
                {
                    ViewBag.UserFullName = User.Identity.Name;
                }
            }
            else
            {
                ViewBag.UserFullName = User.Identity.Name;
            }

            // ѕолучаем сотрудников с неутвержденным расчетом
            // «десь логика может быть разной в зависимости от вашей бизнес-логики
            // Ќапример, сотрудники, у которых нет расчетных листов за текущий период
            var employeesWithPendingCalculation = await _context.Employees
                .Include(e => e.BillingSlips)
                .Where(e => !e.BillingSlips.Any(bs => bs.BillingDate.Month == DateTime.Now.Month
                                                    && bs.BillingDate.Year == DateTime.Now.Year))
                .Take(6) // ќграничиваем до 6 дл€ примера
                .ToListAsync();

            // ≈сли нет таких сотрудников, покажем всех
            if (!employeesWithPendingCalculation.Any())
            {
                employeesWithPendingCalculation = await _context.Employees
                    .Take(6)
                    .ToListAsync();
            }

            ViewBag.PendingEmployees = employeesWithPendingCalculation;
            ViewBag.PendingCount = employeesWithPendingCalculation.Count;

            // “екуща€ дата
            ViewBag.CurrentDate = DateTime.Now.ToString("dd MMMM yyyy") + "г.";

            return View();
        }
    }
}