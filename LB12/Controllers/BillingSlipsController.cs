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
    public class BillingSlipsController : Controller
    {
        private readonly MyDbContext _context;

        public BillingSlipsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: BillingSlips
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.BillingSlips
                .Include(b => b.IdEmployeeNavigation)
                .Include(b => b.IdPeriodNavigation)
                .Include(b => b.IdStatusDocumentNavigation);
            return View(await myDbContext.ToListAsync());
        }

        // GET: BillingSlips/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingSlip = await _context.BillingSlips
                .Include(b => b.IdEmployeeNavigation)
                .Include(b => b.IdPeriodNavigation)
                .Include(b => b.IdStatusDocumentNavigation)
                .FirstOrDefaultAsync(m => m.NumberBillingSlip == id);
            if (billingSlip == null)
            {
                return NotFound();
            }

            return View(billingSlip);
        }

        // GET: BillingSlips/Create
        public IActionResult Create()
        {
            // ИСПРАВЛЕНО: показываем NameEmp вместо ID
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "NameEmp");

            // ИСПРАВЛЕНО: показываем PeriodType вместо ID
            ViewData["IdPeriod"] = new SelectList(_context.BillingPeriods, "IdPeriod", "PeriodType");

            // ИСПРАВЛЕНО: показываем NameStatus вместо ID
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "NameStatus");

            return View();
        }

        // POST: BillingSlips/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NumberBillingSlip,IdEmployee,IdPeriod,BillingDate,BasicPayment,Commissions,IdStatusDocument")] BillingSlip billingSlip)
        {
            if (ModelState.IsValid)
            {
                _context.Add(billingSlip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // ИСПРАВЛЕНО: показываем NameEmp вместо ID
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "NameEmp", billingSlip.IdEmployee);

            // ИСПРАВЛЕНО: показываем PeriodType вместо ID
            ViewData["IdPeriod"] = new SelectList(_context.BillingPeriods, "IdPeriod", "PeriodType", billingSlip.IdPeriod);

            // ИСПРАВЛЕНО: показываем NameStatus вместо ID
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "NameStatus", billingSlip.IdStatusDocument);

            return View(billingSlip);
        }

        // GET: BillingSlips/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingSlip = await _context.BillingSlips.FindAsync(id);
            if (billingSlip == null)
            {
                return NotFound();
            }

            // ИСПРАВЛЕНО: показываем NameEmp вместо ID
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "NameEmp", billingSlip.IdEmployee);

            // ИСПРАВЛЕНО: показываем PeriodType вместо ID
            ViewData["IdPeriod"] = new SelectList(_context.BillingPeriods, "IdPeriod", "PeriodType", billingSlip.IdPeriod);

            // ИСПРАВЛЕНО: показываем NameStatus вместо ID
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "NameStatus", billingSlip.IdStatusDocument);

            return View(billingSlip);
        }

        // POST: BillingSlips/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NumberBillingSlip,IdEmployee,IdPeriod,BillingDate,BasicPayment,Commissions,IdStatusDocument")] BillingSlip billingSlip)
        {
            if (id != billingSlip.NumberBillingSlip)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(billingSlip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BillingSlipExists(billingSlip.NumberBillingSlip))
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

            // ИСПРАВЛЕНО: показываем NameEmp вместо ID
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "NameEmp", billingSlip.IdEmployee);

            // ИСПРАВЛЕНО: показываем PeriodType вместо ID
            ViewData["IdPeriod"] = new SelectList(_context.BillingPeriods, "IdPeriod", "PeriodType", billingSlip.IdPeriod);

            // ИСПРАВЛЕНО: показываем NameStatus вместо ID
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "NameStatus", billingSlip.IdStatusDocument);

            return View(billingSlip);
        }

        // GET: BillingSlips/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingSlip = await _context.BillingSlips
                .Include(b => b.IdEmployeeNavigation)
                .Include(b => b.IdPeriodNavigation)
                .Include(b => b.IdStatusDocumentNavigation)
                .FirstOrDefaultAsync(m => m.NumberBillingSlip == id);
            if (billingSlip == null)
            {
                return NotFound();
            }

            return View(billingSlip);
        }

        // POST: BillingSlips/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var billingSlip = await _context.BillingSlips.FindAsync(id);
            if (billingSlip != null)
            {
                _context.BillingSlips.Remove(billingSlip);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BillingSlipExists(int id)
        {
            return _context.BillingSlips.Any(e => e.NumberBillingSlip == id);
        }
    }
}