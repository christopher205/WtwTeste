using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using wtwteste.Application.Services.Implementation;
using wtwteste.Application.Services.Interface;

namespace wtwteste.Application.Config
{
    public static class ExtensionsConfig
    {
        public static void ConfigureApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            services.AddScoped<ITarefaService, TarefaService>();
        }
    }
}
