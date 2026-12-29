using System.Security.Claims;

namespace Cab_Project
{
    public static class Drivers
    {
        public const string Policy = "Driver";

        public static readonly (string Email, string Name, string Location)[] All =
        {
            ("Ravi@gmail.com", "Ravi", "Anna Nagar"),
            ("Jai@gmail.com", "Jai", "T Nagar"),
            ("kunal@gmail.com", "Kunal", "Airport")
        };

        public static bool IsDriver(ClaimsPrincipal user) =>
            All.Any(d => d.Email == user.Identity?.Name);
    }
}
