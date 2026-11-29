using System;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

// API/Program.cs files has connection string defined; appsettings.json has actual connection string
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Activity> Activities { get; set; }

}
