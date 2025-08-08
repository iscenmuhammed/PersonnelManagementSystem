using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Models;



namespace PersonnelManagementSystem.Controllers
{
      
    public class PersonelController : Controller
    {
        private readonly AppDbContext _context;

        public PersonelController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var personel = await _context.Personeller.FindAsync(id);
            if (personel == null) return NotFound();

            ViewBag.PozisyonId = new SelectList(_context.Pozisyonlar, "Id", "Ad", personel.PozisyonId);
            return View(personel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken] // Bunu araştıralım
        public async Task<IActionResult> Edit(int id, Personel personel)
        {
            if (id != personel.ID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(personel);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Personeller.Any(p => p.ID == personel.ID))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewBag.PozisyonId = new SelectList(_context.Pozisyonlar, "Id", "Ad", personel.PozisyonId);
            return View(personel);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var personel = await _context.Personeller
                                 .Include(p => p.Pozisyon)
                                 .FirstOrDefaultAsync(p => p.ID == id);

            if (personel == null) return NotFound();

            return View(personel);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var personel = await _context.Personeller.FindAsync(id);
            if (personel != null)
            {
                _context.Personeller.Remove(personel);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var personel = await _context.Personeller
                .Include(p => p.Pozisyon)
                .FirstOrDefaultAsync(p => p.ID == id);

            if (personel == null) return NotFound();

            return View(personel);
        }
        public async Task<IActionResult> Index()
        {
            var personeller = await _context.Personeller.Include(p => p.Pozisyon).ToListAsync();
            return View(personeller);
        }
        // GET: Personel/Create
        public IActionResult Create()
        {
            ViewBag.PozisyonId = new SelectList(_context.Pozisyonlar, "Id", "Ad");
            return View();
        }

        // POST: Personel/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Personel personel)
        {
            if (ModelState.IsValid)
            {
                _context.Personeller.Add(personel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PozisyonId = new SelectList(_context.Pozisyonlar, "Id", "Ad", personel.PozisyonId);
            return View(personel);
        }




    }
}
