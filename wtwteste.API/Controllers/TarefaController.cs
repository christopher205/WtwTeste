using Microsoft.AspNetCore.Mvc;
using wtwteste.Application.Services.Interface;
using wtwteste.Application.ViewModel.Request;
using wtwteste.Domain.Entity;

namespace wtwteste.API.Controllers
{
    [Route("api/tarefas")]
    [ApiController]
    public class TarefaController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;

        public TarefaController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var response = await _tarefaService.GetAllAsync();

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _tarefaService.GetByIdAsync(id);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Post(TarefaRequest tarefa)
        {
            await _tarefaService.AddAsync(tarefa);

            return Ok(new { message = "Criado com sucesso" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(int id)
        {
            await _tarefaService.UpdateStatusAsync(id);

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _tarefaService.DeleteAsync(id);

            return Ok(new { message = "Excluído com sucesso" });

        }
    }
}
