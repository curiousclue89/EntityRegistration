

using EntityRegistration.Application.Application.Interfaces;
using EntityRegistration.Application.Application.Interfaces.Repositories;
using EntityRegistration.Application.Application.Interfaces.Services;
using EntityRegistration.Application.Application.Services;
using EntityRegistration.Infrastructure.Repository;

namespace EntityRegistration.Infrastructure
{
    public static class ServiceCollectionExtension
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<INaturalPersonService, NaturalPersonService>();
            services.AddTransient<ILegalPersonService, LegalPersonService>();
            services.AddTransient<INaturalPersonRepository, NaturalPersonRepository>();
            services.AddTransient<ILegalPersonRepository, LegalPersonRepository>();
            services.AddTransient<IUnitOfWork, UnitOfWork>();

        }
    }
}
