
using Loumisend.Api.Data;
using Loumisend.Api.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbcontext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHostedService<ExpiredFileCleanupService>();

var app = builder.Build();

var uploadsPath = app.Configuration["StoredFilesPath"]
                  ?? throw new InvalidOperationException("StoredFilesPath not set");
Directory.CreateDirectory(uploadsPath);

var apiKey = app.Configuration["ApiKey"]
             ?? throw new InvalidOperationException("ApiKey is missing in config.");

var chunkStoragePath = app.Configuration["ChunkStoragePath"]
                       ?? throw new InvalidOperationException("ChunkStoragePath missing in config.");
Directory.CreateDirectory(chunkStoragePath);


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
