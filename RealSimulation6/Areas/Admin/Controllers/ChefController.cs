using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using RealSimulation6.DAL;
using RealSimulation6.Models;
using RealSimulation6.Utilities.Enums;
using RealSimulation6.Utilities.Extentions;
using RealSimulation6.ViewModels.Chef;
using static System.Net.Mime.MediaTypeNames;

namespace RealSimulation6.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    public class ChefController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IWebHostEnvironment _env;

        public ChefController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Chef> chefs = await _context.Chefs.ToListAsync();
            return View(chefs);
        }









        


        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateVM createVM)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }

            if(!createVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError("Photo", "Type ERROR");
                return View();
            }

            if (!createVM.Photo.ValidateSize(3, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Size ERROR");
                return View();
            }




            Chef chef = new Chef
            {
                Name= createVM.Name,
                Description= createVM.Description,
                Status= createVM.Status,
                Image=await createVM.Photo.CreateFile(_env.WebRootPath, "assets", "images")
            };

            await _context.Chefs.AddAsync(chef);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(c=>c.Id==id);

            if (chef == null) return NotFound();
            return View(chef);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(c => c.Id == id);

            if (chef == null) return NotFound();

            chef.Image.DeleteFile(_env.WebRootPath, "assets", "images");

            _context.Chefs.Remove(chef);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Update(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(c => c.Id == id);

            if (chef == null) return NotFound();

            UpdateVM updateVM = new UpdateVM
            {
                Name = chef.Name,
                Description = chef.Description,
                Status = chef.Status,
                Image = chef.Image,
            };
            return View(updateVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null || id < 1) return BadRequest();

            Chef chef = await _context.Chefs.FirstOrDefaultAsync(c => c.Id == id);

            if (chef == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(updateVM);
            }

            if(updateVM.Photo !=null)
            {
                if (!updateVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError("Photo", "Type ERROR");
                    return View();
                }

                if (!updateVM.Photo.ValidateSize(3, FileSize.MB))
                {
                    ModelState.AddModelError("Photo", "Size ERROR");
                    return View();
                }

                chef.Image.DeleteFile(_env.WebRootPath, "assets", "images");
                chef.Image = await updateVM.Photo.CreateFile(_env.WebRootPath, "assets", "images");

            }

            chef.Name = updateVM.Name;
            chef.Description = updateVM.Description;
            chef.Status = updateVM.Status;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
