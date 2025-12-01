using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EscolaMusica.Data;
using EscolaMusica.Models;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EscolaMusicaContextConnection") ?? throw new InvalidOperationException("Connection string 'EscolaMusicaContextConnection' not found.");

builder.Services.AddDbContext<EscolaMusicaContext>(options =>
options.UseSqlServer(connectionString));

builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<EscolaMusicaContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
   
    options.AccessDeniedPath = "/Error/403";
});
// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();

var app = builder.Build();


// ------------------------------------------------------------
// CRIAR ROLES AUTOMATICAMENTE QUANDO APLICATIVO INICIA
// ------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    await CriarRoles(serviceProvider);
}

async Task CriarRoles(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Aluno", "Professor" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Chama o método estático de Seeding
        await SeedData.InitializeAsync(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocorreu um erro ao popular o banco de dados.");
    }
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var serviceProvider = scope.ServiceProvider;

    try
    {
        // Chama o método para criar a Role e o Usuário Admin
        await IdentityDataInitializer.SeedData(serviceProvider);
        Console.WriteLine("Usuário Admin e Role criados com sucesso.");
    }
    catch (Exception ex)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Um erro ocorreu ao inicializar os dados Identity.");
    }
}
// ------------------------------------------------------------
//  HTTP request pipeline
// ------------------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseStatusCodePagesWithReExecute("/Error/{0}");


app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
