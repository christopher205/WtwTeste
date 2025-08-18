using AutoMapper;
using wtwteste.Application.Services.Interface;
using wtwteste.Application.ViewModel;
using wtwteste.Application.ViewModel.Request;
using wtwteste.Domain.Contracts;
using wtwteste.Domain.Entity;

namespace wtwteste.Application.Services.Implementation
{
    public class TarefaService : ITarefaService
    {
        private readonly ITarefaRepository _repository;
        private readonly IMapper _mapper;

        public TarefaService(ITarefaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(TarefaRequest tarefa)
        {
            var tarefaMap = _mapper.Map<Tarefa>(tarefa);
            await _repository.AddAsync(tarefaMap);

        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TarefaViewModel>> GetAllAsync()
        {
            var tarefas = await _repository.GetAllAsync();
            var result = _mapper.Map<IEnumerable<TarefaViewModel>>(tarefas);

            return result;
        }

        public async Task<IEnumerable<TarefaViewModel?>> GetByIdAsync(int id)
        {
            var tarefa = await _repository.GetByIdAsync(id);
            var result = _mapper.Map<IEnumerable<TarefaViewModel>>(tarefa);
            return result;
        }

        public async Task UpdateStatusAsync(int id)
        {
            await _repository.UpdateStatusAsync(id);
        }
    }
}
