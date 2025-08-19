namespace WarehouseApp.Controllers
{
    using global::WarehouseApp.Models;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class UnitController : Controller
    {
        private readonly WarehouseDbContext _context;

        public UnitController(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var units = await _context.Units.ToListAsync();
            return View(units);
        }

        public IActionResult Create()
        {
            return View(new Unit());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Unit unit)
        {
            if (ModelState.IsValid)
            {
                if (_context.Units.Any(u => u.Name == unit.Name))
                {
                    ModelState.AddModelError("Name", "Такая единица уже существует.");
                    return View(unit);
                }

                _context.Units.Add(unit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(unit);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null)
                return NotFound();
            return View(unit);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Unit unit)
        {
            if (ModelState.IsValid)
            {
                if (_context.Units.Any(u => u.Name == unit.Name && u.Id != unit.Id))
                {
                    ModelState.AddModelError("Name", "Такая единица уже существует.");
                    return View(unit);
                }

                _context.Units.Update(unit);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(unit);
        }

        public async Task<IActionResult> Archive(int id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null)
                return NotFound();

            unit.IsArchived = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
