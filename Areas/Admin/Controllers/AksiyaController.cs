// ============================================
// Areas/Admin/Controllers/AksiyaController.cs - TO'G'RI
// ============================================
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
    public class AksiyaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AksiyaController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var aksiyalar = await _context.Aksiya
                .OrderByDescending(a => a.YaratilganVaqt)
                .ToListAsync();
            return View(aksiyalar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AksiyaCreateVM model)
        {
            if (ModelState.IsValid)
            {
                var aksiya = new Aksiya
                {
                    Nomi = model.Nomi,
                    Tavsif = model.Tavsif,
                    FoizChegirma = model.FoizChegirma, // ← TO'G'RI!
                    BoshlanishSana = model.BoshlanishSana,
                    TugashSana = model.TugashSana
                };

                if (model.RasmFile != null)
                {
                    aksiya.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "aksiya", _environment);
                }

                _context.Aksiya.Add(aksiya);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Aksiya muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var aksiya = await _context.Aksiya.FindAsync(id);
            if (aksiya == null) return NotFound();

            var model = new AksiyaEditVM
            {
                Id = aksiya.Id,
                Nomi = aksiya.Nomi,
                Tavsif = aksiya.Tavsif,
                FoizChegirma = aksiya.FoizChegirma, // ← TO'G'RI!
                BoshlanishSana = aksiya.BoshlanishSana,
                TugashSana = aksiya.TugashSana,
                MavjudRasm = aksiya.Rasm, // ← TO'G'RI!
                Faol = aksiya.Faol
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AksiyaEditVM model)
        {
            if (ModelState.IsValid)
            {
                var aksiya = await _context.Aksiya.FindAsync(model.Id);
                if (aksiya == null) return NotFound();

                aksiya.Nomi = model.Nomi;
                aksiya.Tavsif = model.Tavsif;
                aksiya.FoizChegirma = model.FoizChegirma; // ← TO'G'RI!
                aksiya.BoshlanishSana = model.BoshlanishSana;
                aksiya.TugashSana = model.TugashSana;
                aksiya.Faol = model.Faol;

                if (model.RasmFile != null)
                {
                    if (!string.IsNullOrEmpty(aksiya.Rasm))
                    {
                        FileUploadHelper.DeleteImage(aksiya.Rasm, "aksiya", _environment);
                    }
                    aksiya.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "aksiya", _environment);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Aksiya tahrirlandi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var aksiya = await _context.Aksiya.FindAsync(id);
            if (aksiya == null) return NotFound();

            if (!string.IsNullOrEmpty(aksiya.Rasm))
            {
                FileUploadHelper.DeleteImage(aksiya.Rasm, "aksiya", _environment);
            }

            _context.Aksiya.Remove(aksiya);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Aksiya o'chirildi!";
            return RedirectToAction(nameof(Index));
        }
    }
}