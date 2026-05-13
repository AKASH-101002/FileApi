using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FileApi.Services
{
    public class DBService
    {
        private readonly IConfiguration _configuration;

        public DBService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection GetConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));
        }

        // SELECT Queries
        public async Task<IEnumerable<T>> QueryAsync<T>(
            string storedProcedure,
            object parameters)
        {
            using var connection = GetConnection();

            return await connection.QueryAsync<T>(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        // INSERT with OUTPUT Parameter
        public async Task<int> ExecuteInsertWithOutputAsync(
            string storedProcedure,
            DynamicParameters parameters,
            string outputParameterName)
        {
            using var connection = GetConnection();

            parameters.Add(
                outputParameterName,
                dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return parameters.Get<int>(outputParameterName);
        }

        // INSERT
        public async Task ExecuteAsync(
            string storedProcedure,
            object parameters)
        {
            using var connection = GetConnection();

            await connection.ExecuteAsync(
                storedProcedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}