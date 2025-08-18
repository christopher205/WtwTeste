using wtwteste.Domain.Entity;

namespace wtwteste.Domain.Contracts
{
    public interface ITarefaRepository
    {
        Task AddAsync(Tarefa tarefa);
        Task<IEnumerable<Tarefa?>> GetByIdAsync(int id);
        Task<IEnumerable<Tarefa>> GetAllAsync();
        Task DeleteAsync(int id);
        Task UpdateStatusAsync(int id);
    }
}
