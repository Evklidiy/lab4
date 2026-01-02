using AutoPartsMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsMVC.Controllers
{
    public class SupplyBatchesController : Controller
    {
        private readonly AutoPartsContext _context;

        public SupplyBatchesController(AutoPartsContext context) => _context = context;

        [ResponseCache(CacheProfileName = "CachingVariant13")]
        public async Task<IActionResult> Index()
        {
            // Здесь была ошибка. Теперь, когда в модели SupplyBatch есть Supplier, это сработает:
            var supplyBatches = await _context.SupplyBatches
                .Include(s => s.Supplier)
                .Take(20)
                .ToListAsync();

            return View(supplyBatches);
        }
    }
}