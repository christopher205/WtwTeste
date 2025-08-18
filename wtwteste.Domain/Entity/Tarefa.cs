using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wtwteste.Domain.Entity
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Nome { get; set; } = default!;
        public DateTime? DataCadastro { get; set; } = default!;
        public bool Concluida { get; set; }

    }
}
