using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PromoManager.API.Infrastructure;
using PromoManager.Application.Handlers;
using PromoManager.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI registrations
builder.Services.AddSingleton<ICouponRepository, InMemoryCouponRepository>();

// Handlers
builder.Services.AddScoped<CreateCouponCommandHandler>();
builder.Services.AddScoped<GetCouponsQueryHandler>();
builder.Services.AddScoped<GetCouponByCodeQueryHandler>();
builder.Services.AddScoped<DeactivateCouponCommandHandler>();
builder.Services.AddScoped<DeleteCouponCommandHandler>();
builder.Services.AddScoped<ValidateCouponQueryHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve default page at "/"
app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync("<html><body style='font-family:sans-serif;text-align:center;margin-top:20%;'><h2>✅ PromoManager API Running</h2><p>Go to <a href='/swagger'>/swagger</a> for documentation.</p></body></html>");
});

app.MapControllers();

Console.WriteLine("PromoManager API ready 🚀");

app.Run();
