using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessZal.Models;
using FitnessZal.Models.ViewModels;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MashgulotlarController : Controller
    {
        private readonly AppDbContext _context;

        public MashgulotlarController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var mashgulotlar = await _context.Mashgulotlar
                .Include(m => m.Murabbiy)
                .OrderByDescending(m => m.Sana)
                .ThenBy(m => m.BoshlanishVaqti)
                .ToListAsync();
            return View(mashgulotlar);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Murabbiylar = await _context.Murabbiylar.Where(m => m.Faol).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MashgulotCreateVM model)
        {
            if (ModelState.IsValid)
            {
                var mashgulot = new Mashgulotlar
                {
                    Nomi = model.Nomi,
                    Sana = model.Sana,
                    BoshlanishVaqti = model.BoshlanishVaqti,
                    TugashVaqti = model.TugashVaqti,
                    Tavsif = model.Tavsif,
                    MaksimalIshtirokchilar = model.MaksimalIshtirokchilar,
                    MurabbiyId = model.MurabbiyId
                };

                _context.Mashgulotlar.Add(mashgulot);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Mashg'ulot muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Murabbiylar = await _context.Murabbiylar.Where(m => m.Faol).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var mashgulot = await _context.Mashgulotlar.FindAsync(id);
            if (mashgulot == null) return NotFound();

            ViewBag.Murabbiylar = await _context.Murabbiylar.Where(m => m.Faol).ToListAsync();
            return View(mashgulot);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Mashgulotlar model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Mashg'ulot tahrirlandi!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Murabbiylar = await _context.Murabbiylar.Where(m => m.Faol).ToListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var mashgulot = await _context.Mashgulotlar.FindAsync(id);
            if (mashgulot == null) return NotFound();

            _context.Mashgulotlar.Remove(mashgulot);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Mashg'ulot o'chirildi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var mashgulot = await _context.Mashgulotlar.FindAsync(id);
            if (mashgulot == null) return NotFound();

            mashgulot.Faol = !mashgulot.Faol;
            await _context.SaveChangesAsync();

            return Json(new { success = true, active = mashgulot.Faol });
        }
    }
}