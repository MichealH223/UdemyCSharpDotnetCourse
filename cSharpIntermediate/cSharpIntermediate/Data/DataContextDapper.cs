using System.Data;
using cSharpIntermediate.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace cSharpIntermediate.Data

{
  public class DataContextDapper
  {
    
     private IConfiguration _config;

     public DataContextDapper(IConfiguration config)
    {
      _config = config;
    }
    /// T is a generic type: the caller picks the row type (e.g. LoadData<User>), and Dapper maps each row to it
  
    public IEnumerable<T> LoadData<T>(string sqlQuery)
    {
      
        IDbConnection dbConnection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
      
        return dbConnection.Query<T>(sqlQuery);

    }  

     public T LoadSingleDataRow<T>(string sqlQuery)//T means generic type no just type computer but any type 
    {
      
        IDbConnection dbConnection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
      
        return dbConnection.QuerySingle<T>(sqlQuery); 

    }  

      public bool ExecuteSqlQuery(string sqlQuery)//T means generic type no just type computer but any type 
    {
      
        IDbConnection dbConnection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
      
        return dbConnection.Execute(sqlQuery) >  0;

    }  
     public int ExecuteSqlWithRowCount(string sqlQuery)//T means generic type no just type computer but any type 
    {
      
        IDbConnection dbConnection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
      
        return dbConnection.Execute(sqlQuery);

    }  
  }
}