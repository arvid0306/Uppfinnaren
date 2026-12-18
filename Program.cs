using Microsoft.EntityFrameworkCore;
using Uppfinnaren.Models;

var builder = WebApplication.CreateBuilder(args);

//Anger att när någon ber om IProductRepository så ska ProductRepository anges som repository
builder.Services.AddScoped<IProductRepository, ProductRepository>();
// Add services to the container.
builder.Services.AddControllersWithViews();
//Registrerar AppDbContext och konfigurerar en InMemory-databas med namnet "webshop"
builder.Services.AddDbContext<AppDbContext>( options =>
    options.UseInMemoryDatabase("webshop")
);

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
