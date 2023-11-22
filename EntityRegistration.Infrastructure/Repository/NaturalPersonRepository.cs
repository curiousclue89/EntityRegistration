using Dapper;
using EntityRegistration.Application.Application.Interfaces.Repositories;
using EntityRegistration.Core.Entities;
using EntityRegistration.Sql.Queries;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityRegistration.Infrastructure.Repository
{
    public class NaturalPersonRepository : INaturalPersonRepository
    {
        private readonly IConfiguration configuration;

        public NaturalPersonRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<IReadOnlyList<NaturalPerson>> GetAllAsync()
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.QueryAsync<NaturalPerson>(NaturalPersonQueries.AllNaturalPerson);
                return result.ToList();
            }
        }

        public async Task<NaturalPerson> GetByIdAsync(long id)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.QuerySingleOrDefaultAsync<NaturalPerson>(NaturalPersonQueries.NaturalPersonById, new { Id = id });
                return result;
            }
        }

        public async Task<string> AddAsync(NaturalPerson entity)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(NaturalPersonQueries.AddNaturalPerson, entity);
                return result.ToString();
            }
        }

        public async Task<string> UpdateAsync(NaturalPerson entity)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(NaturalPersonQueries.UpdateNaturalPerson, entity);
                return result.ToString();
            }
        }

        public async Task<string> DeleteAsync(long id)
        {
            using (IDbConnection connection = new SqlConnection(configuration.GetConnectionString("DBConnection")))
            {
                connection.Open();
                var result = await connection.ExecuteAsync(NaturalPersonQueries.DeleteNaturalPerson, new { Id = id });
                return result.ToString();
            }
        }
    }
}
