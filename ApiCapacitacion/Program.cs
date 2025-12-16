using ApiCapacitacion;
using ApiCapacitacion.Interfaces;
using ApiCapacitacion.Repositoris;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var Connectionstring = builder.Configuration.GetConnectionString("PostgresConnection");
Postgressqlconfiguration sqlConfiguration = new(Connectionstring);
builder.Services.AddSingleton(sqlConfiguration);

builder.Services.AddScoped<ICursoRepository, CursoRepository>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
