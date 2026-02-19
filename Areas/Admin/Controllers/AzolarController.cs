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
    public class AzolarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AzolarController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var azolar = await _context.Azolar
                .Include(a => a.Tarif)
                .OrderByDescending(a => a.YaratilganVaqt)
                .ToListAsync();
            return View(azolar);
        }

        // Create GET
        public async Task<IActionResult> Create()
        {
            ViewBag.Tariflar = await _context.Tariflar.Where(t => t.Faol).ToListAsync();
            return View();
        }

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AzoCreateVM model)
        {
            if (ModelState.IsValid)
            {
                var azo = new Azolar
                {
                    Ism = model.Ism,
                    Familiya = model.Familiya,
                    Telefon = model.Telefon,
                    Email = model.Email,
                    TugilganSana = model.TugilganSana,
                    Jins = model.Jins,
                    Manzil = model.Manzil,
                    TarifId = model.TarifId,
                    AzolikBoshlanganSana = DateTime.Now,
                    FaolAzolik = true
                };

                // Tarif ma'lumotlarini olish
                var tarif = await _context.Tariflar.FindAsync(model.TarifId);
                if (tarif != null)
                {
                    azo.AzolikTugashSana = DateTime.Now.AddDays(tarif.Muddat);
                }

                // Rasm yuklash
                if (model.RasmFile != null)
                {
                    azo.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "azolar", _environment);
                }

                _context.Azolar.Add(azo);
                await _context.SaveChangesAsync();

                // A'zolik tarixini qo'shish
                var tarix = new AzolikTarixi
                {
                    AzoId = azo.Id,
                    TarifId = tarif!.Id,
                    TolanganSumma = tarif.Narx,
                    BoshlanishSana = azo.AzolikBoshlanganSana,
                    TugashSana = azo.AzolikTugashSana ?? DateTime.Now.AddDays(tarif.Muddat),
                    TolovTuri = "Naqd"
                };
                _context.AzolikTarixi.Add(tarix);
                await _context.SaveChangesAsync();

                TempData["Success"] = "A'zo muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Tariflar = await _context.Tariflar.Where(t => t.Faol).ToListAsync();
            return View(model);
        }

        // Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var azo = await _context.Azolar.FindAsync(id);
            if (azo == null)
            {
                return NotFound();
            }

            // Rasmni o'chirish
            if (!string.IsNullOrEmpty(azo.Rasm))
            {
                FileUploadHelper.DeleteImage(azo.Rasm, "azolar", _environment);
            }

            _context.Azolar.Remove(azo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "A'zo o'chirildi!";
            return RedirectToAction(nameof(Index));
        }

        // Toggle Active
        [HttpPost]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var azo = await _context.Azolar.FindAsync(id);
            if (azo == null)
            {
                return NotFound();
            }

            azo.FaolAzolik = !azo.FaolAzolik;
            await _context.SaveChangesAsync();

            return Json(new { success = true, active = azo.FaolAzolik });
        }
    }
}
