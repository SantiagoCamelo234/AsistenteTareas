using Microsoft.EntityFrameworkCore;
using MiAsistenteTareas.Models;

namespace MiAsistenteTareas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ClimaRegistro> ClimaRegistros { get; set; }
        public DbSet<EdadRegistro> EdadRegistros { get; set; }
        public DbSet<ContarRegistro> ContarRegistros { get; set; }
        public DbSet<JuegoAdivinar> JuegoAdivinar { get; set; }

    }
}
