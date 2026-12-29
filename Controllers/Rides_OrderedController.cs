using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cab_Project.Data;
using Cab_Project.Models;

namespace Cab_Project.Controllers
{
    [Authorize]
    public class Rides_OrderedController : Controller
    {
        private readonly Cab_ProjectContext _context;

        public Rides_OrderedController(Cab_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() =>
            View(await _context.Rides_Ordered.Where(r => r.email == User.Identity!.Name).ToListAsync());
    }
}
