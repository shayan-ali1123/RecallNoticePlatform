using Microsoft.AspNetCore.Identity;

namespace RecallNoticePlatform.Data
{
    // Creates the roles and two demo accounts when the application starts.
    public static class RoleSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            // Create each role if it does not already exist
            foreach (var role in new[] { AppRoles.Employee, AppRoles.Customer })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserInRoleAsync(userManager, "employee@test.com", "Test123!", AppRoles.Employee);
            await EnsureUserInRoleAsync(userManager, "customer@test.com", "Test123!", AppRoles.Customer);
            await EnsureUserInRoleAsync(userManager, "customer2@test.com", "Test123!", AppRoles.Customer);
        }

        // Creates the user if missing, then makes sure the user has the given role
        private static async Task EnsureUserInRoleAsync(
            UserManager<IdentityUser> userManager, string email, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
