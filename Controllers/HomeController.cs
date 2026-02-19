// ============================================
// Controllers/HomeController.cs
// ============================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessZal.Models;

namespace FitnessZal.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // Bosh sahifa
        public async Task<IActionResult> Index()
        {
            // Barcha ma'lumotlarni olish
            ViewBag.Xizmatlar = await _context.Xizmatlar
                .Where(x => x.Faol)
                .Take(6)
                .ToListAsync();

            ViewBag.Tariflar = await _context.Tariflar
                .Where(t => t.Faol)
                .OrderBy(t => t.Narx)
                .ToListAsync();

            ViewBag.Murabbiylar = await _context.Murabbiylar
                .Where(m => m.Faol)
                .Take(4)
                .ToListAsync();

            ViewBag.Mashgulotlar = await _context.Mashgulotlar
                .Include(m => m.Murabbiy)
                .Where(m => m.Faol && m.Sana >= DateTime.Today)
                .OrderBy(m => m.Sana)
                .ThenBy(m => m.BoshlanishVaqti)
                .Take(10)
                .ToListAsync();

            ViewBag.Aksiyalar = await _context.Aksiya
                .Where(a => a.Faol && a.BoshlanishSana <= DateTime.Now && a.TugashSana >= DateTime.Now)
                .ToListAsync();

            // Statistika
            ViewBag.JamiAzolar = await _context.Azolar.CountAsync();
            ViewBag.FaolAzolar = await _context.Azolar.CountAsync(a => a.FaolAzolik);
            ViewBag.JamiMurabbiylar = await _context.Murabbiylar.CountAsync(m => m.Faol);

            return View();
        }

        // Biz haqimizda
        public async Task<IActionResult> Haqimizda()
        {
            ViewBag.JamiAzolar = await _context.Azolar.CountAsync();
            ViewBag.FaolAzolar = await _context.Azolar.CountAsync(a => a.FaolAzolik);
            ViewBag.JamiMurabbiylar = await _context.Murabbiylar.CountAsync(m => m.Faol);
            ViewBag.TajribaYillari = 10; // Hardcoded

            return View();
        }

        // Xizmatlar
        public async Task<IActionResult> Xizmatlar()
        {
            var xizmatlar = await _context.Xizmatlar
                .Where(x => x.Faol)
                .OrderBy(x => x.Nomi)
                .ToListAsync();

            return View(xizmatlar);
        }

        // Tariflar
        public async Task<IActionResult> Tariflar()
        {
            var tariflar = await _context.Tariflar
                .Where(t => t.Faol)
                .OrderBy(t => t.Narx)
                .ToListAsync();

            return View(tariflar);
        }

        // Mashg'ulot jadvali
        public async Task<IActionResult> Jadval()
        {
            var bugun = DateTime.Today;
            var keyingiHafta = bugun.AddDays(7);

            var mashgulotlar = await _context.Mashgulotlar
                .Include(m => m.Murabbiy)
                .Where(m => m.Faol && m.Sana >= bugun && m.Sana <= keyingiHafta)
                .OrderBy(m => m.Sana)
                .ThenBy(m => m.BoshlanishVaqti)
                .ToListAsync();

            return View(mashgulotlar);
        }

        // Murabbiylar
        public async Task<IActionResult> Murabbiylar()
        {
            var murabbiylar = await _context.Murabbiylar
                .Where(m => m.Faol)
                .OrderBy(m => m.Ism)
                .ToListAsync();

            return View(murabbiylar);
        }

        // Aloqa
        [HttpGet]
        public IActionResult Aloqa()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aloqa(Aloqa model)
        {
            if (ModelState.IsValid)
            {
                // Avtomatik to'ldiriladigan maydonlar
                model.Oqilgan = false;
                model.YuborilganSana = DateTime.Now;

                _context.Aloqa.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Xabaringiz muvaffaqiyatli yuborildi! Tez orada siz bilan bog'lanamiz.";
                return RedirectToAction(nameof(Aloqa));
            }

            return View(model);
        }

        // Error sahifa
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}