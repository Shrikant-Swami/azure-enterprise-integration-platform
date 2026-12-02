using Customer.Api.Data;
using Customer.Api.Messaging;
using Customer.Api.Middleware;
using Customer.Api.Repositories;
using Customer.Api.Repositories.Interfaces;
using Customer.Api.Services;
using Customer.Api.Services.Interfaces;
using Customer.Api.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
Log.Logger = new LoggerConfiguration().WriteTo.Console().WriteTo.File("logs/customerportal.log", rollingInterval: RollingInterval.Day).CreateLogger();
builder.Host.UseSerilog();
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<CreateCustomerValidator>();

builder.Services.AddHealthChecks().AddNpgSql( builder.Configuration.GetConnectionString("DefaultConnection")!);
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService,  CustomerService>();
builder.Services.AddScoped<IServiceBusPublisher,ServiceBusPublisher>();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();

    app.MapOpenApi();
}
//app.UseAuthorization();
app.UseHttpsRedirection();
app.MapHealthChecks("/health");
app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapControllers();

app.Run();
