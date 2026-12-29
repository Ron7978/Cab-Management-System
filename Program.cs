using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Cab_Project.Data;
using Cab_Project.Areas.Identity.Data;

namespace Cab_Project
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var databaseUrl = builder.Configuration["DATABASE_URL"]
                ?? throw new InvalidOperationException("DATABASE_URL is not set.");

            builder.Services.AddDbContext<Cab_ProjectContext>(options =>
                options.UseNpgsql(ToConnectionString(databaseUrl)));

            builder.Services.AddDefaultIdentity<Cab_ProjectUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<Cab_ProjectContext>();

            // Keep login cookies valid after the server restarts.
            builder.Services.AddDataProtection().PersistKeysToDbContext<Cab_ProjectContext>();

            builder.Services.AddAuthorization(options =>
                options.AddPolicy(Drivers.Policy, p => p.RequireAssertion(c => Drivers.IsDriver(c.User))));

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            await Seed.RunAsync(app.Services, app.Configuration["DRIVER_PASSWORD"]);

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();

            app.Run();
        }

        // Render supplies postgresql://user:password@host:port/database
        private static string ToConnectionString(string url)
        {
            if (!url.StartsWith("postgres")) return url;
            var uri = new Uri(url);
            var user = uri.UserInfo.Split(':', 2);
            return new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Username = Uri.UnescapeDataString(user[0]),
                Password = Uri.UnescapeDataString(user[1]),
                Database = uri.AbsolutePath.TrimStart('/')
            }.ConnectionString;
        }
    }
}
