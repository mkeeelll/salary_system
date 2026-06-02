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
    public class StatusDocumentsController : Controller
    {
        private readonly MyDbContext _context;

        public StatusDocumentsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: StatusDocuments
        public async Task<IActionResult> Index()
        {
            return View(await _context.StatusDocuments.ToListAsync());
        }

        // GET: StatusDocuments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var statusDocument = await _context.StatusDocuments
                .FirstOrDefaultAsync(m => m.IdStatusDocument == id);
            if (statusDocument == null)
            {
                return NotFound();
            }

            return View(statusDocument);
        }

        // GET: StatusDocuments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: StatusDocuments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdStatusDocument,NameStatus")] StatusDocument statusDocument)
        {
            if (ModelState.IsValid)
            {
                _context.Add(statusDocument);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(statusDocument);
        }

        // GET: StatusDocuments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var statusDocument = await _context.StatusDocuments.FindAsync(id);
            if (statusDocument == null)
            {
                return NotFound();
            }
            return View(statusDocument);
        }

        // POST: StatusDocuments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdStatusDocument,NameStatus")] StatusDocument statusDocument)
        {
            if (id != statusDocument.IdStatusDocument)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(statusDocument);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StatusDocumentExists(statusDocument.IdStatusDocument))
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
            return View(statusDocument);
        }

        // GET: StatusDocuments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var statusDocument = await _context.StatusDocuments
                .FirstOrDefaultAsync(m => m.IdStatusDocument == id);
            if (statusDocument == null)
            {
                return NotFound();
            }

            return View(statusDocument);
        }

        // POST: StatusDocuments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var statusDocument = await _context.StatusDocuments.FindAsync(id);
            if (statusDocument != null)
            {
                _context.StatusDocuments.Remove(statusDocument);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StatusDocumentExists(int id)
        {
            return _context.StatusDocuments.Any(e => e.IdStatusDocument == id);
        }
    }
}
