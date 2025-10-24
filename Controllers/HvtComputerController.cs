using ktraweb3.Data;
using ktraweb3.Models;
using Microsoft.AspNetCore.Mvc;

namespace hvt_msv_de01.Controllers
{
    public class HvtComputerController : Controller
    {
        private readonly HvtContext _context;

        public HvtComputerController(HvtContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var list = _context.HvtComputers.ToList();
            return View(list);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(HvtComputer hv)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hv);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(hv);
        }

        public IActionResult Edit(int id)
        {
            var hv = _context.HvtComputers.Find(id);
            if (hv == null) return NotFound();
            return View(hv);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(HvtComputer hv, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", file.FileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                hv.HvtComImage = file.FileName; // cập nhật ảnh mới
            }

            if (ModelState.IsValid)
            {
                _context.Update(hv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(hv);
        }


        public IActionResult Delete(int id)
        {
            var hv = _context.HvtComputers.Find(id);
            if (hv == null) return NotFound();
            return View(hv);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var hv = _context.HvtComputers.Find(id);
            if (hv != null)
            {
                _context.Remove(hv);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var hv = _context.HvtComputers.Find(id);
            if (hv == null) return NotFound();
            return View(hv);
        }
    }
}
