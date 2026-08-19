using AspNet10Simple.Models;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("AppDbContext") ?? throw new InvalidOperationException("Connection string 'AppDbContext' not found.");

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

//  Add this line to redirect base DbContext requests to MyDbContext
builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<AppDbContext>());

// Register the generic repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
