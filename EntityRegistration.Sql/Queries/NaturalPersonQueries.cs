using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Sql.Queries
{
    public static class NaturalPersonQueries
    {
        public static string AllNaturalPerson => "SELECT * FROM [NaturalPerson] (NOLOCK)";

        public static string NaturalPersonById => "SELECT * FROM [NaturalPerson] (NOLOCK) WHERE [Id] = @NaturalPersonId";

        public static string AddNaturalPerson =>
            @"INSERT INTO [NaturalPerson] ([CPF], [FullName], [Email], [PhoneNumber]) 
            VALUES (@CPF, @FullName, @Email, @PhoneNumber)";

        public static string UpdateNaturalPerson =>
            @"UPDATE [NaturalPerson] 
        SET [CPF] = @CPF, 
            [FullName] = @FullName, 
            [Email] = @Email, 
            [PhoneNumber] = @PhoneNumber
        WHERE [Id] = @LegalPersonId";

        public static string DeleteNaturalPerson => "DELETE FROM [NaturalPerson] WHERE [Id] = @LegalPersonId";
    }
}
