using Microsoft.EntityFrameworkCore;
using Notification.Api.Data;
using Notification.Api.Repositories;
using Notification.Api.Repositories.Interfaces;
using Notification.Api.Services;
using Notification.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<
    ApplicationDbContext>(options =>
    {
        options.UseNpgsql(
            builder.Configuration
            .GetConnectionString(
                "DefaultConnection"));
    });




builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<
    INotificationRepository,
    NotificationRepository>();

builder.Services.AddScoped<
    INotificationService,
    NotificationService>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();

    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
