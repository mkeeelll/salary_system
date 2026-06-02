using LB12.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LB12.Controllers
{
    [Authorize]
    public class TrackingCardsController : Controller
    {
        private readonly MyDbContext _context;

        public TrackingCardsController(MyDbContext context)
        {
            _context = context;
        }

        // GET: TrackingCards
        public async Task<IActionResult> Index()
        {
            var myDbContext = _context.TrackingCards.Include(t => t.IdEmployeeNavigation).Include(t => t.IdStatusDocumentNavigation);
            return View(await myDbContext.ToListAsync());
        }

        // GET: TrackingCards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trackingCard = await _context.TrackingCards
                .Include(t => t.IdEmployeeNavigation)
                .Include(t => t.IdStatusDocumentNavigation)
                .FirstOrDefaultAsync(m => m.IdTrackingCard == id);
            if (trackingCard == null)
            {
                return NotFound();
            }

            return View(trackingCard);
        }

        // GET: TrackingCards/Create
        public IActionResult Create()
        {
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "IdEmployee");
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "IdStatusDocument");
            return View();
        }

        // POST: TrackingCards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTrackingCard,IdEmployee,Date,TimeStart,TimeEnd,IdStatusDocument")] TrackingCard trackingCard)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trackingCard);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "IdEmployee", trackingCard.IdEmployee);
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "IdStatusDocument", trackingCard.IdStatusDocument);
            return View(trackingCard);
        }

        // GET: TrackingCards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trackingCard = await _context.TrackingCards.FindAsync(id);
            if (trackingCard == null)
            {
                return NotFound();
            }
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "IdEmployee", trackingCard.IdEmployee);
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "IdStatusDocument", trackingCard.IdStatusDocument);
            return View(trackingCard);
        }

        // POST: TrackingCards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdTrackingCard,IdEmployee,Date,TimeStart,TimeEnd,IdStatusDocument")] TrackingCard trackingCard)
        {
            if (id != trackingCard.IdTrackingCard)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trackingCard);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrackingCardExists(trackingCard.IdTrackingCard))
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
            ViewData["IdEmployee"] = new SelectList(_context.Employees, "IdEmployee", "IdEmployee", trackingCard.IdEmployee);
            ViewData["IdStatusDocument"] = new SelectList(_context.StatusDocuments, "IdStatusDocument", "IdStatusDocument", trackingCard.IdStatusDocument);
            return View(trackingCard);
        }

        // GET: TrackingCards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trackingCard = await _context.TrackingCards
                .Include(t => t.IdEmployeeNavigation)
                .Include(t => t.IdStatusDocumentNavigation)
                .FirstOrDefaultAsync(m => m.IdTrackingCard == id);
            if (trackingCard == null)
            {
                return NotFound();
            }

            return View(trackingCard);
        }

        // POST: TrackingCards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trackingCard = await _context.TrackingCards.FindAsync(id);
            if (trackingCard != null)
            {
                _context.TrackingCards.Remove(trackingCard);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrackingCardExists(int id)
        {
            return _context.TrackingCards.Any(e => e.IdTrackingCard == id);
        }
    }
}
