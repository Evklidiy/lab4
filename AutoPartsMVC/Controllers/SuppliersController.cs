using AutoPartsMVC.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsMVC.Controllers
{
    public class SuppliersController : Controller
    {
        private readonly AutoPartsContext _context;

        public SuppliersController(AutoPartsContext context) => _context = context;

        [ResponseCache(CacheProfileName = "CachingVariant13")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Suppliers.Take(20).ToListAsync());
        }
    }
}