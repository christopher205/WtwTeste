using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using wtwteste.Domain.Contracts;
using wtwteste.Persistance.Data;
using wtwteste.Persistance.Repositories;

namespace wtwteste.Persistance
{
    public static class ConfigExtension
    {
        public static void ConfigurePesistance(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")!;

            services.AddDbContext<Context>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<ITarefaRepository, TarefaRepository>();
        }
    }
}
