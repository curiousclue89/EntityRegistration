using EntityRegistration.Application.Application.Interfaces;
using EntityRegistration.Application.Application.Interfaces.Repositories;
using EntityRegistration.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Infrastructure.Repository
{
    public class UnitOfWork: IUnitOfWork
    {
        public UnitOfWork(INaturalPersonRepository naturalPersonRepository, ILegalPersonRepository legalPersonRepository)
        {
            NaturalPerson = naturalPersonRepository;
            LegalPerson =   legalPersonRepository;
        }

        public INaturalPersonRepository NaturalPerson { get; set; }
        public ILegalPersonRepository LegalPerson { get; set; }
    }
}
