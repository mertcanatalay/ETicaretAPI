using ETicaretAPI.Application;
using ETicaretAPI.Application.Validators.Products;
using ETicaretAPI.Infrastructure;
using ETicaretAPI.Infrastructure.Filters;
using ETicaretAPI.Infrastructure.Services.Storage.Azure;
using ETicaretAPI.Infrastructure.Services.Storage.Local;
using ETicaretAPI.Persistence;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistenceServices(builder.Configuration); // Add this line to register the persistence services
builder.Services.AddInfrastructureServices(); // Add this line to register the infrastructure services
builder.Services.AddApplicationServices();
//builder.Services.AddStorage<LocalStorage>();// Add this line to register the local storage service
builder.Services.AddStorage<AzureStorage>();// Add this line to register the Azure storage service

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
}); // Add CORS policy

// Add services to the container.

builder.Services.AddControllers(options => { options.Filters.Add<ValidationFilter>(); }) // Add the ValidationFilter to the controllers
    .AddFluentValidation(configuration => configuration.RegisterValidatorsFromAssemblyContaining<CreateProductValidator>()) // Register FluentValidation validators
    .ConfigureApiBehaviorOptions(options => { options.SuppressModelStateInvalidFilter = true; }); // Add FluentValidation and suppress automatic model state validation

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles(); // Enable serving static files

app.UseCors(); // Enable CORS

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
