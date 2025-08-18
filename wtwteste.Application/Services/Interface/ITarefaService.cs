using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wtwteste.Application.ViewModel;
using wtwteste.Application.ViewModel.Request;
using wtwteste.Domain.Entity;

namespace wtwteste.Application.Services.Interface
{
    public interface ITarefaService
    {
        Task AddAsync(TarefaRequest tarefa);
        Task<IEnumerable<TarefaViewModel?>> GetByIdAsync(int id);
        Task<IEnumerable<TarefaViewModel>> GetAllAsync();
        Task DeleteAsync(int id);
        Task UpdateStatusAsync(int id);
    }
}
