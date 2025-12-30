using GestionVentasTallerSantamaria.Areas.Identity.Data.AccesoDatos;
using GestionVentasTallerSantamaria.Areas.Identity.Data.Interfcae;
using GestionVentasTallerSantamaria.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Globalization;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("GestionVentasTallerSantamariaContextConnection") ?? throw new InvalidOperationException("Connection string 'GestionVentasTallerSantamariaContextConnection' not found.");;


//GLOBALIZACION
builder.Services.AddDbContext<GestionVentasTallerSantamariaContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resource";
});

builder.Services.AddMvc(options =>
{
    options.CacheProfiles.Add("Default", new CacheProfile
    {
        Duration = 6,
        Location = ResponseCacheLocation.Any
    });

    options.CacheProfiles.Add("Never", new CacheProfile
    {
        Duration = 86,
        Location = ResponseCacheLocation.None
    });
})
.AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix);




builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<GestionVentasTallerSantamariaContext>();

// Add services to the container.
builder.Services.AddControllersWithViews();

//Inyección de Dependencias
builder.Services.AddSingleton<VentaSantamariaIDA, VentaSantamariaDA>();


//API
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Taller API",
        Version = "v1",
    });
});
var app = builder.Build();



// API
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Taller API v1");
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//Globalizacion
var cultures = new List<CultureInfo>();
cultures.Add(new CultureInfo("en-US"));
cultures.Add(new CultureInfo("es-PE"));
cultures.Add(new CultureInfo("fr-FR"));
var requestLocations = new RequestLocalizationOptions
{
    SupportedCultures = cultures,
    SupportedUICultures = cultures,
    DefaultRequestCulture = new RequestCulture(culture: "en-US", uiCulture: "en-US")
};
app.UseRequestLocalization(requestLocations);




app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

//API
app.MapControllers();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
