using CampusManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusManagementSystem.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IWebHostEnvironment environment)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Student" })
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole(role));

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        if (environment.IsDevelopment() && !string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, DisplayName = "Жүйе әкімшісі" };
                var created = await userManager.CreateAsync(admin, adminPassword);
                if (created.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        if (!environment.IsDevelopment() || await context.Students.AnyAsync()) return;
        var specialties = new[] { "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Бағдарламалық инженерия", "Киберқауіпсіздік", "Компьютерлік ғылымдар", "Жасанды интеллект", "Data Science" };
        var firstNames = new[] { "Айдана", "Әлихан", "Дана", "Нұрсұлтан", "Мадина", "Санжар", "Аружан", "Диас", "Жансая", "Ернар", "Назерке", "Арман", "Айсұлу", "Мирас", "Іңкәр", "Бекзат", "Кәусар", "Темірлан", "Амина", "Рауан" };
        var lastNames = new[] { "Серік", "Омаров", "Қасымова", "Ахметов", "Төлеген", "Сағындық", "Жұмабек", "Исабаев", "Нұрбек", "Әбілов", "Мұратова", "Есенов", "Жақып", "Сәрсен", "Қалиева", "Баймұрат", "Смайыл", "Кенже", "Амангелді", "Дәулет" };
        for (var i = 0; i < firstNames.Length; i++)
            context.Students.Add(new Student { FirstName = firstNames[i], LastName = lastNames[i], Specialty = specialties[i % specialties.Length], Email = $"student{i + 1}@campus.local", Course = i % 4 + 1 });
        await context.SaveChangesAsync();
    }
}
