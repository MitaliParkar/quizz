
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Quiz.Models;

namespace Quiz.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var ctx = scope.ServiceProvider.GetRequiredService<QuizDbContext>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await ctx.Database.MigrateAsync();

        
            if (!await roles.RoleExistsAsync("Admin"))
                await roles.CreateAsync(new IdentityRole("Admin"));
            if (!await roles.RoleExistsAsync("User"))
                await roles.CreateAsync(new IdentityRole("User"));

           
            var adminEmail = "admin@quiz.local";
            var admin = await users.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new AppUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
                await users.CreateAsync(admin, "Admin@123"); 
                await users.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}