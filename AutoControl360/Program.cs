using AutoControl360.Business.Services;
using AutoControl360.Data;
using AutoControl360.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Capa de presentación: MVC
builder.Services.AddControllersWithViews();

// Capa de datos: conexión y repositorios (ADO.NET)
builder.Services.AddSingleton<ConexionBD>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<ITipoMantenimientoRepository, TipoMantenimientoRepository>();
builder.Services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();

// Capa de negocio: servicios
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
