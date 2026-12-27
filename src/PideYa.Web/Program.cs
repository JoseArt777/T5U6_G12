using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Application.Services;
using PideYa.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PideYaDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PideYa")));

builder.Services.AddScoped<IProductoRepository, ProductoRepositoryEf>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepositoryEf>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PideYaDbContext>();
    await DbInitializer.InicializarAsync(db);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pedidos}/{action=MisPedidos}/{id?}")
    .WithStaticAssets();

app.Run();
