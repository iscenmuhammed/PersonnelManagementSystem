using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Models;
namespace PersonnelManagementSystem.Controllers
{
    
    public class PozisyonController : Controller
    {
        private readonly AppDbContext _context;

        public PozisyonController(AppDbContext context)
        {
            _context = context;
        }

        //LİSTELEME (READ)
        public async Task<IActionResult> Index()
        {
            var pozisyonlar = await _context.Pozisyonlar
                                .Include(p => p.Departman)
                                .OrderBy(p => p.Id)
                                .ToListAsync();
            return View(pozisyonlar);
        }

        // ✅ DETAY (DETAILS)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var pozisyon = await _context.Pozisyonlar
                .Include(p => p.Departman)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pozisyon == null)
                return NotFound();

            return View(pozisyon);
        }

        // ✅ EKLE (CREATE)
        public IActionResult Create()
        {
            ViewBag.DepartmanId = new SelectList(_context.Departmanlar, "Id", "Ad");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pozisyon pozisyon)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pozisyon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmanId = new SelectList(_context.Departmanlar, "Id", "Ad", pozisyon.DepartmanId);
            return View(pozisyon);
        }

        // ✅ GÜNCELLE (EDIT)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var pozisyon = await _context.Pozisyonlar.FindAsync(id);
            if (pozisyon == null)
                return NotFound();

            ViewBag.DepartmanId = new SelectList(_context.Departmanlar, "Id", "Ad", pozisyon.DepartmanId);
            return View(pozisyon);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pozisyon pozisyon)
        {
            if (id != pozisyon.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pozisyon);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Pozisyonlar.Any(p => p.Id == pozisyon.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewBag.DepartmanId = new SelectList(_context.Departmanlar, "Id", "Ad", pozisyon.DepartmanId);
            return View(pozisyon);
        }

        // ✅ SİL (DELETE)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var pozisyon = await _context.Pozisyonlar
                .Include(p => p.Departman)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pozisyon == null)
                return NotFound();

            return View(pozisyon);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pozisyon = await _context.Pozisyonlar.FindAsync(id);
            if (pozisyon != null)
            {
                _context.Pozisyonlar.Remove(pozisyon);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
