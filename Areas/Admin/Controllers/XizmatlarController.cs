using FitnessZal.Helpers;
using FitnessZal.Models;
using FitnessZal.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessZal.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class XizmatlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public XizmatlarController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var xizmatlar = await _context.Xizmatlar.ToListAsync();
            return View(xizmatlar);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(XizmatCreateVM model)
        {
            if (ModelState.IsValid)
            {
                var xizmat = new Xizmatlar
                {
                    Nomi = model.Nomi,
                    Tavsif = model.Tavsif,
                    Narx = model.Narx
                };

                if (model.RasmFile != null)
                {
                    xizmat.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "xizmatlar", _environment);
                }

                _context.Xizmatlar.Add(xizmat);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xizmat muvaffaqiyatli qo'shildi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var xizmat = await _context.Xizmatlar.FindAsync(id);
            if (xizmat == null) return NotFound();

            var model = new XizmatEditVM
            {
                Id = xizmat.Id,
                Nomi = xizmat.Nomi,
                Tavsif = xizmat.Tavsif,
                Narx = xizmat.Narx,
                MavjudRasm = xizmat.Rasm,
                Faol = xizmat.Faol
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(XizmatEditVM model)
        {
            if (ModelState.IsValid)
            {
                var xizmat = await _context.Xizmatlar.FindAsync(model.Id);
                if (xizmat == null) return NotFound();

                xizmat.Nomi = model.Nomi;
                xizmat.Tavsif = model.Tavsif;
                xizmat.Narx = model.Narx;
                xizmat.Faol = model.Faol;

                if (model.RasmFile != null)
                {
                    // Eski rasmni o'chirish
                    if (!string.IsNullOrEmpty(xizmat.Rasm))
                    {
                        FileUploadHelper.DeleteImage(xizmat.Rasm, "xizmatlar", _environment);
                    }
                    xizmat.Rasm = await FileUploadHelper.UploadImageAsync(model.RasmFile, "xizmatlar", _environment);
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Xizmat tahrirlandi!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var xizmat = await _context.Xizmatlar.FindAsync(id);
            if (xizmat == null) return NotFound();

            if (!string.IsNullOrEmpty(xizmat.Rasm))
            {
                FileUploadHelper.DeleteImage(xizmat.Rasm, "xizmatlar", _environment);
            }

            _context.Xizmatlar.Remove(xizmat);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xizmat o'chirildi!";
            return RedirectToAction(nameof(Index));
        }
    }
}