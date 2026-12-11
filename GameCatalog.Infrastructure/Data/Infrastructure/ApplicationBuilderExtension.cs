using GameCatalog.Infrastructure.Data.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalog.Infrastructure.Data.Infrastructure
{
    public static class ApplicationBuilderExtension
    {
        public static async Task<IApplicationBuilder> PrepareDatabase(this IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.CreateScope();
            var services = serviceScope.ServiceProvider;
            var data = services.GetRequiredService<ApplicationDbContext>();
            data.Database.EnsureCreated();

            await RoleSeeder(services);
            await SeedAdministrator(services);

            SeedGenres(data);
            SeedPlatforms(data);

            return app;
        }

        private static async Task RoleSeeder(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            string[] roleNames = { "Administrator"};
            IdentityResult roleResult;
            foreach (var role in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(role);
                if ((!roleExist))
                {
                    roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
        private static async Task SeedAdministrator(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            if (await userManager.FindByNameAsync("admin") == null)
            {
                IdentityUser user = new IdentityUser();
                user.UserName = "admin@admin.com";
                user.Email = "admin@admin.com";
                user.PhoneNumber = "0888888888";

                var result = await userManager.CreateAsync(user, "Admin123456");

                if (result.Succeeded)
                {
                    userManager.AddToRoleAsync(user, "Administrator").Wait();
                }
            }
        }
        private static void SeedGenres(ApplicationDbContext dataGenre)
        {
            if (dataGenre.Genres.Any())
            {
                return;
            }
            dataGenre.Genres.AddRange(new[]
            {
                new Genre {Name="RPG"},
                new Genre {Name="Strategy"},
                new Genre {Name="Action"},
                new Genre {Name="Simulation"},
                new Genre {Name="Sports"},
                new Genre {Name="Indie"},
                new Genre {Name="Puzzle"},
                new Genre {Name="Horror"},
                new Genre {Name="Other"}
            });
            dataGenre.SaveChanges();
        }
        private static void SeedPlatforms(ApplicationDbContext dataPlatform)
        {
            if (dataPlatform.Platforms.Any())
            {
                return;
            }
            dataPlatform.Platforms.AddRange(new[]
            {
                new Platform {Name="PC"},
                new Platform {Name="PlayStation"},
                new Platform {Name="Xbox"},
                new Platform {Name="Switch"},
                new Platform {Name="Mobile"}
            });
            dataPlatform.SaveChanges();
        }
    }
}
