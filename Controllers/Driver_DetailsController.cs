using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cab_Project.Data;
using Cab_Project.Models;

namespace Cab_Project.Controllers
{
    [Authorize(Policy = Drivers.Policy)]
    public class Driver_DetailsController : Controller
    {
        private readonly Cab_ProjectContext _context;

        public Driver_DetailsController(Cab_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() =>
            View(await _context.Driver_Details.Where(d => d.email == User.Identity!.Name).ToListAsync());

        public async Task<IActionResult> Details(int? id)
        {
            var driver = await FindOwn(id);
            return driver == null ? NotFound() : View(driver);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var driver = await FindOwn(id);
            return driver == null ? NotFound() : View(driver);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string driver_location)
        {
            var driver = await FindOwn(id);
            if (driver == null) return NotFound();
            if (!ModelState.IsValid) return View(driver);

            driver.Driver_location = driver_location;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private Task<Driver_Details?> FindOwn(int? id) =>
            _context.Driver_Details.FirstOrDefaultAsync(d => d.DriverId == id && d.email == User.Identity!.Name);
    }
}
