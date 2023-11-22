using EntityRegistration.Core.Entities;
using EntityRegistration.Sql.Queries;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using EntityRegistration.Application.Application.Interfaces.Repositories;

namespace EntityRegistration.Infrastructure.Repository
{
    public class LegalPersonRepository: ILegalPersonRepository
    {
        private readonly IConfiguration configuration;

        public LegalPersonRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<IReadOnlyList<LegalPerson>> GetAllAsync()
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.QueryAsync<LegalPerson>(LegalPersonQueries.AllLegalPerson);
                return result.ToList();
            }
        }

        public async Task<LegalPerson> GetByIdAsync(long id)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.QuerySingleOrDefaultAsync<LegalPerson>(LegalPersonQueries.LegalPersonById, new { Id = id });
                return result;
            }
        }

        public async Task<string> AddAsync(LegalPerson entity)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(LegalPersonQueries.AddLegalPerson, entity);
                return result.ToString();
            }
        }

        public async Task<string> UpdateAsync(LegalPerson entity)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(LegalPersonQueries.UpdateLegalPerson, entity);
                return result.ToString();
            }
        }

        public async Task<string> DeleteAsync(long id)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(LegalPersonQueries.DeleteLegalPerson, new { Id = id });
                return result.ToString();
            }
        }
    }
}
