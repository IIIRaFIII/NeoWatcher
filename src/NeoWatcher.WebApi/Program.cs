using Microsoft.EntityFrameworkCore;
using NeoWatcher.Application.DependencyInjection;
using NeoWatcher.Application.Services;
using NeoWatcher.Infrastructure.EFCore.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ====================== DI ======================
builder.Services.AddDataAccessLayer(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();           
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ====================== BackgroundService ======================
builder.Services.AddHostedService<NeoSyncJobService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();