using Microsoft.EntityFrameworkCore;
using NeoWatcher.Infrastructure;
using NeoWatcher.Infrastructure.EFCore;
using static NeoWatcher.Infrastructure.EFCore.ApplicationDbContext;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();