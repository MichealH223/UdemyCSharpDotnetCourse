using System.Text.Json;
using JSON.Data;
using JSON.Model;
using JSON.Service;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace JSON
{
  public class Program
  {
    private static void Main(string[] args)
    {
      IConfiguration configuration = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .Build();

        string computersJson = File.ReadAllText("Computers.json");
       // Console.WriteLine(computersJson);
      //  JsonSerializerOptions options = new JsonSerializerOptions
      //  {
      //    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
      //  };
      //  IEnumerable<IComputer>? computers = JsonSerializer.Deserialize<IEnumerable<Computer>>(computersJson, options);
      // Using Newtonsoft.Json for deserialization
      IEnumerable<IComputer>? computersNewtonsoft = Newtonsoft.Json.JsonConvert.DeserializeObject<IEnumerable<Computer>>(computersJson);
       DataContextDapper dapper = new DataContextDapper(configuration);
        if (computersNewtonsoft != null)
      {
        foreach (var computer in computersNewtonsoft)
        {
          // Console.WriteLine("----- Computer -----");
          // Console.WriteLine("ComputerId: " + computer.ComputerId);
          // Console.WriteLine("Motherboard: " + computer.Motherboard);
          // Console.WriteLine("HasWifi: " + computer.HasWifi);
          // Console.WriteLine("hasLTE: " + computer.hasLTE);
          // Console.WriteLine("releaseDate: " + computer.releaseDate);
          // Console.WriteLine("videoCard: " + computer.videoCard);
          // Console.WriteLine("--------------------");
        }
        foreach (Computer computer in computersNewtonsoft)
        {

          var sql = @"INSERT INTO TutorialsAppScheema.Computer ( Motherboard, HasWifi, hasLTE, releaseDate, videoCard)
                      VALUES ('"+ EscapeQuotes(computer.Motherboard) + "', '" + computer.HasWifi + "', '" + computer.hasLTE + "', '" + computer.releaseDate + "', '" + EscapeQuotes(computer.videoCard) + "')";

          dapper.ExecuteQuery(sql);
        }
       
      }


    

      // Lets try serializeObject using Newtonsoft.Json

      // JsonSerializerSettings settings = new JsonSerializerSettings
      // {
      //   ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
      // };
      // string computerCopyNewtonsoft = JsonConvert.SerializeObject(computers,settings); // Serialize using Newtonsoft.Json with camel case settings 
      // File.WriteAllText("ComputersCopy.json", computerCopyNewtonsoft); 

      ComputerNewtonsoftJsonService.SaveNewtonsoftToJson(computersNewtonsoft, "ComputersCopy.json");
      ComputerJsonTextService.SaveToJson(computersNewtonsoft, "ComputersCopyText.json");
      
      // string computerCopySystem = System.Text.Json.JsonSerializer.Serialize(computers);
      // File.WriteAllText("ComputersCopySystem.json", computerCopySystem); 

      //dealing with quotes in json 
     
    }
     static string EscapeQuotes(string json)
      {
        return json.Replace("'", "''");
      }
  }
}
