using Dapper;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;


namespace WebAPI.DataAccessLayer.Helper
{
    public class DbHelper : IDbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private async Task<SqlConnection> GetOpenConnectionAsync()
        {
            var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            return conn;
        }
        // -----------------------------------------------------------
        // Method A: QueryListAsync<T> (Maps to Dapper.QueryAsync)
        // Used for: _dbHelper.QueryListAsync<Employee>("dbo.sp_Employee_GetAll");
        // -----------------------------------------------------------
        public async Task<List<T>> QueryListAsync<T>(string spName, object parameters = null)
        {
            using (var conn = await GetOpenConnectionAsync())
            {
                // Dapper's QueryAsync is designed for retrieving collections.
                var results = await conn.QueryAsync<T>(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // Convert IEnumerable<T> to List<T> as the return type specifies.
                return results.ToList();
            }
        }

        // -----------------------------------------------------------
        // Method B: QuerySingleAsync<T> (Maps to Dapper.QueryFirstOrDefaultAsync)
        // Used for: _dbHelper.QuerySingleAsync<Employee>("dbo.sp_Employee_GetbyID", ID);
        // -----------------------------------------------------------
        public async Task<T> QuerySingleAsync<T>(string spName, object parameters = null)
        {
            using (var conn = await GetOpenConnectionAsync())
            {
                // Dapper's QueryFirstOrDefaultAsync retrieves the first record or default(T) (e.g., null for reference types).
                var result = await conn.QueryFirstOrDefaultAsync<T>(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result;
            }
        }

        // -----------------------------------------------------------
        // Method D: ExecuteScalarAsync<T> (Maps to Dapper.QueryFirstOrDefaultAsync<T>)
        // Used for: INSERT/UPDATE/DELETE when the SP returns a value (ID via SCOPE_IDENTITY, or a message string).
        // Returns: The specified type T (e.g., int for new ID, string for message).
        // -----------------------------------------------------------
        public async Task<T> ExecuteScalarAsync<T>(string spName, object parameters = null)
        {
            using (var conn = await GetOpenConnectionAsync())
            {
                // QueryFirstOrDefaultAsync<T> is versatile enough to retrieve a single cell result.
                T result = await conn.QueryFirstOrDefaultAsync<T>(
                    spName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
                return result;
            }
        }

    }

}
