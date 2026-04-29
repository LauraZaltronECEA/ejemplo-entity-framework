using Microsoft.EntityFrameworkCore;

namespace Ejemplo.Entity.Framework.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        //vinculacion ocn la tabla a medida q hago mas tablas las agrego aca
        public DbSet<Usuario> Usuarios => Set<Usuario>();
    }
}
