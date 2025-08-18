using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using wtwteste.Domain.Contracts;
using wtwteste.Domain.Entity;
using wtwteste.Persistance.Data;

namespace wtwteste.Persistance.Repositories
{
    public class TarefaRepository : ITarefaRepository
    {
        private readonly Context _context;

        public TarefaRepository(Context context)
        {
            _context = context;
        }

        public async Task AddAsync(Tarefa tarefa)
        {
            await _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.post_tarefa @Nome, @Concluida",
            new SqlParameter("@Nome", tarefa.Nome),
            new SqlParameter("@Concluida", tarefa.Concluida));
        }

        public async Task DeleteAsync(int id)
        {
            await _context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.excluir_tarefa @Id",
            new SqlParameter("@Id", id));
        }

        public async Task<IEnumerable<Tarefa>> GetAllAsync()
        {
            return await _context.Tarefa
            .FromSqlRaw("EXEC dbo.listar_tarefas")
            .ToListAsync();
        }

        public async Task<IEnumerable<Tarefa?>> GetByIdAsync(int id)
        {
            return await _context.Tarefa
             .FromSqlRaw("EXEC dbo.tarefa_byid @Id",
                new SqlParameter("@Id", id))
             .ToListAsync();

        
        }

        public async Task UpdateStatusAsync(int id)
        {
            await _context.Database.ExecuteSqlRawAsync(
             "EXEC dbo.tarefa_atualizarstatus @Id",
             new SqlParameter("@Id", id));
        }
    }
}
