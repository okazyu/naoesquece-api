using Microsoft.EntityFrameworkCore;
using NaoEsquece_api.Models;

namespace NaoEsquece.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Meetings> Meetings { get; set; }
}