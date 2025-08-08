using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Models;
using System.Linq;
using System.IO;


namespace PersonnelManagementSystem.Controllers
{
    public class RaporController : Controller
    {
        private readonly AppDbContext _context;

        public RaporController(AppDbContext context)
        {
            _context = context;
        }

        // Aktif personelleri listele
        public IActionResult Index()
        {
            var aktifPersoneller = _context.Personeller
                                           .Include(p => p.Pozisyon) // Pozisyon verisini de getir
                                           .Where(p => p.Aktif == 1)
                                           .ToList();

            return View(aktifPersoneller);
        }
        public IActionResult ExcelAktifPersoneller()
        {
            var aktifPersoneller = _context.Personeller
                                           .Include(p => p.Pozisyon)
                                           .Where(p => p.Aktif == 1)
                                           .ToList();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Aktif Personeller");

            // Başlıklar
            worksheet.Cell(1, 1).Value = "Ad";
            worksheet.Cell(1, 2).Value = "Soyad";
            worksheet.Cell(1, 3).Value = "Telefon";
            worksheet.Cell(1, 4).Value = "Eposta";
            worksheet.Cell(1, 5).Value = "Pozisyon";

            // Veriler
            for (int i = 0; i < aktifPersoneller.Count; i++)
            {
                var p = aktifPersoneller[i];
                worksheet.Cell(i + 2, 1).Value = p.Ad;
                worksheet.Cell(i + 2, 2).Value = p.Soyad;
                worksheet.Cell(i + 2, 3).Value = p.Telefon;
                worksheet.Cell(i + 2, 4).Value = p.Eposta;
                worksheet.Cell(i + 2, 5).Value = p.Pozisyon?.Ad ?? "Pozisyon Yok";
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "AktifPersoneller.xlsx");
        }


    }
}
