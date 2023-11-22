using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EntityRegistration.Application.Application.Interfaces.Repositories;

namespace EntityRegistration.Application.Application.Interfaces
{
    public interface IUnitOfWork
    {
        ILegalPersonRepository LegalPerson { get; }

        INaturalPersonRepository NaturalPerson { get; }

    }
}
