using Microsoft.EntityFrameworkCore;
using ShopSphere.DataAccess.Context;
using MySql.EntityFrameworkCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("ShopSphere")
    ?? throw new InvalidOperationException(
        "Connection string 'ShopSphere' not found.");

builder.Services.AddDbContext<ShopSphereDbContext>(options =>
    options.UseMySQL(connectionString));

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
