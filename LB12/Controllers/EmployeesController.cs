using LB12.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LB12.Controllers
{
    [Authorize]  // Доступ только авторизованным пользователям
    public class EmployeesController : Controller
    {
        private readonly MyDbContext _context;

        public EmployeesController(MyDbContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.Employees.Include(e => e.IdPaymentMethNavigation).Include(e => e.IdPostNavigation).Include(e => e.IdRateNavigation);
            return View(await myDbContext.ToListAsync());
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.IdPaymentMethNavigation)
                .Include(e => e.IdPostNavigation)
                .Include(e => e.IdRateNavigation)
                .FirstOrDefaultAsync(m => m.IdEmployee == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["IdPaymentMeth"] = new SelectList(_context.PaymentMethods, "IdPaymentMethod", "IdPaymentMethod");
            ViewData["IdPost"] = new SelectList(_context.Posts, "IdPost", "IdPost");
            ViewData["IdRate"] = new SelectList(_context.Rates, "IdRate", "IdRate");
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdEmployee,NameEmp,IdPost,DateAdd,IdRate,IdPaymentMeth,Login,Password")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdPaymentMeth"] = new SelectList(_context.PaymentMethods, "IdPaymentMethod", "IdPaymentMethod", employee.IdPaymentMeth);
            ViewData["IdPost"] = new SelectList(_context.Posts, "IdPost", "IdPost", employee.IdPost);
            ViewData["IdRate"] = new SelectList(_context.Rates, "IdRate", "IdRate", employee.IdRate);
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["IdPaymentMeth"] = new SelectList(_context.PaymentMethods, "IdPaymentMethod", "IdPaymentMethod", employee.IdPaymentMeth);
            ViewData["IdPost"] = new SelectList(_context.Posts, "IdPost", "IdPost", employee.IdPost);
            ViewData["IdRate"] = new SelectList(_context.Rates, "IdRate", "IdRate", employee.IdRate);
            return View(employee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdEmployee,NameEmp,IdPost,DateAdd,IdRate,IdPaymentMeth,Login,Password")] Employee employee)
        {
            if (id != employee.IdEmployee)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.IdEmployee))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdPaymentMeth"] = new SelectList(_context.PaymentMethods, "IdPaymentMethod", "IdPaymentMethod", employee.IdPaymentMeth);
            ViewData["IdPost"] = new SelectList(_context.Posts, "IdPost", "IdPost", employee.IdPost);
            ViewData["IdRate"] = new SelectList(_context.Rates, "IdRate", "IdRate", employee.IdRate);
            return View(employee);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.IdPaymentMethNavigation)
                .Include(e => e.IdPostNavigation)
                .Include(e => e.IdRateNavigation)
                .FirstOrDefaultAsync(m => m.IdEmployee == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(int id)
        {
            return _context.Employees.Any(e => e.IdEmployee == id);
        }
    }
}
