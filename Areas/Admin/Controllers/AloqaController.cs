using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessZal.Models;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AloqaController : Controller
    {
        private readonly AppDbContext _context;

        public AloqaController(AppDbContext context)
        {
            _context = context;
        }

        // Barcha xabarlar
        public async Task<IActionResult> Index()
        {
            var xabarlar = await _context.Aloqa
                .OrderByDescending(a => a.YuborilganSana)
                .ToListAsync();

            ViewBag.YangiXabarlar = await _context.Aloqa.CountAsync(a => !a.Oqilgan);
            return View(xabarlar);
        }

        // Xabar tafsilotlari
        public async Task<IActionResult> Details(int id)
        {
            var xabar = await _context.Aloqa.FindAsync(id);
            if (xabar == null) return NotFound();

            // Xabarni o'qilgan deb belgilash
            if (!xabar.Oqilgan)
            {
                xabar.Oqilgan = true;
                await _context.SaveChangesAsync();
            }

            return View(xabar);
        }

        // O'qilgan deb belgilash
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var xabar = await _context.Aloqa.FindAsync(id);
            if (xabar == null) return NotFound();

            xabar.Oqilgan = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabar o'qilgan deb belgilandi!";
            return RedirectToAction(nameof(Index));
        }

        // O'qilmagan deb belgilash
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            var xabar = await _context.Aloqa.FindAsync(id);
            if (xabar == null) return NotFound();

            xabar.Oqilgan = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabar o'qilmagan deb belgilandi!";
            return RedirectToAction(nameof(Index));
        }

        // Xabarni o'chirish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var xabar = await _context.Aloqa.FindAsync(id);
            if (xabar == null) return NotFound();

            _context.Aloqa.Remove(xabar);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xabar o'chirildi!";
            return RedirectToAction(nameof(Index));
        }
    }
}