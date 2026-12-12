using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DAL.MasterAppSettings
{
    public class SQLDBContext
    {
        private readonly string? connectionString;

        public SQLDBContext(IConfiguration configuration)
        {
            if (configuration != null)
            {
                connectionString = configuration.GetConnectionString("DefaultConnection");
            }
        }

        public async Task<SqlConnection> GetConnectionAsync()
        {
            var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public async Task<DataSet> GetDataFromDataSet(string sqlQuery, List<SqlParameter>? queryParams, bool isStoredProcedure)
        {
            try
            {
                DataSet ds = new DataSet();
                using (var connection = await GetConnectionAsync())
                using (SqlCommand command = new SqlCommand(sqlQuery, connection))
                {
                    // Command timeout of 60 seconds (adjust as needed)
                    command.CommandTimeout = 60;

                    if (isStoredProcedure)
                    {
                        command.CommandType = CommandType.StoredProcedure;
                    }
                    if (queryParams != null && queryParams.Count > 0)
                    {
                        command.Parameters.AddRange(queryParams.ToArray());
                    }

                    using (var sda = new SqlDataAdapter(command))
                    {
                        sda.Fill(ds);
                    }
                }

                return ds;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string> AddUpdateDeleteData(string sqlQuery, List<SqlParameter>? queryParams, bool isStoredProcedure)
        {
            try
            {
                using (var connection = await GetConnectionAsync())
                using (SqlCommand command = new SqlCommand(sqlQuery, connection))
                {
                    if (isStoredProcedure)
                    {
                        command.CommandType = CommandType.StoredProcedure;
                    }
                    if (queryParams != null && queryParams.Count > 0)
                    {
                        command.Parameters.AddRange(queryParams.ToArray());
                    }
                    var result = await command.ExecuteScalarAsync();

                    return result?.ToString() ?? string.Empty;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
