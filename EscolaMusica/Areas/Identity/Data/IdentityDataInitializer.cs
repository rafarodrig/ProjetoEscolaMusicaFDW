using Microsoft.AspNetCore.Identity;
using EscolaMusica.Models; // Assumindo que seu usuário Identity é ApplicationUser

namespace EscolaMusica.Data
{
    public static class IdentityDataInitializer
    {
        // 🚨 Configurações do Admin (MUDE PARA VALORES REAIS) 🚨
        private const string ADMIN_ROLE = "Admin";
        private const string ADMIN_EMAIL = "admin@escola.com";
        private const string ADMIN_PASSWORD = "Admin@123"; // MUDE ISSO!
        private const string ADMIN_FULLNAME = "Administrador Geral";

        public static async Task SeedData(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. GARANTIR QUE A ROLE "Admin" EXISTE
            await EnsureRoleExists(roleManager, ADMIN_ROLE);

            // 2. GARANTIR QUE O USUÁRIO ADMIN EXISTE E ESTÁ NA ROLE
            await EnsureAdminUserExists(userManager, ADMIN_EMAIL, ADMIN_PASSWORD, ADMIN_FULLNAME);
        }

        private static async Task EnsureRoleExists(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        private static async Task EnsureAdminUserExists(UserManager<Usuario> userManager, string email, string password, string fullName)
        {
            var adminUser = await userManager.FindByEmailAsync(email);

            if (adminUser == null)
            {
                // Criar um novo usuário
                adminUser = new Usuario
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    NomeCompleto = fullName, // Propriedade personalizada do seu ApplicationUser
                    CPF = "00000000000" // CPF de exemplo
                };

                var result = await userManager.CreateAsync(adminUser, password);

                if (result.Succeeded)
                {
                    // Atribuir a role Admin ao usuário
                    await userManager.AddToRoleAsync(adminUser, ADMIN_ROLE);
                }
                else
                {
                    // Log de erro, se a criação falhar
                    Console.WriteLine($"Erro ao criar usuário Admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // Se o usuário já existe, apenas garante que ele tenha a role Admin (útil se o role mapping falhar)
                if (!await userManager.IsInRoleAsync(adminUser, ADMIN_ROLE))
                {
                    await userManager.AddToRoleAsync(adminUser, ADMIN_ROLE);
                }
            }
        }
    }
}