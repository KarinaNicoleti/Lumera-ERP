using Microsoft.EntityFrameworkCore;
using Lumera.Models;

namespace Lumera.Data
{
    public class LumeraContext : DbContext
    {
        public LumeraContext(DbContextOptions<LumeraContext> options)
            : base(options)
        {
        }

        public DbSet<Clientes> Clientes { get; set; } = null!;
    }
}