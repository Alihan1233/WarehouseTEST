using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Controllers
{
    public class DocumentReceiptController : Controller
    {
        private readonly WarehouseDbContext _context;

        public DocumentReceiptController(WarehouseDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var receipts = await _context.DocumentReceipts
                .Include(r => r.ReceiptResources)
                .ThenInclude(rr => rr.Resource)
                .Include(r => r.ReceiptResources)
                .ThenInclude(rr => rr.Unit)
                .ToListAsync();

            return View(receipts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Resources = new SelectList(_context.Resources.Where(r => !r.IsArchived), "Id", "Name");
            ViewBag.Units = new SelectList(_context.Units.Where(u => !u.IsArchived), "Id", "Name");

            return View(new DocumentReceipt
            {
                Date = DateTime.Today,
                ReceiptResources = new List<ReceiptResource> { new ReceiptResource() }
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(DocumentReceipt receipt)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Resources = new SelectList(_context.Resources.Where(r => !r.IsArchived), "Id", "Name");
                ViewBag.Units = new SelectList(_context.Units.Where(u => !u.IsArchived), "Id", "Name");
                return View(receipt);
            }

            // Проверка на уникальность номера
            if (_context.DocumentReceipts.Any(r => r.Number == receipt.Number))
            {
                ModelState.AddModelError("Number", "Документ с таким номером уже существует");
                ViewBag.Resources = new SelectList(_context.Resources.Where(r => !r.IsArchived), "Id", "Name");
                ViewBag.Units = new SelectList(_context.Units.Where(u => !u.IsArchived), "Id", "Name");
                return View(receipt);
            }

            _context.DocumentReceipts.Add(receipt);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
