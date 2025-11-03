using LojaVirtual.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// >>> USE um caminho absoluto para SEMPRE usar o mesmo .db
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "sistemavendas.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}")
           .EnableSensitiveDataLogging()           // opcional (dev)
           .LogTo(Console.WriteLine, LogLevel.Information)); // opcional (dev)

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
