using CampusMarket.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusMarket.Models;

public class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            // daca exista cel putin un rol in bd dam return
            // pentru a nu insera rolurile de mai multe ori
            if (context.Roles.Any())
                return;

            // crearea celor 3 roluri in tabelul AspNetRoles
            context.Roles.AddRange(
                new IdentityRole
                {
                    Id = "7ebaf48d-8023-4d2e-84c0-f32838921b90",
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                },
                new IdentityRole
                {
                    Id = "7ebaf48d-8023-4d2e-84c0-f32838921b91",
                    Name = "Seller",
                    NormalizedName = "SELLER"
                },
                new IdentityRole
                {
                    Id = "7ebaf48d-8023-4d2e-84c0-f32838921b92",
                    Name = "User",
                    NormalizedName = "USER"
                }
                );

            // crearea contului implicit de Admin in Asp.Net.Users

            var hasher = new PasswordHasher<ApplicationUser>();

            context.Users.Add(
                new ApplicationUser
                {
                    Id = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa0",
                    FirstName = "Administrator",
                    LastName = "CampusMarket",
                    IsActive = true,
                    UserName = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedEmail = "ADMIN@TEST.COM",
                    EmailConfirmed = true,
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                }
                );

            // asocierea contului de Admin in tabelul AspNetUserRoles
            context.UserRoles.Add(
                new IdentityUserRole<string>
                {
                    RoleId = "7ebaf48d-8023-4d2e-84c0-f32838921b90",
                    UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa0"
                }
                );

            context.SaveChanges();
        }
    }
}
