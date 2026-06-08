using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealSimulation6.DAL;
using RealSimulation6.Models;

namespace RealSimulation6.Controllers
{
    public class ChefController : Controller
    {
        public readonly AppDbContext _context;

        public ChefController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Chef> chefs = await _context.Chefs.ToListAsync();
            return View(chefs);
        }
    }
}
