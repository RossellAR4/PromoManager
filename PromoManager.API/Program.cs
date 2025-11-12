using PromoManager.Application.Services;
using PromoManager.Domain.Repositories;
using PromoManager.Infrastructure.InMemory;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// DI - DIP: registramos las abstracciones (interfaces) con la implementacion in-memory.
builder.Services.AddSingleton<IReadCouponRepository, InMemoryCouponRepository>();
builder.Services.AddSingleton<IWriteCouponRepository, InMemoryCouponRepository>();

// AppService
builder.Services.AddScoped<CouponAppService>();

var app = builder.Build();

app.MapControllers();

app.Run();
