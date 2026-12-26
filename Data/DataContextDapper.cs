using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;
using System.Data;

namespace JSON.Data
{
  public class DataContextDapper
  {
    private readonly IConfiguration _configuration;

    public DataContextDapper(IConfiguration configuration)
    {
      _configuration = configuration;
    }

    public bool ExecuteQuery(string sqlQuery)
    {
      // Implementation for executing the SQL query using Dapper
      IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
      return connection.Execute(sqlQuery) > 0;
    }


  }
}