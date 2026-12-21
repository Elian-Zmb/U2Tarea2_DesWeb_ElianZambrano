using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindWeb.Services;

var builder = WebApplication.CreateBuilder(args);


// MVC
builder.Services.AddControllersWithViews();

// Database First: DbContext generado desde Northwind
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("NorthwindConnection")
    )
);

// Identity: usuarios y roles sobre la misma base Northwind
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(builder.Configuration
        .GetConnectionString("NorthwindIdentity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationIdentityContext>();

builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        options.ClientId = builder.Configuration["Authentication:Google:ClientId"]
            ?? throw new InvalidOperationException("Falta Authentication:Google:ClientId en la configuración.");
        options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]
            ?? throw new InvalidOperationException("Falta Authentication:Google:ClientSecret en la configuración.");
    });

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<IEmailTemplateRenderer, EmailTemplateRenderer>();
builder.Services.AddScoped<IOrderNotificationService, OrderNotificationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await NorthwindWeb.Security.IdentitySeed.RunAsync(
        app.Services, app.Configuration);
}

// Configurar la canalización de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // El valor predeterminado de HSTS es de 30 días. Ajustar según el entorno de producción.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
