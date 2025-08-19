using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Controllers
{
    public class ResourceController : Controller
    {
        private readonly WarehouseDbContext _context;

        public ResourceController(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var resources = await _context.Resources.ToListAsync();
            return View(resources);
        }

        public IActionResult Create()
        {
            return View(new Resource());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Resource resource)
        {
            if (ModelState.IsValid)
            {
                if (_context.Resources.Any(r => r.Name == resource.Name))
                {
                    ModelState.AddModelError("Name", "Такой ресурс уже существует.");
                    return View(resource);
                }

                _context.Resources.Add(resource);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(resource);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var resource = await _context.Resources.FindAsync(id);
            if (resource == null)
                return NotFound();
            return View(resource);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Resource resource)
        {
            if (ModelState.IsValid)
            {
                if (_context.Resources.Any(r => r.Name == resource.Name && r.Id != resource.Id))
                {
                    ModelState.AddModelError("Name", "Такой ресурс уже существует.");
                    return View(resource);
                }

                _context.Resources.Update(resource);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(resource);
        }

        public async Task<IActionResult> Archive(int id)
        {
            var resource = await _context.Resources.FindAsync(id);
            if (resource == null)
                return NotFound();

            resource.IsArchived = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
