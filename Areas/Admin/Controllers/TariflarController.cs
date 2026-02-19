using FitnessZal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TariflarController : Controller
    {
        private readonly AppDbContext _context;

        public TariflarController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tariflar = await _context.Tariflar
                .OrderBy(t => t.Narx)
                .ToListAsync();
            return View(tariflar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tariflar model)
        {
            if (ModelState.IsValid)
            {
                _context.Tariflar.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Tarif muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var tarif = await _context.Tariflar.FindAsync(id);
            if (tarif == null) return NotFound();
            return View(tarif);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Tariflar model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Tarif tahrirlandi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var tarif = await _context.Tariflar.FindAsync(id);
            if (tarif == null) return NotFound();

            _context.Tariflar.Remove(tarif);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tarif o'chirildi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var tarif = await _context.Tariflar.FindAsync(id);
            if (tarif == null) return NotFound();

            tarif.Faol = !tarif.Faol;
            await _context.SaveChangesAsync();

            return Json(new { success = true, active = tarif.Faol });
        }
    }
}