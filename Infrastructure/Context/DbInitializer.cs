using System;
using System.Threading.Tasks;
using Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context
{
    public static class DbInitializer
    {
        public static readonly string[] Roles = { "Admin", "Doctor","DepartmentManager" };

        /// <summary>
        /// Applies pending migrations, seeds the Admin/Doctor/Patient roles,
        /// and creates a default admin account if one doesn't exist yet.
        /// Call this once at startup, e.g. from Program.cs:
        ///
        ///   using (var scope = app.Services.CreateScope())
        ///   {
        ///       await DbInitializer.SeedAsync(scope.ServiceProvider);
        ///   }
        /// </summary>
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await SeedAdminUserAsync(userManager);
        }

        private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
        {
            const string adminEmail = "admin@hospitalsystem.local";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is not null)
            {
                return;
            }

            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true
            };

            // ASSUMPTION / TODO: this is a placeholder password purely so the
            // seeded account satisfies Identity's default password rules.
            // Move it to configuration/user-secrets and change it before any
            // real deployment.
            var result = await userManager.CreateAsync(adminUser, "Admin@12345");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
