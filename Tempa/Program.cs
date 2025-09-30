using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Tempa.Application.Commands.Animals;
using Tempa.Infrastructure.Persistence;
using Tempa.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FarmDB");
builder.Services.AddDbContext<FarmDbContext>(options => options.UseSqlServer(connectionString), ServiceLifetime.Scoped);

builder.Services.AddHttpContextAccessor();
builder.Services.AddMediatR(c => c.RegisterServicesFromAssemblies(typeof(Program).Assembly));
builder.Services.AddMediatR(c => c.RegisterServicesFromAssemblies(typeof(AnimalCreateCommand).Assembly));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IFeederRepository, FeederRepository>();
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IFarmRepository, FarmRepository>();
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment()) 
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}   

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
