using Microsoft.EntityFrameworkCore;
using CyberDispatch.API.Models;
using System.Text.Json.Serialization; // code 500 ( stackOverflow) car boucle de création infini d'objet Fix v1

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbData>(options =>//DbContext c'est la connection avec la db
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<CyberDispatch.API.Services.MatchingServices>();//Scoped pour que a chaque nouvelle requete, on crée une nouvelle instance de l'algo


builder.Services.AddControllers().AddJsonOptions(options => 
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles; // Pour blocquer les boucles infini, fix v1 
});

builder.Services.AddCors(options =>// définition d'une politique d'entrée pour l'api , tout le monde est la bienvenu 
{
    options.AddPolicy("BISOUNOURS:)", policy =>
    {
        policy.AllowAnyOrigin()  // Accepte toutes les sources (Frontend React, Vue, Angular...)
              .AllowAnyMethod()  // Accepte GET, POST, PUT, DELETE
              .AllowAnyHeader(); // Accepte tous les types de contenu (JSON, etc.)
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("BISOUNOURS:)");

app.UseAuthorization();

app.MapControllers();

app.Run();



