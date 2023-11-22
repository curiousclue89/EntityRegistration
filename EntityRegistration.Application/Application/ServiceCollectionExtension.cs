using EntityRegistration.Application.Application.Interfaces;
using EntityRegistration.Application.Application.Interfaces.Repositories;
using EntityRegistration.Application.Application.Interfaces.Services;
using EntityRegistration.Application.Application.Services;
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
            services.AddTransient<INaturalPersonService, NaturalPersonService>();
            services.AddTransient<ILegalPersonService, LegalPersonService>();

        }
    }
}
