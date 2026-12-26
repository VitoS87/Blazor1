using AutoDealership.Api.Data;
using AutoDealership.Api.GraphQL;
using AutoDealership.Api.Services;
using ChilliCream.Nitro.App;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// ВСЁ, ЧТО РЕГИСТРИРУЕТСЯ В builder.Services — ТОЛЬКО ЗДЕСЬ
// ============================================================

builder.Services.AddControllersWithViews();

// CORS для Blazor-клиента
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy => policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod());
});

// SQLite
var dbPath = System.IO.Path.Combine(builder.Environment.ContentRootPath, "AutoDealership.db");
builder.Services.AddDbContextFactory<AppDbContext>(o =>
    o.UseSqlite($"Data Source={dbPath}"));

builder.Services.AddScoped<ICarCatalogService, CarCatalogService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .ModifyRequestOptions(options => options.IncludeExceptionDetails = true);

// ============================================================
// Build() — граница между регистрацией и middleware
// ============================================================

var app = builder.Build();

// ============================================================
// ВСЁ, ЧТО НАЧИНАЕТСЯ С app. — ТОЛЬКО ЗДЕСЬ
// ============================================================

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();

    db.Database.EnsureCreated();
    DbInitializer.Seed(db);
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors("BlazorClient");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapGraphQL("/graphql").WithOptions(o =>
{
    o.Tool.Enable = true;
    o.Tool.ServeMode = ServeMode.Embedded;
});

app.Run();