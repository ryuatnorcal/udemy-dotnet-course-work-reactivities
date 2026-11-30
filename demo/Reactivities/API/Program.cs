using Application.Activities.Queries;
using Application.Core;
using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddMediatR(x=> x.RegisterServicesFromAssemblyContaining<GetActivityList.Handler>());
// assembly is application.dll 
builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

var app = builder.Build();


// Middlewares 
app.UseCors(options => 
            options.AllowAnyHeader()
            .AllowAnyMethod()
            .WithOrigins("http://localhost:3000","https://localhost:3000")
        );
app.MapControllers(); // routing handling 

using var scope = app.Services.CreateScope(); // using keyword triggers garbage collector when it's die

var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    await DbInitializer.SeedData(context);
}
catch (System.Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration.");
    throw;
}

app.Run();
