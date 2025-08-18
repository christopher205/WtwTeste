using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wtwteste.Application.ViewModel;
using wtwteste.Application.ViewModel.Request;
using wtwteste.Domain.Entity;

namespace wtwteste.Application.Mapper
{
    public class TarefaMap : Profile
    {
        public TarefaMap()
        {
            CreateMap<Tarefa, TarefaViewModel>();
            CreateMap<TarefaViewModel, Tarefa>();
            CreateMap<TarefaRequest, Tarefa>();
        }
    }
}
