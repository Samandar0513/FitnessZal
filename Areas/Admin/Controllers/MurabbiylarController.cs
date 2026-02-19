using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessZal.Models;
using FitnessZal.Models.ViewModels;
using FitnessZal.Helpers;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MurabbiylarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MurabbiylarController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var murabbiylar = await _context.Murabbiylar
                .OrderBy(m => m.Ism)
                .ToListAsync();
            return View(murabbiylar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MurabbiyCreateVM model)
        {
            if (ModelState.IsValid)
            {
                var murabbiy = new Murabbiylar
                {
                    Ism = model.Ism,
                    Familiya = model.Familiya,
                    Yunalish = model.Yunalish,
                    Tajriba = model.Tajriba,
                    Telefon = model.Telefon,
                    Email = model.Email,
                    Biografiya = model.Biografiya // TO'G'RI!
                };

                if (model.RasmFile != null)
                {
                    murabbiy.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "murabbiylar", _environment);
                }

                _context.Murabbiylar.Add(murabbiy);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Murabbiy muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var murabbiy = await _context.Murabbiylar.FindAsync(id);
            if (murabbiy == null) return NotFound();

            var model = new MurabbiyEditVM
            {
                Id = murabbiy.Id,
                Ism = murabbiy.Ism,
                Familiya = murabbiy.Familiya,
                Yonalish = murabbiy.Yunalish,
                Tajriba = murabbiy.Tajriba,
                Telefon = murabbiy.Telefon,
                Email = murabbiy.Email,
                Biografiya = murabbiy.Biografiya, // TO'G'RI!
                JoriyRasm = murabbiy.Rasm,
                Faol = murabbiy.Faol
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MurabbiyEditVM model)
        {
            if (ModelState.IsValid)
            {
                var murabbiy = await _context.Murabbiylar.FindAsync(model.Id);
                if (murabbiy == null) return NotFound();

                murabbiy.Ism = model.Ism;
                murabbiy.Familiya = model.Familiya;
                murabbiy.Yunalish = model.Yonalish;
                murabbiy.Tajriba = model.Tajriba;
                murabbiy.Telefon = model.Telefon;
                murabbiy.Email = model.Email;
                murabbiy.Biografiya = model.Biografiya; // TO'G'RI!
                murabbiy.Faol = model.Faol;

                if (model.RasmFile != null)
                {
                    if (!string.IsNullOrEmpty(murabbiy.Rasm))
                    {
                        FileUploadHelper.DeleteImage(murabbiy.Rasm, "murabbiylar", _environment);
                    }
                    murabbiy.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "murabbiylar", _environment);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Murabbiy tahrirlandi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var murabbiy = await _context.Murabbiylar.FindAsync(id);
            if (murabbiy == null) return NotFound();

            if (!string.IsNullOrEmpty(murabbiy.Rasm))
            {
                FileUploadHelper.DeleteImage(murabbiy.Rasm, "murabbiylar", _environment);
            }

            _context.Murabbiylar.Remove(murabbiy);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Murabbiy o'chirildi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var murabbiy = await _context.Murabbiylar.FindAsync(id);
            if (murabbiy == null) return NotFound();

            murabbiy.Faol = !murabbiy.Faol;
            await _context.SaveChangesAsync();

            return Json(new { success = true, active = murabbiy.Faol });
        }
    }
}