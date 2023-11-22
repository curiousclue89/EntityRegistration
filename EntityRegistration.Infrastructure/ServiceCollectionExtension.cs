using EntityRegistration.Application.Application.Interfaces;
using EntityRegistration.Application.Application.Interfaces.Repositories;
using EntityRegistration.Infrastructure.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Infrastructure
{
    public static class ServiceCollectionExtension
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<INaturalPersonRepository, NaturalPersonRepository>();
            services.AddTransient<ILegalPersonRepository, LegalPersonRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();
        }
    }
}
