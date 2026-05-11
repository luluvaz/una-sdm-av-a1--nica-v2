using Microsoft.EntityFrameworkCore;
using PetroAtivos324117266.Models;

namespace PetroAtivos324117266.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ativo> Ativos => Set<Ativo>();
}