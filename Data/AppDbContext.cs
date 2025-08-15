using Microsoft.EntityFrameworkCore;
using MiAsistenteTareas.Models;

namespace MiAsistenteTareas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ClimaRegistro> ClimaRegistros { get; set; }
    }
}
