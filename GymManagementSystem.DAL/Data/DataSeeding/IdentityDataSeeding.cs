using GymManagementSystem.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager,
                                     UserManager<ApplicationUser> userManager,
                                     ILogger logger,
                                     CancellationToken ct = default) 
        {
            try
            {
                bool hasRoles = await roleManager.Roles.AnyAsync(ct);
                bool hasUsers = await userManager.Users.AnyAsync(ct);
                if (hasRoles && hasUsers)
                    return;
                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>
                    {
                        new IdentityRole { Name = "SuperAdmin" },
                        new IdentityRole { Name = "Admin" }
                    };
                    foreach (var roleName in roles.Select(r => r.Name))
                    {
                        if (! await roleManager.RoleExistsAsync(roleName!)) 
                        {
                            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName!));
                            if (!roleResult.Succeeded)
                            {
                                logger.LogError($"Failed to create role '{roleName}': {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                            }
                        }
                    }
                }
                if (!hasUsers)
                {
                    var superAdminUser = new ApplicationUser
                    {
                        FirstName = "Abdulla",
                        LastName = "Fouad",
                        UserName = "AbdullaFouad",
                        PhoneNumber = "1234567890",
                        Email = "Abdulla@admin.com"
                    };

                    var superAdminResult = await userManager.CreateAsync(superAdminUser, "P@ssw0rd");
                    if (superAdminResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                    }
                    else
                    {
                        logger.LogError($"Failed to create SuperAdmin user: {string.Join(", ", superAdminResult.Errors.Select(e => e.Description))}");
                    }

                    var admin = new ApplicationUser
                    {
                        FirstName = "Abdelrahman",
                        LastName = "Fouad",
                        UserName = "AbdelrahmanFouad",
                        PhoneNumber = "0987654321",
                        Email = "Abdelrahman@admin.com"
                    };
                    var adminResult = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (adminResult.Succeeded)
                    {
                        await userManager.AddToRoleAsync(admin, "Admin");
                    }
                    else 
                    {
                        logger.LogError($"Failed to create Admin user: {string.Join(", ", adminResult.Errors.Select(e => e.Description))}"); 
                    }
                    if (superAdminResult.Succeeded && adminResult.Succeeded)
                        logger.LogInformation($"Seeded SuperAdmin {superAdminUser.FirstName} {superAdminUser.LastName} and Admin {admin.FirstName} {admin.LastName} successfully.");

                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding identity data.");
                throw; // Rethrow the exception to ensure it can be handled by the calling code if necessary
            }

        }
    }
}
