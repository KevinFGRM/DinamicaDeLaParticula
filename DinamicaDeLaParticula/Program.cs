using DinamicaDeLaParticula.Models.Entities;
using DinamicaDeLaParticula.Repositories;
using DinamicaDeLaParticula.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();

builder.Services.AddDbContext<DinamicaDeLaParticulaContext>();
builder.Services.AddScoped(typeof(Repository<>));
builder.Services.AddScoped<SimulacionesService>();

var app = builder.Build();

app.UseFileServer();
app.MapControllers();

app.Run();
