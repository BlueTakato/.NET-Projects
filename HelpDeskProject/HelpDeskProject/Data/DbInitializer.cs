using Microsoft.AspNetCore.Identity;

namespace HelpDeskProject.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            string emailAdmin = "Admin@test.com";
            if (await userManager.FindByEmailAsync(emailAdmin) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            string emailUser = "User@test.com";
            if (await userManager.FindByEmailAsync(emailUser) == null)
            {
                var normalUser = new ApplicationUser
                {
                    UserName = emailUser,
                    Email = emailUser,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(normalUser, "User123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(normalUser, "User");
                }
            }
        }
    }
}
