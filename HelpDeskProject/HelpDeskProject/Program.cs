using HelpDeskProject.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Connection string configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Set to true if you want to require email confirmation
    options.Password.RequireDigit = false; // Set to true if you want to require at least one digit in the password
    options.Password.RequireLowercase = false; // Set to true if you want to require at least one lowercase letter in the password
    options.Password.RequiredLength = 6; // Set the minimum required length for passwords
    options.Password.RequireUppercase = false; // Set to true if you want to require at least one uppercase letter in the password
    options.Password.RequireNonAlphanumeric = false; // Set to true if you want to require at least one non-alphanumeric character in the password
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

// Habilitar paginas de razor para la autenticacion
builder.Services.AddRazorPages();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Autenticar antes de autorizar a los usuarios

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages(); // Mapear las paginas de razor para la autenticacion

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        await DbInitializer.Initialize(services);
    }
    catch (Exception ex)
    {

        throw;
    }
}

app.Run();