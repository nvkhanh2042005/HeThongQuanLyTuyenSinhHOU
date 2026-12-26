using Microsoft.AspNetCore.Identity;

namespace TuyenSinhOnline.Data
{
    public static class AppRoles
    {
        public const string Candidate = "Candidate";
        public const string Staff = "Staff";
    }

    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            foreach (var role in new[] { AppRoles.Candidate, AppRoles.Staff })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            const string email = "canbo@tuyensinh.edu.vn";
            const string password = "CanBo@123";

            var staff = await userManager.FindByEmailAsync(email);
            if (staff == null)
            {
                staff = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(staff, password);
                if (!result.Succeeded)
                    throw new Exception("Không tạo được tài khoản cán bộ: "
                        + string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(staff, AppRoles.Staff))
                await userManager.AddToRoleAsync(staff, AppRoles.Staff);
        }
    }
}
