using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Sql.Queries
{
    public static class LegalPersonQueries
    {

        public static string AllLegalPerson => "SELECT * FROM [LegalPerson] (NOLOCK)";

        public static string LegalPersonById => "SELECT * FROM [LegalPerson] (NOLOCK) WHERE [Id] = @LegalPersonId";

        public static string AddLegalPerson =>
            @"INSERT INTO [LegalPerson] ([CNPJ], [FullName], [Email], [PhoneNumber]) 
            VALUES (@CNPJ, @FullName, @Email, @PhoneNumber)";

        public static string UpdateLegalPerson =>
            @"UPDATE [LegalPerson] 
        SET [CNPJ] = @CNPJ, 
            [FullName] = @FullName, 
            [Email] = @Email, 
            [PhoneNumber] = @PhoneNumber
        WHERE [Id] = @LegalPersonId";

        public static string DeleteLegalPerson => "DELETE FROM [LegalPerson] WHERE [Id] = @LegalPersonId";
    }
}
