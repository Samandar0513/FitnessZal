// ============================================
// Areas/Admin/Controllers/DashboardController.cs
// ============================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessZal.Models;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bugun = DateTime.Today;
            var oyBoshi = new DateTime(bugun.Year, bugun.Month, 1);
            var oyOxiri = oyBoshi.AddMonths(1).AddDays(-1);

            // Statistika
            var jamiAzolar = await _context.Azolar.CountAsync();
            var faolAzolar = await _context.Azolar
                .CountAsync(a => a.FaolAzolik && a.AzolikTugashSana >= bugun);

            var bugungiMashgulotlar = await _context.Mashgulotlar
                .CountAsync(m => m.Faol && m.Sana.Date == bugun);

            // Oylik daromad (hozirgi oy)
            var oylikDaromad = await _context.AzolikTarixi
                .Where(a => a.TolovSanasi >= oyBoshi && a.TolovSanasi <= oyOxiri)
                .SumAsync(a => (decimal?)a.TolanganSumma) ?? 0;

            // Oxirgi 7 kunlik daromad
            var yettKunOldin = bugun.AddDays(-7);
            var haftalikDaromad = await _context.AzolikTarixi
                .Where(a => a.TolovSanasi >= yettKunOldin)
                .GroupBy(a => a.TolovSanasi.Date)
                .Select(g => new
                {
                    Sana = g.Key,
                    Summa = g.Sum(a => a.TolanganSumma)
                })
                .OrderBy(x => x.Sana)
                .ToListAsync();

            // Oxirgi a'zolar
            var oxirgiAzolar = await _context.Azolar
                .Include(a => a.Tarif)
                .OrderByDescending(a => a.YaratilganVaqt)
                .Take(5)
                .ToListAsync();

            // Bugungi mashg'ulotlar
            var bugungiMashgulotlarRoyxat = await _context.Mashgulotlar
                .Include(m => m.Murabbiy)
                .Where(m => m.Faol && m.Sana.Date == bugun)
                .OrderBy(m => m.BoshlanishVaqti)
                .ToListAsync();

            // O'qilmagan xabarlar
            var uqilmaganXabarlar = await _context.Aloqa
                .Where(a => !a.Oqilgan)
                .CountAsync();

            ViewBag.JamiAzolar = jamiAzolar;
            ViewBag.FaolAzolar = faolAzolar;
            ViewBag.BugungiMashgulotlar = bugungiMashgulotlar;
            ViewBag.OylikDaromad = oylikDaromad;
            ViewBag.HaftalikDaromad = haftalikDaromad;
            ViewBag.OxirgiAzolar = oxirgiAzolar;
            ViewBag.BugungiMashgulotlarRoyxat = bugungiMashgulotlarRoyxat;
            ViewBag.UqilmaganXabarlar = uqilmaganXabarlar;

            return View();
        }
    }
}