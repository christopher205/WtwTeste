using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wtwteste.Application.ViewModel.Request
{
    public class TarefaRequest
    {
        public string Nome { get; set; } = default!;
        public bool Concluida { get; set; }
    }
}
