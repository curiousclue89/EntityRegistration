using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Core.Entities
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class NaturalPerson : Person 
    {
        public string CPF { get; set; }
    }

    public class LegalPerson: Person
    {
        public string CNPJ { get; set; }
    }
}
