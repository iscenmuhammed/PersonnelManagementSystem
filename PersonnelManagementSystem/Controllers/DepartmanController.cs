using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Models;




namespace PersonnelManagementSystem.Controllers
{
    
    public class DepartmanController : Controller
    {
        private readonly Data.AppDbContext _context;

        public DepartmanController(Data.AppDbContext context)
        {
            _context = context;
        }

        // ✅ Listeleme
        public IActionResult Index()
        {
            var departmanlar = _context.Departmanlar
                                       .OrderBy(d => d.Id)
                                       .ToList();
            return View(departmanlar);
        }

        // ✅ Ekleme Sayfası (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ✅ Ekleme İşlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Departman departman)
        {
            if (ModelState.IsValid)
            {
                _context.Departmanlar.Add(departman);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(departman);
        }

        // ✅ Düzenleme Sayfası (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var departman = await _context.Departmanlar.FindAsync(id);
            if (departman == null)
                return NotFound();

            return View(departman);
        }

        // ✅ Düzenleme İşlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Departman departman)
        {
            if (id != departman.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(departman);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Departmanlar.Any(d => d.Id == departman.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            return View(departman);
        }

        // ✅ Silme Sayfası (GET)
        public IActionResult Delete(int id)
        {
            var departman = _context.Departmanlar.Find(id);
            if (departman == null)
                return NotFound();

            return View(departman);
        }

        // ✅ Silme İşlemi (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var departman = _context.Departmanlar.Find(id);
            if (departman != null)
            {
                _context.Departmanlar.Remove(departman);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: Departman/Details/5
        public IActionResult Details(int id)
        {
            var departman = _context.Departmanlar.Find(id);
            if (departman == null)
                return NotFound();

            return View(departman);
        }


    }
}
