using Microsoft.EntityFrameworkCore;
using SmartFoodStreet.Api.Models;
using System.Collections.Generic;

namespace SmartFoodStreet.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Poi> Pois => Set<Poi>();
}