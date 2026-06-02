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
    public class BillingPeriodsController : Controller
    {
        private readonly MyDbContext _context;

        public BillingPeriodsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: BillingPeriods
        public async Task<IActionResult> Index()
        {
            return View(await _context.BillingPeriods.ToListAsync());
        }

        // GET: BillingPeriods/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingPeriod = await _context.BillingPeriods
                .FirstOrDefaultAsync(m => m.IdPeriod == id);
            if (billingPeriod == null)
            {
                return NotFound();
            }

            return View(billingPeriod);
        }

        // GET: BillingPeriods/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: BillingPeriods/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPeriod,PeriodStart,PeriodEnd,PeriodType")] BillingPeriod billingPeriod)
        {
            if (ModelState.IsValid)
            {
                _context.Add(billingPeriod);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(billingPeriod);
        }

        // GET: BillingPeriods/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingPeriod = await _context.BillingPeriods.FindAsync(id);
            if (billingPeriod == null)
            {
                return NotFound();
            }
            return View(billingPeriod);
        }

        // POST: BillingPeriods/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPeriod,PeriodStart,PeriodEnd,PeriodType")] BillingPeriod billingPeriod)
        {
            if (id != billingPeriod.IdPeriod)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(billingPeriod);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BillingPeriodExists(billingPeriod.IdPeriod))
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
            return View(billingPeriod);
        }

        // GET: BillingPeriods/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billingPeriod = await _context.BillingPeriods
                .FirstOrDefaultAsync(m => m.IdPeriod == id);
            if (billingPeriod == null)
            {
                return NotFound();
            }

            return View(billingPeriod);
        }

        // POST: BillingPeriods/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var billingPeriod = await _context.BillingPeriods.FindAsync(id);
            if (billingPeriod != null)
            {
                _context.BillingPeriods.Remove(billingPeriod);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BillingPeriodExists(int id)
        {
            return _context.BillingPeriods.Any(e => e.IdPeriod == id);
        }
    }
}
