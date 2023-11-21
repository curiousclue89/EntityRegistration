using EntityRegistration.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Application.Application
{
    public interface IPersonRepository: IRepository<Person>
    {
    }

    public interface IUnitOfwork
    {
        IPersonRepository Person { get; }
    }


}
