using Microsoft.EntityFrameworkCore;
using CorporateEventManagement.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL için DateTime sorununu kökten çözen ayar
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// 1. appsettings.json dosyasından Connection String'i okuyoruz
var connectionString = builder.Configuration.GetConnectionString("PostgreSQLConnection");

// 2. AppDbContext'i PostgreSQL sürücüsüyle uygulamaya kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Yeni hali: JSON serileştiriciye döngüleri göz ardı etmesini söylüyoruz
builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});

builder.Services.AddEndpointsApiExplorer(); // .NET'in endpoint'leri haritalandırması için şart
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting(); // Rotaları çözmek için ekledik
app.UseAuthorization();
app.MapControllers(); //Sadece Controller yönlendirmelerini aktif bırakıyoruz.

app.Run();

