using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Cab_Project.Areas.Identity.Data;
using Cab_Project.Data;
using Cab_Project.Models;

namespace Cab_Project
{
    public static class Seed
    {
        public static async Task RunAsync(IServiceProvider services, string? driverPassword)
        {
            // Without this, a stranger could register a driver's email first.
            if (string.IsNullOrEmpty(driverPassword))
                throw new InvalidOperationException("DRIVER_PASSWORD is not set.");

            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<Cab_ProjectContext>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<Cab_ProjectUser>>();

            await db.Database.EnsureCreatedAsync();

            foreach (var (email, name, location) in Drivers.All)
            {
                if (await users.FindByNameAsync(email) == null)
                {
                    var result = await users.CreateAsync(
                        new Cab_ProjectUser { UserName = email, Email = email, EmailConfirmed = true },
                        driverPassword);
                    if (!result.Succeeded)
                        throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
                }

                if (!await db.Driver_Details.AnyAsync(d => d.email == email))
                    db.Driver_Details.Add(new Driver_Details { email = email, Driver_Name = name, Driver_location = location });
            }

            // Sample distances (km) and fares. Change these to your own values.
            if (!await db.Distances.AnyAsync())
            {
                db.Distances.AddRange(
                    Route("Anna Nagar", "Moggapair", 5, 100),
                    Route("Anna Nagar", "T Nagar", 9, 180),
                    Route("Anna Nagar", "Airport", 18, 350),
                    Route("Moggapair", "T Nagar", 13, 250),
                    Route("Moggapair", "Airport", 19, 380),
                    Route("T Nagar", "Airport", 14, 280));
            }

            await db.SaveChangesAsync();
        }

        private static Distance Route(string a, string b, int km, int price) =>
            new() { location1 = a, location2 = b, distance = km, price = price };
    }
}
