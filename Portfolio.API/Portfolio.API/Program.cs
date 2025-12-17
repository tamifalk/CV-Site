using Microsoft.Extensions.Options; 
using Portfolio.Services; 
using System.Linq; 
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. הגדרת Options
builder.Services.Configure<GitHubOptions>(
builder.Configuration.GetSection("GitHubSettings"));

// 2. הוספת שירות ה-Caching
builder.Services.AddMemoryCache();

/// 3. רישום ה-Service הטהור:
builder.Services.AddScoped<IGitHubService, GitHubService>();

// 4.עטיפת ה - Service ב - Caching Decorator(דורש Scrutor)
builder.Services.Decorate<IGitHubService, CachingGitHubServiceDecorator>();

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

app.Run();
