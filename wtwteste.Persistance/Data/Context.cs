using Microsoft.EntityFrameworkCore;
using wtwteste.Domain.Entity;

namespace wtwteste.Persistance.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Tarefa> Tarefa { get; set; }
    }
}
