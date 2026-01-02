using AutoPartsMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsMVC.Controllers
{
    public class SparePartsController : Controller
    {
        private readonly AutoPartsContext _context;

        public SparePartsController(AutoPartsContext context)
        {
            _context = context;
        }

        // Кэширование на 266 секунд (Вариант 13)
        [ResponseCache(CacheProfileName = "CachingVariant13")]
        public async Task<IActionResult> Index()
        {
            // Берем первые 20
            return View(await _context.SpareParts.Take(20).ToListAsync());
        }
    }
}