using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cab_Project.Data;
using Cab_Project.Models;

namespace Cab_Project.Controllers
{
    [Authorize]
    public class PassengersController : Controller
    {
        private readonly Cab_ProjectContext _context;

        public PassengersController(Cab_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var all = Drivers.IsDriver(User);
            return View(await _context.Passengers.Where(p => all || p.email == User.Identity!.Name).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var ride = await _context.Passengers.FindAsync(id ?? 0);
            if (ride == null || (ride.email != User.Identity!.Name && !Drivers.IsDriver(User))) return NotFound();
            return View(ride);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, string pickup, string drop)
        {
            var price = await PriceFor(pickup, drop);
            if (price == null) ModelState.AddModelError("", "Choose two different locations.");
            if (!ModelState.IsValid) return View();

            _context.Add(new Passengers { name = name, email = User.Identity!.Name!, pickup = pickup, drop = drop, price = price!.Value });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = Drivers.Policy)]
        public async Task<IActionResult> Accept(int? id)
        {
            var ride = await _context.Passengers.FindAsync(id ?? 0);
            return ride == null ? NotFound() : View(ride);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = Drivers.Policy)]
        public async Task<IActionResult> Accept(int id)
        {
            var ride = await _context.Passengers.FindAsync(id);
            var driver = await _context.Driver_Details.FirstOrDefaultAsync(d => d.email == User.Identity!.Name);
            if (ride == null || driver == null) return NotFound();

            driver.Driver_location = ride.drop;
            _context.Rides_Taken.Add(new Rides_Taken
            {
                Customer_name = ride.name, email = driver.email, pickup_location = ride.pickup,
                drop_location = ride.drop, price = ride.price, travel_id = ride.Id
            });
            _context.Rides_Ordered.Add(new Rides_Ordered
            {
                Driver_Name = driver.Driver_Name, email = ride.email, pickup_location = ride.pickup,
                drop_location = ride.drop, price = ride.price
            });
            _context.Passengers.Remove(ride);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            var ride = await FindOwn(id);
            return ride == null ? NotFound() : View(ride);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name, string pickup, string drop)
        {
            var ride = await FindOwn(id);
            if (ride == null) return NotFound();
            var price = await PriceFor(pickup, drop);
            if (price == null) ModelState.AddModelError("", "Choose two different locations.");
            if (!ModelState.IsValid) return View(ride);

            ride.name = name;
            ride.pickup = pickup;
            ride.drop = drop;
            ride.price = price!.Value;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var ride = await FindOwn(id);
            return ride == null ? NotFound() : View(ride);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ride = await FindOwn(id);
            if (ride == null) return NotFound();
            _context.Passengers.Remove(ride);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private Task<Passengers?> FindOwn(int? id) =>
            _context.Passengers.FirstOrDefaultAsync(p => p.Id == id && p.email == User.Identity!.Name);

        private async Task<int?> PriceFor(string pickup, string drop) =>
            (await _context.Distances.FirstOrDefaultAsync(d =>
                (d.location1 == pickup && d.location2 == drop) ||
                (d.location1 == drop && d.location2 == pickup)))?.price;
    }
}
