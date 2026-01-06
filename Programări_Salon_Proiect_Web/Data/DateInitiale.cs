using Microsoft.AspNetCore.Identity;

namespace Programări_Salon_Proiect_Web.Data
{
    public static class DateInitiale
    {
        public static async Task InitializeazaAsync(IServiceProvider servicii)
        {
            using var scope = servicii.CreateScope();

            var managerRoluri = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var managerUtilizatori = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roluri = { "Admin", "Client" };

            foreach (var rol in roluri)
            {
                if (!await managerRoluri.RoleExistsAsync(rol))
                {
                    await managerRoluri.CreateAsync(new IdentityRole(rol));
                }
            }

            var emailAdmin = "admin@salon.ro";
            var parolaAdmin = "Admin123!";

            var utilizatorAdmin = await managerUtilizatori.FindByEmailAsync(emailAdmin);

            if (utilizatorAdmin == null)
            {
                utilizatorAdmin = new IdentityUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    EmailConfirmed = true
                };

                var rezultat = await managerUtilizatori.CreateAsync(utilizatorAdmin, parolaAdmin);

                if (rezultat.Succeeded)
                {
                    await managerUtilizatori.AddToRoleAsync(utilizatorAdmin, "Admin");
                }
            }
            else
            {
                if (!await managerUtilizatori.IsInRoleAsync(utilizatorAdmin, "Admin"))
                {
                    await managerUtilizatori.AddToRoleAsync(utilizatorAdmin, "Admin");
                }
            }
        }
    }
}