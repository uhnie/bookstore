using Microsoft.EntityFrameworkCore;
using BookStoreMVP.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=bookstore.db"));

var app = builder.Build();

// Tu dong tao DB va du lieu mau
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    AppDbContext.SeedData(db);
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
