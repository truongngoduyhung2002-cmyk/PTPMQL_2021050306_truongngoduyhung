using Microsoft.AspNetCore.Identity;
using PTPMQL_truongnoduyhung_2021050306.Security;

namespace PTPMQL_truongnoduyhung_2021050306.Data;

public static class ApplicationDbInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        ILogger logger)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in ApplicationRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSucceeded(result, $"Không thể tạo role {role}.");
            }
        }

        var userName = configuration["BootstrapAdmin:UserName"];
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Chưa cấu hình BootstrapAdmin. Hãy dùng User Secrets hoặc environment variables để khởi tạo quản trị viên.");
            return;
        }

        var admin = await userManager.FindByNameAsync(userName);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = userName, Email = email, EmailConfirmed = true };
            var createResult = await userManager.CreateAsync(admin, password);
            EnsureSucceeded(createResult, "Không thể tạo tài khoản quản trị bootstrap.");
        }
        else if (!await userManager.IsInRoleAsync(admin, ApplicationRoles.Admin))
        {
            throw new InvalidOperationException(
                $"Tài khoản bootstrap '{userName}' đã tồn tại nhưng chưa có role Admin. Không tự động nâng quyền tài khoản hiện hữu.");
        }

        if (!await userManager.IsInRoleAsync(admin, ApplicationRoles.Admin))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, ApplicationRoles.Admin);
            EnsureSucceeded(roleResult, "Không thể gán role Admin cho tài khoản bootstrap.");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"{message} {errors}");
        }
    }
}
