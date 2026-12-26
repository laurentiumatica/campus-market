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
            // fiecare grup de date verifica separat daca exista deja in bd

            // hasher-ul e declarat aici ca sa poata fi folosit pentru toti utilizatorii
            var hasher = new PasswordHasher<ApplicationUser>();
            
            if (!context.Roles.Any())
            {
                // crearea celor 3 roluri in tabelul AspNetRoles
                context.Roles.AddRange(
                    new IdentityRole
                    {
                        Id = "7ebaf48d-8023-4d2e-84c0-f32838921b90", Name = "Admin", NormalizedName = "ADMIN"
                    },
                    new IdentityRole
                    {
                        Id = "7ebaf48d-8023-4d2e-84c0-f32838921b91", Name = "Seller", NormalizedName = "SELLER"
                    },
                    new IdentityRole
                    {
                        Id = "7ebaf48d-8023-4d2e-84c0-f32838921b92", Name = "User", NormalizedName = "USER"
                    }
                );
                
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

                context.UserRoles.Add(
                    new IdentityUserRole<string>
                    {
                        RoleId = "7ebaf48d-8023-4d2e-84c0-f32838921b90",
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa0"
                    }
                );
            }

            // verificam dupa id pentru ca in bd poate exista deja admin-ul sau alti utilizatori
            if (!context.Users.Any(u => u.Id == "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"))
            {
                context.Users.Add(
                    new ApplicationUser
                    {
                        Id = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1",
                        FirstName = "Andrei",
                        LastName = "Popescu",
                        IsActive = true,
                        UserName = "seller@test.com",
                        NormalizedUserName = "SELLER@TEST.COM",
                        Email = "seller@test.com",
                        NormalizedEmail = "SELLER@TEST.COM",
                        EmailConfirmed = true,
                        PasswordHash = hasher.HashPassword(null!, "Seller1!")
                    }
                );
                
                context.UserRoles.Add(
                    new IdentityUserRole<string>
                    {
                        RoleId = "7ebaf48d-8023-4d2e-84c0-f32838921b91",
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    }
                );
            }
            
            if (!context.Users.Any(u => u.Id == "6beaa8d9-4eb7-415d-aef6-2ca95b422fa2"))
            {
                context.Users.Add(
                    new ApplicationUser
                    {
                        Id = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa2",
                        FirstName = "Maria",
                        LastName = "Ionescu",
                        IsActive = true,
                        UserName = "user@test.com",
                        NormalizedUserName = "USER@TEST.COM",
                        Email = "user@test.com",
                        NormalizedEmail = "USER@TEST.COM",
                        EmailConfirmed = true,
                        PasswordHash = hasher.HashPassword(null!, "User1!")
                    }
                );
                
                context.UserRoles.Add(
                    new IdentityUserRole<string>
                    {
                        RoleId = "7ebaf48d-8023-4d2e-84c0-f32838921b92",
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa2"
                    }
                );
            }
            
            //if (!context.Categories.Any())
            //{
            //    context.Categories.AddRange(
            //        new Category { Name = "Manuale"},
            //        new Category { Name = "Electronice"},
            //        new Category { Name = "Rechizite"}
            //    );

            // verificam individual fiecare denumire inainte de a o adauga,
            // in cazul in care bd ul contine deja categorii
            foreach(var name in new[] { "Manuale", "Electronice", "Rechizite"})
            {
                if(!context.Categories.Any(c => c.Name == name))
                {
                    context.Categories.Add(new Category { Name = name });
                }

                context.SaveChanges();
                // salvam ca sa avem la listings categoriile deja in bd
                
            }
            

            if (!context.Listings.Any())
            {
                var manuale = context.Categories.First(c => c.Name == "Manuale");
                var electronice = context.Categories.First(c => c.Name == "Electronice");
                var rechizite = context.Categories.First(c => c.Name == "Rechizite");

                context.Listings.AddRange(
                    new Listing
                    {
                        Title = "Manual Analiză Matematică, anul I",
                        Description = "Manual folosit la cursul de Analiză din anul I. Câteva sublinieri cu creionul, fără pagini lipsă.",
                        ImageUrl = "/images/seed/manual-analiza.jpg",
                        Price = 45m,
                        Stock = 1,
                        Condition = ProductCondition.Folosit,
                        ApprovalStatus = ListingApprovalStatus.Aprobat,
                        Category = manuale,
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    },
                    new Listing
                    {
                        Title = "Culegere de probleme Algebră Liniară",
                        Description = "Culegere cu probleme rezolvate și propuse, utilă pentru seminar și examen. Arată ca nouă.",
                        ImageUrl = "/images/seed/culegere-algebra.jpg",
                        Price = 30m,
                        Stock = 2,
                        Condition = ProductCondition.CaNou,
                        ApprovalStatus = ListingApprovalStatus.Aprobat,
                        Category = manuale,
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    },
                    new Listing
                    {
                        Title = "Calculator științific Casio fx-83GT X",
                        Description = "Calculator științific acceptat la examene. Funcționează perfect, are capac de protecție.",
                        ImageUrl = "/images/seed/calculator-casio.jpg",
                        Price = 80m,
                        Stock = 1,
                        Condition = ProductCondition.CaNou,
                        ApprovalStatus = ListingApprovalStatus.Aprobat,
                        Category = electronice,
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    },
                    new Listing
                    {
                        Title = "Căști cu fir pentru laptop",
                        Description = "Căști cu microfon, bune pentru cursuri online și laboratoare. Sigilate, nefolosite.",
                        ImageUrl = "/images/seed/casti-laptop.jpg",
                        Price = 50m,
                        Stock = 3,
                        Condition = ProductCondition.Nou,
                        ApprovalStatus = ListingApprovalStatus.Aprobat,
                        Category = electronice,
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    },
                    new Listing
                    {
                        Title = "Set caiete studențești A4 (5 buc.)",
                        Description = "Set de 5 caiete A4 cu matematică, 80 de file fiecare. Noi, nedesfăcute.",
                        ImageUrl = "/images/seed/caiete-a4.jpg",
                        Price = 25m,
                        Stock = 10,
                        Condition = ProductCondition.Nou,
                        ApprovalStatus = ListingApprovalStatus.Aprobat,
                        Category = rechizite,
                        UserId = "6beaa8d9-4eb7-415d-aef6-2ca95b422fa1"
                    }
                );
            }

            // salvam tot
            context.SaveChanges();
        }
    }
}
