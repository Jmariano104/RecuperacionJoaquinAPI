using Microsoft.EntityFrameworkCore;
using RecuperacionJoaquinAPI.Models;

namespace RecuperacionJoaquinAPI.APIDbContext
{
    public class AppDbContextAPI:DbContext
    {
        public AppDbContextAPI(DbContextOptions<AppDbContextAPI> options) : base(options)
        {

        }
        DbSet<Usuario> Usuarios;
        public DbSet<RecuperacionJoaquinAPI.Models.Usuario> Usuario { get; set; } = default!;
    }
}
